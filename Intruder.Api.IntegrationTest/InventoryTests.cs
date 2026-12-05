using Intruder.Api.Models;
using Intruder.Api.Options;

namespace Intruder.Api.IntegrationTest;

public sealed class InventoryTests(IntruderFixture fixture) : IClassFixture<IntruderFixture>
{
	[Fact]
	public async Task HealthIdentifiesTheAuthenticatedAccount()
	{
		Health health = await fixture.Client.Health.GetAsync(TestContext.Current.CancellationToken);
		health.Status.Should().Be("All is good!");
		health.AuthenticatedAs.Should().Contain("@");
	}

	[Fact]
	public async Task TargetInventoryCanBeFullyEnumerated()
	{
		await foreach (Target target in Pagination.ReadAllAsync(
			(limit, offset, ct) => fixture.Client.Targets.ListAsync(new TargetListOptions { Limit = limit, Offset = offset }, ct),
			TestContext.Current.CancellationToken))
		{
			target.Id.Should().BePositive();
			target.Address.Should().NotBeNullOrWhiteSpace();
			target.TargetStatus.Should().NotBeNullOrWhiteSpace();
		}
	}

	[Fact]
	public async Task ScansCarryStatusAndExecutionDates()
	{
		PaginatedResponse<ScanSummary> scans = await fixture.Client.Scans.ListAsync(new ScanListOptions(), TestContext.Current.CancellationToken);
		scans.Count.Should().BeGreaterThanOrEqualTo(scans.Results.Count);
		if (scans.Results.Count > 0)
		{
			Scan scan = await fixture.Client.Scans.GetAsync(scans.Results[0].Id, TestContext.Current.CancellationToken);
			scan.Status.Should().NotBeNullOrWhiteSpace();
			scan.CreatedAt.Should().BeBefore(DateTimeOffset.UtcNow.AddMinutes(1));
		}
	}

	[Fact]
	public async Task IssuesAndOccurrencesExposeSeverityAndSnoozeState()
	{
		PaginatedResponse<Issue> issues = await fixture.Client.Issues.ListAsync(new IssueListOptions(), TestContext.Current.CancellationToken);
		issues.Count.Should().BeGreaterThanOrEqualTo(issues.Results.Count);
		if (issues.Results.Count > 0)
		{
			Issue issue = issues.Results[0];
			issue.Severity.Should().NotBeNullOrWhiteSpace();
			PaginatedResponse<Occurrence> occurrences = await fixture.Client.Issues.ListOccurrencesAsync(issue.Id, new OccurrenceListOptions(), TestContext.Current.CancellationToken);
			occurrences.Results.Should().OnlyContain(o => o.OccurrenceId > 0);
		}
	}

	[Fact]
	public async Task LicensesAndFixedOccurrencesCanBeRead()
	{
		PaginatedResponse<LicenseUsage> licenses = await fixture.Client.Licenses.ListAsync(new PageOptions(), TestContext.Current.CancellationToken);
		licenses.Results.Should().NotBeEmpty();
		PaginatedResponse<FixedOccurrence> fixedOccurrences = await fixture.Client.Issues.ListFixedOccurrencesAsync(new FixedOccurrenceListOptions(), TestContext.Current.CancellationToken);
		fixedOccurrences.Count.Should().BeGreaterThanOrEqualTo(fixedOccurrences.Results.Count);
	}
}
