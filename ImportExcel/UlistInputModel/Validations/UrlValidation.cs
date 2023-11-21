using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Validations
{
    public sealed class UrlValidation
    {
        private static HttpClient httpClient = new HttpClient();
        private SemaphoreSlim semaphore;

        // Constructor to set the maximum number of concurrent tasks
        public UrlValidation()
        {
            httpClient.Timeout = TimeSpan.FromSeconds(10);
        }

        public void SetMaxCurrentRequests(int maxConcurrentRequests)
        {
            semaphore = new SemaphoreSlim(maxConcurrentRequests);
        }

        // Check a single URL
        private async Task<bool> IsUrlAccessible(string url)
        {
            await semaphore.WaitAsync();

            try
            {
                var response = await httpClient.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
            finally
            {
                semaphore.Release();
            }
        }

        public async Task<List<(string id, string url)>> ProcessUrlsInBatches(
            IEnumerable<(string id, string url)> urlPairs
            , int batchSize)
        {
            var tasks = new List<Task<bool>>();
            var urlPairsInBatch = new List<(string id, string url)>();
            var errorUrlPairs = new List<(string id, string url)>();

            foreach (var (id, url) in urlPairs)
            {
                tasks.Add(IsUrlAccessible(url));
                urlPairsInBatch.Add((id, url));

                if (tasks.Count == batchSize)
                {
                    await ProcessBatch(tasks, urlPairsInBatch, errorUrlPairs);
                    urlPairsInBatch.Clear();
                }
            }

            if (tasks.Any())
            {
                await ProcessBatch(tasks, urlPairsInBatch, errorUrlPairs); // Process the last batch
            }

            return errorUrlPairs;
        }

        private async Task ProcessBatch(
            List<Task<bool>> tasks
            , List<(string id, string url)> urlPairsInBatch
            , List<(string id, string url)> errorUrlPairs)
        {
            var results = await Task.WhenAll(tasks);
            var urlResultPairs = urlPairsInBatch.Zip(results, (urlPair, result) => (urlPair, result));

            foreach (var (urlPair, isAccessible) in urlResultPairs)
            {
                if (!isAccessible)
                {
                    errorUrlPairs.Add(urlPair);
                }
                // Additional logging or processing can be done here
            }

            tasks.Clear(); // Clear the batch
        }
    }
}