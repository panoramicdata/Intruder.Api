using Microsoft.Extensions.Configuration;

namespace Intruder.Api.IntegrationTest;

public sealed class IntruderFixture : IDisposable
{
	public IntruderFixture()
	{
		IConfigurationRoot configuration = new ConfigurationBuilder()
			.AddUserSecrets<IntruderFixture>()
			.AddEnvironmentVariables()
			.Build();
		string? token = configuration["Intruder:Token"];
		if (string.IsNullOrWhiteSpace(token))
		{
			throw new InvalidOperationException(
				"Intruder integration tests require a personal API token. Set user secret 'Intruder:Token' " +
				"for Intruder.Api.IntegrationTest (UserSecretsId: intruder-api-integration-tests), or set " +
				"environment variable 'Intruder__Token'. To resolve Passbolt resource 'intruder', run " +
				"./Run-IntegrationTests.ps1 -UsePassbolt. Tests fail when credentials are missing; they are not skipped.");
		}

		Client = new IntruderClient(token, new IntruderClientOptions { MinimumRequestInterval = TimeSpan.FromMilliseconds(1050) });
		(configuration as IDisposable)?.Dispose();
	}

	internal IntruderClient Client { get; }

	public void Dispose() => Client.Dispose();
}
