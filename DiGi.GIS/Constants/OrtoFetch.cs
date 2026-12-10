using System;

namespace DiGi.GIS.Constants
{
    /// <summary>
    /// Provides the retry parameters of the orthophoto image download (<see cref="Query.OrtoImageBytesAsync(System.Net.Http.HttpClient, string, System.Threading.CancellationToken)"/>).
    /// </summary>
    public static class OrtoFetch
    {
        /// <summary>
        /// The number of times one request is retried after a transient transport failure.
        /// </summary>
        public const int RetryCount = 2;

        /// <summary>
        /// The number of times an image is asked for again when the service answers a blank tile or something that is not an image.
        /// </summary>
        public const int RefetchCount = 2;

        /// <summary>
        /// The delay before a refetch, and before the first transport retry (doubling after that).
        /// </summary>
        public static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(500);
    }
}
