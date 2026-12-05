using System.Text.Json;
using System.Text.Json.Serialization;
using Intruder.Api.Models;

namespace Intruder.Api.Serialization;

internal sealed class BulkTargetResponseConverter : JsonConverter<BulkTargetResponse>
{
	public override BulkTargetResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		ArgumentNullException.ThrowIfNull(typeToConvert);
		if (reader.TokenType == JsonTokenType.StartArray)
		{
			return new BulkTargetResponse { Targets = JsonSerializer.Deserialize<List<Target>>(ref reader, options) };
		}

		ErrorDetail detail = JsonSerializer.Deserialize<ErrorDetail>(ref reader, options)
			?? throw new JsonException("Missing bulk target acceptance detail.");
		return new BulkTargetResponse { Detail = detail.Detail };
	}

	public override void Write(Utf8JsonWriter writer, BulkTargetResponse value, JsonSerializerOptions options)
	{
		ArgumentNullException.ThrowIfNull(value);
		if (value.Targets is not null)
		{
			JsonSerializer.Serialize(writer, value.Targets, options);
			return;
		}

		JsonSerializer.Serialize(writer, new ErrorDetail { Detail = value.Detail ?? string.Empty }, options);
	}
}
