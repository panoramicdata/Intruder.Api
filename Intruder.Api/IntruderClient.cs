using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Intruder.Api.Handlers;
using Intruder.Api.Interfaces;
using Intruder.Api.Serialization;
using Refit;

namespace Intruder.Api;

/// <summary>Intruder REST API v1 client. Dispose to release the owned HTTP transport.</summary>
public sealed class IntruderClient : IDisposable
{
	private readonly HttpClient _httpClient;

	/// <summary>Creates a client with trial-safe pacing and three rate-limit retries.</summary>
	public IntruderClient(string token) : this(token, new IntruderClientOptions())
	{
	}

	/// <summary>Creates a client with explicit transport options.</summary>
	public IntruderClient(string token, IntruderClientOptions options)
		: this(token, options, new HttpClientHandler { AllowAutoRedirect = false })
	{
	}

	/// <summary>Creates a client with an owned custom transport, for testing or proxy configuration.</summary>
	public IntruderClient(string token, IntruderClientOptions options, HttpMessageHandler handler)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(token);
		ArgumentNullException.ThrowIfNull(options);
		ArgumentNullException.ThrowIfNull(handler);
		Transport = handler;
		_httpClient = new HttpClient(new RetryHandler(options, handler)) { BaseAddress = BaseAddress };
		_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
		_httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		var settings = new RefitSettings
		{
			UrlParameterFormatter = new IntruderUrlParameterFormatter(),
			ContentSerializer = new SystemTextJsonContentSerializer(new JsonSerializerOptions
			{
				DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
			})
		};
		Health = RestService.For<IHealth>(_httpClient, settings);
		Targets = RestService.For<ITargets>(_httpClient, settings);
		Licenses = RestService.For<ILicenses>(_httpClient, settings);
		Scans = RestService.For<IScans>(_httpClient, settings);
		ScanSchedules = RestService.For<IScanSchedules>(_httpClient, settings);
		Issues = RestService.For<IIssues>(_httpClient, settings);
		Tags = RestService.For<ITags>(_httpClient, settings);
		AttackSurface = RestService.For<IAttackSurface>(_httpClient, settings);
		AiPentests = RestService.For<IAiPentests>(_httpClient, settings);
	}

	/// <summary>Intruder v1 service root.</summary>
	public static Uri BaseAddress { get; } = new("https://api.intruder.io/v1/");

	internal HttpMessageHandler Transport { get; }

	/// <summary>Health endpoint.</summary>
	public IHealth Health { get; }

	/// <summary>Target inventory and management.</summary>
	public ITargets Targets { get; }

	/// <summary>License usage.</summary>
	public ILicenses Licenses { get; }

	/// <summary>Scans and execution history.</summary>
	public IScans Scans { get; }

	/// <summary>Scan schedules.</summary>
	public IScanSchedules ScanSchedules { get; }

	/// <summary>Issues, occurrences and comments.</summary>
	public IIssues Issues { get; }

	/// <summary>Account tags.</summary>
	public ITags Tags { get; }

	/// <summary>Network service observations.</summary>
	public IAttackSurface AttackSurface { get; }

	/// <summary>AI pentests, findings and runs.</summary>
	public IAiPentests AiPentests { get; }

	/// <summary>Releases the owned HTTP client, handlers and connections.</summary>
	public void Dispose() => _httpClient.Dispose();
}
