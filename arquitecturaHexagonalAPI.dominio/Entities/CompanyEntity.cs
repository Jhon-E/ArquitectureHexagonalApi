using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace arquitecturaHexagonalAPI.dominio.Entities
{
    public record CompanyEntity
    {
    [JsonPropertyName("name")]
    public string Compania { get; set; } = string.Empty;
    [JsonPropertyName("catchPhrase")]
    public string Slogan {  get; set; } = string.Empty;
    [JsonPropertyName("bs")]
    public string Bs { get; set; } = string.Empty;
    }
}
