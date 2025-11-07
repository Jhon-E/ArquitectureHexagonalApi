using arquitecturaHexagonalAPI.dominio.Entities;
using arquitecturaHexagonalAPI.dominio.Queries;
using arquitecturaHexagonalAPI.dominio.ValueObjects;
using arquitecturaHexagonalAPI.infraestructura.DTOs;

namespace arquitecturaHexagonalAPI.dominio.Ports.SearcherPorts
{
    public interface IUserSearcherPort : IUserSearcherBasePort
    {
        Task<List<UserDto>> FindByIdAsync(int id);
        Task<List<UserDto>> FindByNameAsync(string? nombre);
        Task<List<UserDto>> FindByUserNameAsync(int id);
        Task<List<UserDto>> FindByEmailAsync(int id);
        Task<List<UserDto>> FindByDinamycParameters(DinamycQuery parameters);
    }
}
