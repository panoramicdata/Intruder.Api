using System.Net;
using Intruder.Api.Options;

namespace Intruder.Api.Test;

public sealed class UrlSafetyTests
{
	[Theory]
	[InlineData(".")]
	[InlineData("..")]
	public async Task DotSegmentPathValuesFailBeforeARequest(string value)
	{
		using var probe = Unreachable();
		using IntruderClient client = probe.Client();
		Func<Task> action = () => client.AiPentests.GetAsync(value, CancellationToken.None);
		await action.Should().ThrowAsync<ArgumentException>();
		probe.Uris.Should().BeEmpty();
	}

	[Theory]
	[InlineData(".")]
	[InlineData("..")]
	public async Task DotSegmentQueryValuesFailBeforeARequest(string value)
	{
		using var probe = Unreachable();
		using IntruderClient client = probe.Client();
		Func<Task> action = () => client.Issues.ListAsync(new IssueListOptions { Severity = value }, CancellationToken.None);
		await action.Should().ThrowAsync<ArgumentException>();
		probe.Uris.Should().BeEmpty();
	}

	[Fact]
	public async Task ValuesContainingDotsAreStillSent()
	{
		using var probe = new Probe((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent)));
		using IntruderClient client = probe.Client();
		await client.Targets.DeleteTagAsync(42, "a..b", CancellationToken.None);
		probe.Uris.Single().AbsolutePath.Should().Be("/v1/targets/42/tags/a..b/");
	}

	private static Probe Unreachable()
	{
		return new Probe((_, _) => throw new InvalidOperationException("No request should be sent."));
	}
}
