using arquitecturaHexagonalAPI.dominio.Entities;
using arquitecturaHexagonalAPI.infraestructura.DTOs;

namespace arquitecturaHexagonalAPI.dominio.Ports.JsonPlaceholderPorts
{
    public interface IUserPort
    {
        Task<UserDto> FindByIdAsync(int id);
    }
}
