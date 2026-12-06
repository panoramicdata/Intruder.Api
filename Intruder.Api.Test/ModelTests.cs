using System.Text.Json;
using Intruder.Api.Models;

namespace Intruder.Api.Test;

public sealed class ModelTests
{
	private static readonly JsonSerializerOptions _settings = new() { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull };
	[Fact]
	public void BulkAcceptanceAndCreatedTargetsHaveDifferentShapes()
	{
		BulkTargetResponse queued = JsonSerializer.Deserialize<BulkTargetResponse>("{\"detail\":\"Targets are being added\"}")!;
		queued.Detail.Should().Be("Targets are being added");
		queued.Targets.Should().BeNull();
		BulkTargetResponse created = JsonSerializer.Deserialize<BulkTargetResponse>("[]")!;
		created.Targets.Should().BeEmpty();
		created.Detail.Should().BeNull();
	}

	[Fact]
	public void BulkResponsesSerializeBackToTheShapeTheyWereReadFrom()
	{
		JsonSerializer.Serialize(new BulkTargetResponse { Targets = [] }).Should().Be("[]");
		JsonSerializer.Serialize(new BulkTargetResponse { Detail = "Targets are being added" })
			.Should().Be("{\"detail\":\"Targets are being added\"}");
		JsonSerializer.Serialize(new BulkTargetResponse(), _settings).Should().Be("{\"detail\":\"\"}");
	}

	[Fact]
	public void ModelsRetainUnknownStatusAndAdditionalFields()
	{
		string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Models/Scan.json"));
		using JsonDocument doc = JsonDocument.Parse(json);
		var properties = doc.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => (object?)p.Value.Clone());
		properties["status"] = "future_status";
		properties["new_field"] = "new value";
		Scan scan = JsonSerializer.Deserialize<Scan>(JsonSerializer.Serialize(properties))!;
		scan.Status.Should().Be("future_status");
		scan.AdditionalData!["new_field"].GetString().Should().Be("new value");
		scan.StartTime.Should().Be(new DateTimeOffset(2026, 12, 1, 3, 0, 0, TimeSpan.Zero));
	}

	[Fact]
	public void MissingRequiredEvidenceIsNotSilentlyDefaulted()
	{
		Action action = () => JsonSerializer.Deserialize<Scan>("{\"id\":42}");
		action.Should().Throw<JsonException>();
	}

	[Fact]
	public void PartialScheduleUpdateOmitsUnsetFieldsButKeepsFalse()
	{
		string json = JsonSerializer.Serialize(new UpdateScanScheduleRequest { Throttled = false }, _settings);
		json.Should().Be("{\"throttled\":false}");
	}
}
