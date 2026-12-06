namespace Intruder.Api;

/// <summary>Transport configuration, captured when the client is constructed.</summary>
public sealed class IntruderClientOptions
{
	/// <summary>Retries after an explicit 429 response. Defaults to three; other errors are not retried.</summary>
	public int MaxRetries { get; init; } = 3;

	/// <summary>Minimum interval between request starts, shared across this client's endpoints and retries.
	/// Defaults to one second for trial accounts. Multiple clients share the user's server quota.</summary>
	public TimeSpan MinimumRequestInterval { get; init; } = TimeSpan.FromSeconds(1);
}
