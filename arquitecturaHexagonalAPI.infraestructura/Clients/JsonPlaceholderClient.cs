using arquitecturaHexagonalAPI.dominio.Entities;
using System.Net;
using System.Net.Http.Headers;

namespace arquitecturaHexagonalAPI.infraestructura.Clients
{
    public class JsonPlaceholderClient : BaseRestClient
    {
        public JsonPlaceholderClient(HttpClient webClient)
        : base(webClient, "https://jsonplaceholder.typicode.com")
        {
        }
        protected override Dictionary<string, string> GetHeaders()
        {
            return new Dictionary<string, string>
            {
                { "Accept", "application/json" },
                { "User-Agent", "HexagonalAPI/1.0" }
            };
        }
        public async Task<UserEntity?> GetUserById(int id)
        {
            return await GetAsync<UserEntity>($"/users/{id}");
        }
        public async Task<List<UserEntity>> GetAllUsers()
        {
            List<UserEntity> results = await GetAsync<List<UserEntity>>("/users/");

            return results;
        }
    }
}
