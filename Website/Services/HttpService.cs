using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Linq;

namespace Webserver.Services
{
    public class HttpService
    {
        private static readonly HttpClient _sharedClient = new HttpClient();
        private readonly HttpClient _httpClient;
        private readonly Configuration _config = new Configuration();

        public HttpService() : this(_sharedClient) { }

        public HttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        Configuration C = new Configuration();

        public async Task<bool> CheckUrl(string url)
        {
            using var request = new HttpRequestMessage(HttpMethod.Head, url);

            try
            {
                var response = await _httpClient.SendAsync(request);

                bool exists = response.StatusCode == HttpStatusCode.OK;

                return exists;
            }
            catch
            {
                return false;
            }
            return false;
        }

        public async Task<string> GetContentTypeFromUrl(string url)
        {
            Console.WriteLine(url);
            using var request = new HttpRequestMessage(HttpMethod.Head, url);
            var defaultcontenttype = C.ReadConfigValue("Settings:DefaultContentType");
            try
            {
                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return defaultcontenttype;
                }

                return response.Content.Headers.ContentType?.MediaType
                       ?? defaultcontenttype;
            }
            catch
            {
                return defaultcontenttype;
            }
            return defaultcontenttype;
        }

        public async Task<long> GetContentSizeFromUrl(string url)
        {
            using var request = new HttpRequestMessage(HttpMethod.Head, url);
            try
            {
                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return 0;
                }

                return response.Content.Headers.ContentLength ?? 0;
            }
            catch
            {
                return 0;
            }
            return 0;
        }
    }
}