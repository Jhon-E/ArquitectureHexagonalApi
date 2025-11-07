using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace arquitecturaHexagonalAPI.dominio.Entities
{
    public record AddressEntity
    {
        [JsonPropertyName("street")]
        public string Calle { get; set; } = string.Empty;
        [JsonPropertyName("suite")]
        public string Suite { get; set; } = string.Empty;
        [JsonPropertyName("city")]
        public string Ciudad { get; set; } = string.Empty;
    }
}
