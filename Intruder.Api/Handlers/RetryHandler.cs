using System.Net;

namespace Intruder.Api.Handlers;

internal sealed class RetryHandler : DelegatingHandler
{
	private readonly int _maxRetries;
	private readonly TimeSpan _minimumInterval;
	private readonly SemaphoreSlim _gate = new(1, 1);
	private DateTimeOffset _nextRequest;

	internal RetryHandler(IntruderClientOptions options, HttpMessageHandler innerHandler)
		: base(innerHandler)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(options.MaxRetries);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(options.MaxRetries, 10);
		ArgumentOutOfRangeException.ThrowIfLessThan(options.MinimumRequestInterval, TimeSpan.Zero);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(options.MinimumRequestInterval, TimeSpan.FromMinutes(1));
		_maxRetries = options.MaxRetries;
		_minimumInterval = options.MinimumRequestInterval;
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		byte[]? body = request.Content is null ? null
			: await request.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
		int attempt = 0;
		while (true)
		{
			await ThrottleAsync(cancellationToken).ConfigureAwait(false);
			using HttpRequestMessage copy = Clone(request, body);
			HttpResponseMessage response = await base.SendAsync(copy, cancellationToken).ConfigureAwait(false);
			if (response.StatusCode != HttpStatusCode.TooManyRequests || attempt >= _maxRetries)
			{
				response.RequestMessage = request;
				return response;
			}

			TimeSpan delay = GetDelay(response, attempt);
			attempt++;
			response.Dispose();
			await DeferAsync(delay, cancellationToken).ConfigureAwait(false);
		}
	}

	private async Task ThrottleAsync(CancellationToken cancellationToken)
	{
		await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			TimeSpan delay = _nextRequest - DateTimeOffset.UtcNow;
			if (delay > TimeSpan.Zero)
			{
				await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
			}

			_nextRequest = DateTimeOffset.UtcNow + _minimumInterval;
		}
		finally
		{
			_gate.Release();
		}
	}

	private async Task DeferAsync(TimeSpan delay, CancellationToken cancellationToken)
	{
		await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			DateTimeOffset next = DateTimeOffset.UtcNow + delay;
			if (next > _nextRequest)
			{
				_nextRequest = next;
			}
		}
		finally
		{
			_gate.Release();
		}
	}

	private static TimeSpan GetDelay(HttpResponseMessage response, int attempt)
	{
		TimeSpan delay = response.Headers.RetryAfter?.Delta
			?? (response.Headers.RetryAfter?.Date - DateTimeOffset.UtcNow)
			?? TimeSpan.FromSeconds(Math.Pow(2, attempt));
		return delay > TimeSpan.Zero ? delay : TimeSpan.Zero;
	}

	private static HttpRequestMessage Clone(HttpRequestMessage request, byte[]? body)
	{
		var copy = new HttpRequestMessage(request.Method, request.RequestUri)
		{
			Version = request.Version,
			VersionPolicy = request.VersionPolicy
		};
		foreach (var header in request.Headers)
		{
			copy.Headers.TryAddWithoutValidation(header.Key, header.Value);
		}

		foreach (var option in request.Options)
		{
			copy.Options.Set(new HttpRequestOptionsKey<object?>(option.Key), option.Value);
		}

		if (body is not null && request.Content is not null)
		{
			copy.Content = new ByteArrayContent(body);
			foreach (var header in request.Content.Headers)
			{
				copy.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
			}
		}

		return copy;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_gate.Dispose();
		}

		base.Dispose(disposing);
	}
}
