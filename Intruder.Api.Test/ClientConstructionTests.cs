namespace Intruder.Api.Test;

public sealed class ClientConstructionTests
{
	[Fact]
	public void TokenOnlyConstructorUsesTransportThatDoesNotFollowRedirects()
	{
		using var client = new IntruderClient("test-token");
		AssertNoRedirectTransport(client);
	}

	[Fact]
	public void OptionsConstructorUsesTransportThatDoesNotFollowRedirects()
	{
		using var client = new IntruderClient("test-token", new IntruderClientOptions { MaxRetries = 0 });
		AssertNoRedirectTransport(client);
	}

	[Theory]
	[InlineData("")]
	[InlineData(" ")]
	public void BlankTokensAreRejected(string token)
	{
		Action action = () => _ = new IntruderClient(token);
		action.Should().Throw<ArgumentException>();
	}

	private static void AssertNoRedirectTransport(IntruderClient client)
	{
		client.Transport.Should().BeOfType<HttpClientHandler>().Which.AllowAutoRedirect.Should().BeFalse();
		client.Health.Should().NotBeNull();
		client.AiPentests.Should().NotBeNull();
	}
}
