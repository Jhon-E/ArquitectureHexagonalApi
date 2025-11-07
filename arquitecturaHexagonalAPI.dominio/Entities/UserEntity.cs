using System.Text.Json.Serialization;

namespace arquitecturaHexagonalAPI.dominio.Entities
{
    public record UserEntity
    {
        [JsonPropertyName("id")]
        public int UserId {  get; set; }
        [JsonPropertyName("name")]
        public string Nombre { get; set; } = string.Empty;
        [JsonPropertyName("username")]
        public string UserName { get; set; } = string.Empty;
        [JsonPropertyName("email")]
        public string Correo { get; set; } = string.Empty;
        [JsonPropertyName("phone")]
        public string Tel { get;set; } = string.Empty;
        [JsonPropertyName("website")]
        public string Website { get; set; } = string.Empty;
        [JsonPropertyName("company")]
        public CompanyEntity? Company { get; set; }

        [JsonPropertyName("address")]
        public AddressEntity? Direccion { get; set; }

    }
}
