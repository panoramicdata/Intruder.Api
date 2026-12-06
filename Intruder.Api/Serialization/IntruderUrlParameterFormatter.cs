using Refit;

namespace Intruder.Api.Serialization;

internal sealed class IntruderUrlParameterFormatter : DefaultUrlParameterFormatter
{
	public override string? Format(object? value, IParameterAttributeProvider attributeProvider, Type type)
	{
		if (value is bool boolean)
		{
			return boolean ? "true" : "false";
		}

		if (value is "." or "..")
		{
			throw new ArgumentException("Dot segments cannot be used as API path or query values.", nameof(value));
		}

		return base.Format(value, attributeProvider, type);
	}
}
