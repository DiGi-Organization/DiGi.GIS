using DiGi.Core.Classes;
using DiGi.GIS.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS
{
    public static partial class Create
    {
        /// <summary>
        /// Asynchronously fetches the yearly orthophotos of every building of a batch.
        /// <para>The buildings overlap under one limit of concurrent requests, so the end of one series does not leave the connection idle. Each series is the one <see cref="OrtoDatas(HttpClient, Building2D, Range{int}, double, double, bool, bool, SemaphoreSlim, IEnumerable{OrtoSheet}, CancellationToken)"/> gives.</para>
        /// <para>A service that does not answer costs minutes per building in retries. Once <paramref name="failureCountMax"/> buildings failed and none succeeded, the rest of the batch is not tried and is named nowhere in the result.</para>
        /// </summary>
        /// <param name="httpClient">The HTTP client used to perform the network requests.</param>
        /// <param name="ortoDatasBatch">The buildings and the image settings.</param>
        /// <param name="requestCount">The number of concurrent requests over all buildings together.</param>
        /// <param name="failureCountMax">The number of failed buildings, without a single series, after which the batch is given up.</param>
        /// <param name="progress">Told the number of finished buildings after each one.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests. A cancel stops the running requests.</param>
        /// <returns>The result in the order of the batch, or null when the input is unusable.</returns>
        public static async Task<OrtoDatasBatchResult?> OrtoDatasBatchResultAsync(this HttpClient? httpClient, OrtoDatasBatch? ortoDatasBatch, int requestCount = 8, int failureCountMax = 3, IProgress<int>? progress = null, CancellationToken cancellationToken = default)
        {
            if (httpClient is null || requestCount < 1 || ortoDatasBatch?.OrtoDatasBatchItems is not List<OrtoDatasBatchItem> ortoDatasBatchItems || ortoDatasBatch.Years is not Range<int> years)
            {
                return null;
            }

            List<Building2D> building2Ds = [];
            foreach (OrtoDatasBatchItem ortoDatasBatchItem in ortoDatasBatchItems)
            {
                if (ortoDatasBatchItem.Building2D is Building2D building2D && !string.IsNullOrWhiteSpace(building2D.Reference))
                {
                    building2Ds.Add(building2D);
                }
            }

            using SemaphoreSlim semaphoreSlim = new(requestCount);
            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            object lockObject = new();
            int count = 0;
            int count_Failed = 0;
            bool succeeded = false;

            async Task<(bool Tried, OrtoDatas? OrtoDatas)> OrtoDatasAsync(Building2D building2D)
            {
                OrtoDatas? ortoDatas;
                try
                {
                    ortoDatas = await OrtoDatas(httpClient, building2D, years, ortoDatasBatch.Offset, ortoDatasBatch.Width, ortoDatasBatch.Reduce, ortoDatasBatch.Squared, semaphoreSlim, cancellationToken: cancellationTokenSource.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
                {
                    // Given up, or cancelled by the caller; the latter is rethrown once every building has ended.
                    return (false, null);
                }

                lock (lockObject)
                {
                    count++;
                    if (ortoDatas is null)
                    {
                        count_Failed++;
                        if (!succeeded && count_Failed >= failureCountMax)
                        {
                            cancellationTokenSource.Cancel();
                        }
                    }
                    else
                    {
                        succeeded = true;
                    }

                    progress?.Report(count);
                }

                return (true, ortoDatas);
            }

            (bool Tried, OrtoDatas? OrtoDatas)[] results = await Task.WhenAll(building2Ds.Select(OrtoDatasAsync)).ConfigureAwait(false);

            cancellationToken.ThrowIfCancellationRequested();

            List<OrtoDatas> ortoDatasList = [];
            List<string> references_Empty = [];
            List<string> references_Failed = [];
            for (int i = 0; i < results.Length; i++)
            {
                if (!results[i].Tried)
                {
                    continue;
                }

                string reference = building2Ds[i].Reference!;
                if (results[i].OrtoDatas is not OrtoDatas ortoDatas)
                {
                    references_Failed.Add(reference);
                }
                else if (!ortoDatas.Any())
                {
                    references_Empty.Add(reference);
                }
                else
                {
                    ortoDatasList.Add(ortoDatas);
                }
            }

            return new OrtoDatasBatchResult(ortoDatasList, references_Empty, references_Failed);
        }
    }
}
