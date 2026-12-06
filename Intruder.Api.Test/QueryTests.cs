using System.Net;
using Intruder.Api.Options;

namespace Intruder.Api.Test;

public sealed class QueryTests
{
	[Fact]
	public async Task IssuesUseDocumentedFilterNamesAndCsvEncoding()
	{
		using var probe = EmptyPage();
		using IntruderClient client = probe.Client();
		await client.Issues.ListAsync(new IssueListOptions
		{
			Limit = 100,
			Offset = 25,
			Severity = "high",
			TargetAddresses = ["192.0.2.1", "host.example.invalid"],
			TagNames = ["production", "internet facing"],
			Snoozed = false,
			Since = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
			ExploitLikelihood = "known"
		}, CancellationToken.None);
		string query = Uri.UnescapeDataString(probe.Uris.Single().Query);
		query.Should().Contain("limit=100").And.Contain("offset=25").And.Contain("severity=high")
			.And.Contain("target_addresses=192.0.2.1,host.example.invalid")
			.And.Contain("tag_names=production,internet facing").And.Contain("snoozed=false")
			.And.Contain("since=2026-12-01T00:00:00").And.Contain("exploit_likelihood=known");
		query.Should().NotContain("TargetAddresses");
	}

	[Fact]
	public async Task TargetDatesUseDateOnlyFormatAndSchedulesOmitPagination()
	{
		using var probe = EmptyPage();
		using IntruderClient client = probe.Client();
		await client.Targets.ListAsync(new TargetListOptions
		{
			LastScannedAfter = new DateOnly(2026, 12, 1),
			Ordering = ["-last_scanned"]
		}, CancellationToken.None);
		await client.ScanSchedules.ListAsync(new ScanScheduleListOptions { ScanAllTargets = true }, CancellationToken.None);
		Uri.UnescapeDataString(probe.Uris[0].Query).Should().Contain("last_scanned_after=2026-12-01").And.Contain("ordering=-last_scanned");
		probe.Uris[1].Query.Should().Contain("scan_all_targets=true").And.NotContain("limit").And.NotContain("offset");
	}

	[Theory]
	[InlineData(0)]
	[InlineData(101)]
	public void InvalidPageLimitsFailBeforeARequest(int limit)
	{
		Action action = () => _ = new PageOptions { Limit = limit };
		action.Should().Throw<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void NegativeOffsetsAreRejected()
	{
		Action action = () => _ = new PageOptions { Offset = -1 };
		action.Should().Throw<ArgumentOutOfRangeException>();
	}

	private static Probe EmptyPage()
	{
		return new Probe((request, ct) =>
		{
			request.Method.Should().Be(HttpMethod.Get);
			ct.ThrowIfCancellationRequested();
			return Task.FromResult(Probe.Json("{\"count\":0,\"results\":[]}", HttpStatusCode.OK));
		});
	}
}
