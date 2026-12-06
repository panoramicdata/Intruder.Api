using System.Runtime.CompilerServices;
using Intruder.Api.Models;

namespace Intruder.Api;

/// <summary>Streams records from any Intruder limit/offset endpoint.</summary>
public static class Pagination
{
	/// <summary>Walks pages of 100 records. Capture filters in the supplied delegate.</summary>
	/// <typeparam name="T">Result type.</typeparam>
	public static IAsyncEnumerable<T> ReadAllAsync<T>(
		Func<int, int, CancellationToken, Task<PaginatedResponse<T>>> fetchPage,
		CancellationToken cancellationToken)
	{
		return ReadAllAsync(fetchPage, 100, cancellationToken);
	}

	/// <summary>Walks pages, retaining filters and propagating cancellation and HTTP failures.
	/// Server next links are never requested, so credentials cannot follow them to another host.</summary>
	/// <typeparam name="T">Result type.</typeparam>
	public static IAsyncEnumerable<T> ReadAllAsync<T>(
		Func<int, int, CancellationToken, Task<PaginatedResponse<T>>> fetchPage,
		int pageSize,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(fetchPage);
		ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, 100);
		return ReadPagesAsync(fetchPage, pageSize, cancellationToken);
	}

	private static async IAsyncEnumerable<T> ReadPagesAsync<T>(
		Func<int, int, CancellationToken, Task<PaginatedResponse<T>>> fetchPage,
		int pageSize,
		[EnumeratorCancellation] CancellationToken cancellationToken)
	{
		int offset = 0;
		while (true)
		{
			cancellationToken.ThrowIfCancellationRequested();
			PaginatedResponse<T> page = await fetchPage(pageSize, offset, cancellationToken).ConfigureAwait(false);
			foreach (T item in page.Results)
			{
				cancellationToken.ThrowIfCancellationRequested();
				yield return item;
			}

			if (string.IsNullOrEmpty(page.Next))
			{
				yield break;
			}

			if (page.Results.Count == 0)
			{
				throw new InvalidOperationException("Intruder returned an empty page with a next link; pagination cannot advance.");
			}

			offset = checked(offset + page.Results.Count);
		}
	}
}
