using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS
{
    public static partial class Query
    {
        /// <summary>
        /// Asynchronously fetches one orthophoto image, asking again when the answer is not usable imagery.
        /// <para>Transient transport failures are retried by <see cref="ResponseBytesAsync(HttpClient, string, int, System.TimeSpan, CancellationToken)"/>. The GUGiK WMS also reports faults with HTTP 200, as a service exception document or as a uniform white JPEG, so both are asked for again <see cref="Constants.OrtoFetch.RefetchCount"/> times.</para>
        /// <para>A tile that stays blank is returned as it is, because it is also how the service answers a year it holds no imagery for; check it with <see cref="IsOrtoJpegBlank(byte[])"/>.</para>
        /// </summary>
        /// <param name="httpClient">The HTTP client used to send the request.</param>
        /// <param name="url">The request URL.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>The image, possibly blank, or null when the arguments are missing, the request fails, or the service never answers with an image.</returns>
        public static async Task<byte[]?> OrtoImageBytesAsync(this HttpClient? httpClient, string? url, CancellationToken cancellationToken = default)
        {
            if (httpClient is null || string.IsNullOrWhiteSpace(url))
            {
                return null;
            }

            for (int attempt = 0; ; attempt++)
            {
                byte[]? result = await httpClient.ResponseBytesAsync(url, Constants.OrtoFetch.RetryCount, Constants.OrtoFetch.RetryDelay, cancellationToken).ConfigureAwait(false);
                if (result is null)
                {
                    return null;
                }

                bool isImage = result.IsOrtoImage();
                if (isImage && !result.IsOrtoJpegBlank())
                {
                    return result;
                }

                if (attempt >= Constants.OrtoFetch.RefetchCount)
                {
                    return isImage ? result : null;
                }

                await Task.Delay(Constants.OrtoFetch.RetryDelay, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
