using Intruder.Api.Models;
using Refit;

namespace Intruder.Api.Interfaces;

/// <summary>API health and authenticated identity.</summary>
public interface IHealth
{
	/// <summary>Checks health and returns the authenticated user's email.</summary>
	[Get("/health/")]
	Task<Health> GetAsync(CancellationToken cancellationToken);
}
