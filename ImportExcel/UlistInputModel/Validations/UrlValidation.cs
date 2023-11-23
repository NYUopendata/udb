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
        private Queue<(string id, string url)> urlQueue;
        private readonly List<Task<(string id, string url, bool isAccessible)>> taskList;
        private int batchSize;

        public UrlValidation(int maxConcurrentRequests = 1, int size = 10)
        {
            batchSize = size;
            semaphore = new SemaphoreSlim(maxConcurrentRequests);
            httpClient.Timeout = TimeSpan.FromSeconds(3);
            urlQueue = new Queue<(string id, string url)>();
            taskList = new List<Task<(string id, string url, bool isAccessible)>>();
        }

        public void SetMaxCurrentRequests(int maxConcurrentRequests)
        {
            if (!urlQueue.Any() && !taskList.Any()) // Check if processing is in progress
            {
                semaphore = new SemaphoreSlim(maxConcurrentRequests);
            }
            else
            {
                // Handle the case where processing is already in progress, e.g., throw an exception or log a warning
            }
        }

        public void SetBatchSize(int size)
        {
            batchSize = size;
        }

        public void AddUrl(string id, string url)
        {
            urlQueue.Enqueue((id, url));
        }

        public async Task<IEnumerable<(string id, string url, bool isAccessible)>> ValidateUrlsAsync()
        {
            var results = new List<(string id, string url, bool isAccessible)>();

            while (urlQueue.Count > 0)
            {
                while (taskList.Count < batchSize && urlQueue.Count > 0)
                {
                    var (id, url) = urlQueue.Dequeue();
                    taskList.Add(CheckUrlAccessibility(id, url));
                }

                var completedTasks = await Task.WhenAll(taskList);
                results.AddRange(completedTasks);
                taskList.Clear();
            }

            return results;
        }

        private async Task<(string id, string url, bool isAccessible)> CheckUrlAccessibility(string id, string url)
        {
            bool isAccessible = await IsUrlAccessible(url);
            return (id, url, isAccessible);
        }

        private async Task<bool> IsUrlAccessible(string url)
        {
            await semaphore.WaitAsync();
            try
            {
                var response = await httpClient.GetAsync(url);
                Console.WriteLine($"Url: {url}, Status: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Url: {url}, Exception: {ex.Message}");
                return false;
            }
            finally
            {
                semaphore.Release();
            }
        }
    }
}