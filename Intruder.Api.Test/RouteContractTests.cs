using System.Net;
using System.Reflection;
using System.Text.Json;
using Intruder.Api.Interfaces;
using Refit;

namespace Intruder.Api.Test;

public sealed class RouteContractTests
{
	public static TheoryData<string> Operations
	{
		get
		{
			var data = new TheoryData<string>();
			foreach (JsonElement entry in Contracts())
			{
				data.Add(entry.GetProperty("operation").GetString()!);
			}

			return data;
		}
	}

	[Theory]
	[MemberData(nameof(Operations))]
	public async Task EndpointMatchesPublishedContract(string operation)
	{
		JsonElement entry = Contracts().Single(x => x.GetProperty("operation").GetString() == operation);
		using var probe = new Probe((request, ct) =>
		{
			ct.ThrowIfCancellationRequested();
			request.Method.Method.Should().Be(entry.GetProperty("verb").GetString());
			request.RequestUri!.AbsolutePath.Should().Be(entry.GetProperty("path").GetString());
			return Task.FromResult(Probe.Json(entry.GetProperty("response").GetRawText(), (HttpStatusCode)entry.GetProperty("status").GetInt32()));
		});
		using IntruderClient client = probe.Client();
		object api = FindApi(client, entry.GetProperty("interface").GetString()!);
		Type contract = typeof(IHealth).Assembly.GetType("Intruder.Api.Interfaces." + entry.GetProperty("interface").GetString())!;
		MethodInfo method = contract.GetMethod(entry.GetProperty("method").GetString()!)!;
		object?[] arguments = [.. method.GetParameters().Select(p => Argument(p, entry))];
		var task = (Task)method.Invoke(api, arguments)!;
		await task;
		object? result = task.GetType().GetProperty("Result")?.GetValue(task);
		if (result is IApiResponse response)
		{
			response.IsSuccessful.Should().BeTrue();
		}

		(result as IDisposable)?.Dispose();
		if (entry.GetProperty("request").ValueKind != JsonValueKind.Null)
		{
			using JsonDocument body = JsonDocument.Parse(probe.Bodies.Single());
			JsonElement.DeepEquals(body.RootElement, entry.GetProperty("request")).Should().BeTrue();
		}
	}

	[Fact]
	public void InterfacesCoverExactlyTheRequestedPublishedEndpoints()
	{
		using JsonDocument spec = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Specification/intruder-openapi.json")));
		string[] expected = [.. spec.RootElement.GetProperty("paths").EnumerateObject()
			.Where(p => !p.Name.Contains("api_schemas", StringComparison.Ordinal) && !p.Name.Contains("authentications", StringComparison.Ordinal))
			.SelectMany(p => p.Value.EnumerateObject().Select(o => o.Value.GetProperty("operationId").GetString()!))];
		Contracts().Select(x => x.GetProperty("operation").GetString()).Should().BeEquivalentTo(expected);
		int methodCount = typeof(IHealth).Assembly.GetTypes().Where(t => t.IsInterface && t.Namespace == typeof(IHealth).Namespace)
			.Sum(t => t.GetMethods().Count(m => m.GetCustomAttribute<HttpMethodAttribute>() is not null));
		methodCount.Should().Be(expected.Length);
	}

	[Fact]
	public void EveryRefitMethodHasAContractTest()
	{
		string[] routes = [.. typeof(IHealth).Assembly.GetTypes()
			.Where(t => t.IsInterface && t.Namespace == typeof(IHealth).Namespace)
			.SelectMany(t => t.GetMethods()
				.Where(m => m.GetCustomAttribute<HttpMethodAttribute>() is not null)
				.Select(m => t.Name + "." + m.Name))];
		string[] tested = [.. Contracts()
			.Select(x => x.GetProperty("interface").GetString() + "." + x.GetProperty("method").GetString())];
		routes.Except(tested).Should().BeEmpty("each Refit method needs an entry in Fixtures/contracts.json");
		tested.Should().OnlyHaveUniqueItems("each contract entry must exercise a different method");
	}

	private static object? Argument(ParameterInfo parameter, JsonElement entry)
	{
		if (parameter.ParameterType == typeof(CancellationToken))
		{
			return CancellationToken.None;
		}

		if (parameter.ParameterType == typeof(long))
		{
			return 42L;
		}

		if (parameter.ParameterType == typeof(string))
		{
			return "42";
		}

		return parameter.GetCustomAttribute<BodyAttribute>() is null
			? Activator.CreateInstance(parameter.ParameterType)
			: JsonSerializer.Deserialize(entry.GetProperty("request"), parameter.ParameterType);
	}

	private static object FindApi(IntruderClient client, string name)
	{
		return typeof(IntruderClient).GetProperties().Single(p => p.PropertyType.Name == name).GetValue(client)!;
	}

	private static JsonElement[] Contracts()
	{
		using JsonDocument data = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/contracts.json")));
		return [.. data.RootElement.EnumerateArray().Select(x => x.Clone())];
	}
}
