using System.Net.Http.Json;

namespace arquitecturaHexagonalAPI.infraestructura.Clients
{
    public abstract class BaseRestClient
    {
        private readonly HttpClient _httpClient;

        protected BaseRestClient(HttpClient httpClient, string baseUrl)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(baseUrl);

            var headers = GetHeaders();
            foreach (var header in headers)
            {
                if (!_httpClient.DefaultRequestHeaders.Contains(header.Key))
                    _httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
            }
        }
        protected abstract Dictionary<string, string> GetHeaders();
        public virtual async Task<R?> GetAsync<R>(string uri)
        {
            var response = await _httpClient.GetAsync(uri);

            response.EnsureSuccessStatusCode();

            return await MapResponseAsync<R>(response);
        }
        protected virtual async Task<R?> MapResponseAsync<R>(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Error en la solicitud: {(int)response.StatusCode} - {response.ReasonPhrase}");

            return await response.Content.ReadFromJsonAsync<R>();
        }
    }
}
