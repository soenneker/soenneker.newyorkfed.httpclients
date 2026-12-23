using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.NewYorkFed.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for NewYorkFed.
/// </summary>
public interface INewYorkFedOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the shared HTTP client for NewYorkFed requests.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}


