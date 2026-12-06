using Refit;

namespace Intruder.Api.Options;

/// <summary>Limit/offset pagination; Intruder defaults to 25 and permits at most 100.</summary>
public record PageOptions
{
	/// <summary>Number of results, between 1 and 100.</summary>
	[AliasAs("limit")]
	public int Limit
	{
		get;
		init
		{
			ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);
			ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 100);
			field = value;
		}
	} = 25;

	/// <summary>Zero-based starting offset.</summary>
	[AliasAs("offset")]
	public int Offset
	{
		get;
		init
		{
			ArgumentOutOfRangeException.ThrowIfNegative(value);
			field = value;
		}
	}
}
