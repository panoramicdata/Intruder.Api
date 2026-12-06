using System.Net;
using System.Net.Http.Headers;
using Intruder.Api.Models;
using Refit;

namespace Intruder.Api.Test;

public sealed class RetryTests
{
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task HonorsRetryAfterSecondsAndHttpDates(bool httpDate)
	{
		int calls = 0;
		using var probe = new Probe((request, ct) =>
		{
			request.Method.Should().Be(HttpMethod.Get);
			ct.ThrowIfCancellationRequested();
			calls++;
			HttpResponseMessage response = Health(calls == 1 ? HttpStatusCode.TooManyRequests : HttpStatusCode.OK);
			response.Headers.RetryAfter = httpDate
				? new RetryConditionHeaderValue(DateTimeOffset.UtcNow.AddSeconds(2))
				: new RetryConditionHeaderValue(TimeSpan.FromSeconds(1));
			return Task.FromResult(response);
		});
		using IntruderClient client = probe.Client();
		(await client.Health.GetAsync(CancellationToken.None)).AuthenticatedAs.Should().Be("tester@example.invalid");
		calls.Should().Be(2);
		(probe.Times[1] - probe.Times[0]).Should().BeGreaterThanOrEqualTo(TimeSpan.FromMilliseconds(900));
	}

	[Fact]
	public async Task ReplaysPostBodyOnlyAfterExplicitRateLimit()
	{
		int calls = 0;
		using var probe = new Probe((request, ct) =>
		{
			request.Method.Should().Be(HttpMethod.Post);
			ct.ThrowIfCancellationRequested();
			calls++;
			HttpResponseMessage response = Probe.Json("{\"content\":\"tracked in Jira\",\"id\":1,\"commenter_type\":\"user\",\"user\":null,\"created_at\":\"2026-12-01T00:00:00Z\",\"edited_at\":null}",
				calls == 1 ? HttpStatusCode.TooManyRequests : HttpStatusCode.Created);
			response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.Zero);
			return Task.FromResult(response);
		});
		using IntruderClient client = probe.Client();
		await client.Issues.AddCommentAsync(10, 20, new CreateCommentRequest { Content = "tracked in Jira" }, CancellationToken.None);
		probe.Bodies.Should().HaveCount(2).And.OnlyContain(b => b == "{\"content\":\"tracked in Jira\"}");
	}

	[Theory]
	[InlineData(400)]
	[InlineData(401)]
	[InlineData(403)]
	[InlineData(500)]
	public async Task OtherErrorsAreNotRetried(int status)
	{
		using var probe = new Probe((request, ct) =>
		{
			request.Method.Should().Be(HttpMethod.Get);
			ct.ThrowIfCancellationRequested();
			return Task.FromResult(Probe.Json("{\"detail\":\"rejected\"}", (HttpStatusCode)status));
		});
		using IntruderClient client = probe.Client();
		Func<Task> action = () => client.Health.GetAsync(CancellationToken.None);
		await action.Should().ThrowAsync<ApiException>().Where(e => (int)e.StatusCode == status);
		probe.Uris.Should().ContainSingle();
	}

	[Fact]
	public async Task ExhaustionReturnsTheFinal429()
	{
		using var probe = new Probe((request, ct) =>
		{
			request.Method.Should().Be(HttpMethod.Get);
			ct.ThrowIfCancellationRequested();
			HttpResponseMessage response = Health(HttpStatusCode.TooManyRequests);
			response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.Zero);
			return Task.FromResult(response);
		});
		using var client = new IntruderClient("test-token", new IntruderClientOptions { MaxRetries = 2, MinimumRequestInterval = TimeSpan.Zero }, probe);
		Func<Task> action = () => client.Health.GetAsync(CancellationToken.None);
		await action.Should().ThrowAsync<ApiException>().Where(e => e.StatusCode == HttpStatusCode.TooManyRequests);
		probe.Uris.Should().HaveCount(3);
	}

	[Fact]
	public async Task CancellationInterruptsRetryAfter()
	{
		using var source = new CancellationTokenSource();
		using var probe = new Probe((request, ct) =>
		{
			request.Method.Should().Be(HttpMethod.Get);
			ct.ThrowIfCancellationRequested();
			HttpResponseMessage response = Health(HttpStatusCode.TooManyRequests);
			response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(60));
			source.CancelAfter(TimeSpan.FromMilliseconds(100));
			return Task.FromResult(response);
		});
		using IntruderClient client = probe.Client();
		Func<Task> action = () => client.Health.GetAsync(source.Token);
		await action.Should().ThrowAsync<OperationCanceledException>();
		probe.Uris.Should().ContainSingle();
	}

	[Fact]
	public async Task ConcurrentEndpointCallsSharePacing()
	{
		using var probe = new Probe((request, ct) =>
		{
			request.Method.Should().Be(HttpMethod.Get);
			ct.ThrowIfCancellationRequested();
			return Task.FromResult(Health(HttpStatusCode.OK));
		});
		using var client = new IntruderClient("test-token", new IntruderClientOptions { MinimumRequestInterval = TimeSpan.FromMilliseconds(150) }, probe);
		await Task.WhenAll(client.Health.GetAsync(CancellationToken.None), client.Health.GetAsync(CancellationToken.None));
		(probe.Times[1] - probe.Times[0]).Should().BeGreaterThanOrEqualTo(TimeSpan.FromMilliseconds(130));
	}

	private static HttpResponseMessage Health(HttpStatusCode status)
	{
		return Probe.Json("{\"status\":\"All is good!\",\"authenticated_as\":\"tester@example.invalid\"}", status);
	}
}
