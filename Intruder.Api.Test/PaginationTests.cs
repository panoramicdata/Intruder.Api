using Intruder.Api.Models;

namespace Intruder.Api.Test;

public sealed class PaginationTests
{
	[Fact]
	public async Task WalksPagesIncludingAShortPageWithoutFollowingNextUrls()
	{
		var offsets = new List<int>();
		var items = new List<int>();
		await foreach (int value in Pagination.ReadAllAsync<int>((limit, offset, ct) =>
		{
			limit.Should().Be(100);
			ct.Should().Be(CancellationToken.None);
			offsets.Add(offset);
			return Task.FromResult(new PaginatedResponse<int>
			{
				Count = 3,
				Results = offset == 0 ? [1, 2] : [3],
				Next = offset == 0 ? "https://untrusted.example.invalid/?offset=2" : null
			});
		}, CancellationToken.None))
		{
			items.Add(value);
		}

		items.Should().Equal(1, 2, 3);
		offsets.Should().Equal(0, 2);
	}

	[Fact]
	public async Task EmptyTerminalPageIsValid()
	{
		var items = new List<int>();
		await foreach (int value in Pagination.ReadAllAsync<int>((limit, offset, ct) =>
		{
			(limit + offset).Should().BePositive();
			ct.ThrowIfCancellationRequested();
			return Task.FromResult(new PaginatedResponse<int> { Count = 0, Results = [] });
		}, CancellationToken.None))
		{
			items.Add(value);
		}

		items.Should().BeEmpty();
	}

	[Fact]
	public async Task EmptyNonterminalPageFailsClearly()
	{
		Func<Task> action = async () =>
		{
			await foreach (int value in Pagination.ReadAllAsync<int>((limit, offset, ct) =>
			{
				(limit + offset).Should().BePositive();
				ct.ThrowIfCancellationRequested();
				return Task.FromResult(new PaginatedResponse<int> { Count = 1, Results = [], Next = "next" });
			}, CancellationToken.None))
			{
				value.Should().BePositive();
			}
		};
		await action.Should().ThrowAsync<InvalidOperationException>().WithMessage("*empty page*");
	}

	[Fact]
	public async Task CancellationStopsBeforeFetching()
	{
		using var source = new CancellationTokenSource();
		await source.CancelAsync();
		int calls = 0;
		Func<Task> action = async () =>
		{
			await foreach (int value in Pagination.ReadAllAsync<int>((limit, offset, ct) =>
			{
				calls++;
				(limit + offset).Should().BePositive();
				ct.ThrowIfCancellationRequested();
				return Task.FromResult(new PaginatedResponse<int> { Count = 0, Results = [] });
			}, source.Token))
			{
				value.Should().BePositive();
			}
		};
		await action.Should().ThrowAsync<OperationCanceledException>();
		calls.Should().Be(0);
	}
}
