using arquitecturaHexagonalAPI.dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arquitecturaHexagonalAPI.infraestructura.DTOs
{
    public record UserDto
    {
        public int Id {  get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public CompanyEntity? Company { get; set; }
        public AddressEntity? Direccion { get; set; }

    }
}
