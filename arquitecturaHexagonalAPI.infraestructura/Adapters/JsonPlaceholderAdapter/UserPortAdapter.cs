using arquitecturaHexagonalAPI.dominio.Entities;
using arquitecturaHexagonalAPI.dominio.Ports.JsonPlaceholderPorts;
using arquitecturaHexagonalAPI.infraestructura.Clients;
using arquitecturaHexagonalAPI.infraestructura.DTOs;
using arquitecturaHexagonalAPI.infraestructura.Mappers;

namespace arquitecturaHexagonalAPI.infraestructura.Adapters.JsonPlaceholderAdapter
{
    public class UserPortAdapter(JsonPlaceholderClient _httpClient) : IUserPort
    {
        public async Task<UserDto> FindByIdAsync(int id)
        {
            UserEntity userDto = await _httpClient.GetUserById(id);
            UserDto dto = UserMapper.ToDto(userDto);
            return dto;
        }
    }
}
