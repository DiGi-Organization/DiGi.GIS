using DiGi.Core.Classes;
using DiGi.Geometry.Planar.Classes;
using DiGi.GIS.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS
{
    public static partial class Query
    {
        /// <summary>
        /// Asynchronously retrieves a dictionary of byte arrays for specified years based on the provided building's geometry and image parameters.
        /// </summary>
        /// <param name="building2D">The 2D building object used to determine the area of interest.</param>
        /// <param name="years">A collection of years for which to retrieve data.</param>
        /// <param name="offset">The offset value applied to the image capture.</param>
        /// <param name="width">The desired width of the retrieved images.</param>
        /// <param name="squared">Indicates whether the resulting images should be squared.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a dictionary mapping years to their corresponding byte arrays, or null if the building or years collection is null.</returns>
        public static async Task<Dictionary<int, byte[]>?> BytesDictionary(this Building2D? building2D, IEnumerable<int>? years, double offset = 5, double width = 320, bool squared = false)
        {
            if (building2D == null || years == null)
            {
                return null;
            }

            Dictionary<int, string>? ortoDataUrlDictionary = OrtoDataUrlDictionary(building2D, years, offset, width, squared);

            return await BytesDictionary(ortoDataUrlDictionary);
        }

        /// <summary>
        /// Asynchronously retrieves a dictionary of byte arrays for a range of years based on the provided building's geometry and image parameters.
        /// </summary>
        /// <param name="building2D">The 2D building object used to determine the area of interest.</param>
        /// <param name="years">The range of years for which to retrieve data.</param>
        /// <param name="offset">The offset value applied to the image capture.</param>
        /// <param name="width">The desired width of the retrieved images.</param>
        /// <param name="squared">Indicates whether the resulting images should be squared.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a dictionary mapping years to their corresponding byte arrays, or null if the building or range is null.</returns>
        public static async Task<Dictionary<int, byte[]>?> BytesDictionary(this Building2D? building2D, Range<int>? years, double offset = 5, double width = 320, bool squared = false)
        {
            if (building2D == null || years == null)
            {
                return null;
            }

            List<int> years_Temp = [];
            for (int i = years.Min; i <= years.Max; i++)
            {
                years_Temp.Add(i);
            }

            return await BytesDictionary(building2D, years_Temp, offset, width, squared);
        }

        /// <summary>
        /// Asynchronously downloads data from a dictionary of URLs and returns the results as byte arrays.
        /// <para>Validated like <see cref="BytesDictionary(HttpClient, Dictionary{int, string}, int, CancellationToken)"/>.</para>
        /// </summary>
        /// <param name="ortoDataUrlDictionary">A dictionary mapping years to their respective data source URLs.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a dictionary mapping years to the downloaded images, or null if the input dictionary is null or empty or any year could not be fetched.</returns>
        public static async Task<Dictionary<int, byte[]>?> BytesDictionary(this Dictionary<int, string>? ortoDataUrlDictionary)
        {
            if (ortoDataUrlDictionary == null || ortoDataUrlDictionary.Count == 0)
            {
                return null;
            }

            using HttpClient httpClient = new();

            return await BytesDictionary(httpClient, ortoDataUrlDictionary);
        }

        /// <summary>
        /// Asynchronously retrieves a dictionary of byte arrays for specified years within a bounding box at a given scale.
        /// </summary>
        /// <param name="boundingBox2D">The 2D bounding box defining the area of interest.</param>
        /// <param name="years">A collection of years for which to retrieve data.</param>
        /// <param name="scale">The scale factor used for the request.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a dictionary mapping years to their corresponding byte arrays, or null if inputs are invalid or the bounding box area is too small.</returns>
        public static async Task<Dictionary<int, byte[]>?> BytesDictionary(this BoundingBox2D? boundingBox2D, IEnumerable<int>? years, double scale)
        {
            if (years == null)
            {
                return null;
            }

            if (boundingBox2D == null || boundingBox2D.GetArea() < 1)
            {
                return null;
            }

            Dictionary<int, string>? ortoDataUrlDictionary = OrtoDataUrlDictionary(boundingBox2D, years, scale);

            return await BytesDictionary(ortoDataUrlDictionary);
        }

        /// <summary>
        /// Asynchronously retrieves a dictionary of byte arrays for specified years within a bounding box using a provided HttpClient.
        /// </summary>
        /// <param name="httpClient">The HTTP client used to perform the network requests.</param>
        /// <param name="boundingBox2D">The 2D bounding box defining the area of interest.</param>
        /// <param name="years">A collection of years for which to retrieve data.</param>
        /// <param name="scale">The scale factor used for the request.</param>
        /// <param name="initialRequestCount">The maximum number of concurrent network requests allowed.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. A cancel stops the running requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a dictionary mapping years to their corresponding byte arrays, or null if inputs are invalid.</returns>
        public static async Task<Dictionary<int, byte[]>?> BytesDictionary(this HttpClient httpClient, BoundingBox2D? boundingBox2D, IEnumerable<int>? years, double scale, int initialRequestCount = 8, CancellationToken cancellationToken = default)
        {
            if (years == null || httpClient is null)
            {
                return null;
            }

            if (boundingBox2D == null || boundingBox2D.GetArea() < 1)
            {
                return null;
            }

            Dictionary<int, string>? ortoDataUrlDictionary = OrtoDataUrlDictionary(boundingBox2D, years, scale);

            return await BytesDictionary(httpClient, ortoDataUrlDictionary, initialRequestCount, cancellationToken);
        }

        /// <summary>
        /// Asynchronously downloads data from a dictionary of URLs using a provided HttpClient and a concurrency limit.
        /// <para>The limit counts for this read only; use <see cref="BytesDictionary(HttpClient, Dictionary{int, string}, SemaphoreSlim, CancellationToken)"/> to share one limit between several reads.</para>
        /// </summary>
        /// <param name="httpClient">The HTTP client used to perform the network requests.</param>
        /// <param name="ortoDataUrlDictionary">A dictionary mapping years to their respective data source URLs.</param>
        /// <param name="initialRequestCount">The maximum number of concurrent network requests allowed.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. A cancel stops the running requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a dictionary mapping years to the downloaded images, or null if inputs are invalid or any year could not be fetched.</returns>
        public static async Task<Dictionary<int, byte[]>?> BytesDictionary(this HttpClient httpClient, Dictionary<int, string>? ortoDataUrlDictionary, int initialRequestCount = 8, CancellationToken cancellationToken = default)
        {
            using SemaphoreSlim semaphoreSlim = new(initialRequestCount);

            return await BytesDictionary(httpClient, ortoDataUrlDictionary, semaphoreSlim, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Asynchronously downloads data from a dictionary of URLs using a provided HttpClient and a limit of concurrent requests that other reads may share.
        /// <para>Every image is fetched with <see cref="OrtoImageBytesAsync(HttpClient, string, CancellationToken)"/>. A year that cannot be fetched fails the whole read, and the requests of the other years are stopped.</para>
        /// <para>A year that stays blank is left out of the result when it is before the first imagery or not over yet. Any other blank year fails the whole read: the service repeats the nearest earlier imagery for a year with no flight, so a blank tile there is a fault of the service.</para>
        /// </summary>
        /// <param name="httpClient">The HTTP client used to perform the network requests.</param>
        /// <param name="ortoDataUrlDictionary">A dictionary mapping years to their respective data source URLs.</param>
        /// <param name="semaphoreSlim">The limit of concurrent network requests, shared by every read it is given to; the caller owns it.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. A cancel stops the running requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a dictionary mapping years to the downloaded images, or null if inputs are invalid, any year could not be fetched, or a year is blank that must have imagery.</returns>
        public static async Task<Dictionary<int, byte[]>?> BytesDictionary(this HttpClient httpClient, Dictionary<int, string>? ortoDataUrlDictionary, SemaphoreSlim? semaphoreSlim, CancellationToken cancellationToken = default)
        {
            if (ortoDataUrlDictionary == null || ortoDataUrlDictionary.Count == 0 || httpClient == null || semaphoreSlim == null)
            {
                return null;
            }

            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            List<Task<KeyValuePair<int, byte[]?>>> tasks = [.. ortoDataUrlDictionary.Select(async entry => {
                    byte[]? bytes = null;
                    try
                    {
                        await semaphoreSlim.WaitAsync(cancellationTokenSource.Token).ConfigureAwait(false);
                        try
                        {
                            bytes = await httpClient.OrtoImageBytesAsync(entry.Value, cancellationTokenSource.Token).ConfigureAwait(false);
                        }
                        finally
                        {
                            semaphoreSlim.Release();
                        }
                    }
                    catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
                    {
                        // Another year failed or the caller cancelled; the latter is rethrown once every request has ended.
                    }

                    // The read fails as a whole, so the other years need not be asked for any more.
                    if (bytes is null)
                    {
                        cancellationTokenSource.Cancel();
                    }

                    return new KeyValuePair<int, byte[]?>(entry.Key, bytes);
                })];

            KeyValuePair<int, byte[]?>[] keyValuePairs = await Task.WhenAll(tasks).ConfigureAwait(false);

            cancellationToken.ThrowIfCancellationRequested();

            Dictionary<int, byte[]> finalDictionary = [];
            List<int> years_Blank = [];
            foreach (KeyValuePair<int, byte[]?> keyValuePair in keyValuePairs)
            {
                // A year that could not be fetched fails the whole read: a shortened series would be taken for a complete one.
                if (keyValuePair.Value is null)
                {
                    return null;
                }

                if (keyValuePair.Value.IsOrtoJpegBlank())
                {
                    years_Blank.Add(keyValuePair.Key);
                }
                else
                {
                    finalDictionary[keyValuePair.Key] = keyValuePair.Value;
                }
            }

            // Imagery once there is repeated every later year, so a blank year after it is a fault of the service. Only the current year may have none yet.
            if (finalDictionary.Count != 0)
            {
                int year_First = finalDictionary.Keys.Min();
                int year_Current = DateTime.UtcNow.Year;
                if (years_Blank.Any(x => x > year_First && x < year_Current))
                {
                    return null;
                }
            }

            return finalDictionary;
        }
    }
}