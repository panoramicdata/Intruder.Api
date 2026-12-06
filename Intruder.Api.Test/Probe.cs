using System.Net;
using System.Text;

namespace Intruder.Api.Test;

internal sealed class Probe(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
{
	internal List<string> Bodies { get; } = [];
	internal List<Uri> Uris { get; } = [];
	internal List<DateTimeOffset> Times { get; } = [];

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		request.Headers.Authorization!.Scheme.Should().Be("Bearer");
		request.Headers.Authorization.Parameter.Should().Be("test-token");
		Uris.Add(request.RequestUri!);
		Times.Add(DateTimeOffset.UtcNow);
		Bodies.Add(request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken));
		return await respond(request, cancellationToken);
	}

	internal static HttpResponseMessage Json(string payload, HttpStatusCode status)
	{
		return new HttpResponseMessage(status) { Content = new StringContent(payload, Encoding.UTF8, "application/json") };
	}

	internal IntruderClient Client()
	{
		return new IntruderClient("test-token", new IntruderClientOptions { MinimumRequestInterval = TimeSpan.Zero }, this);
	}
}
