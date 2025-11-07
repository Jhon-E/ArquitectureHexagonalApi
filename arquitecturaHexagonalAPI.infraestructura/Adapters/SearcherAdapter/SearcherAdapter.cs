using arquitecturaHexagonalAPI.dominio.Entities;
using arquitecturaHexagonalAPI.dominio.Exceptions;
using arquitecturaHexagonalAPI.dominio.Ports.SearcherPorts;
using arquitecturaHexagonalAPI.dominio.Queries;
using arquitecturaHexagonalAPI.dominio.ValueObjects;
using arquitecturaHexagonalAPI.infraestructura.Clients;
using arquitecturaHexagonalAPI.infraestructura.DTOs;
using arquitecturaHexagonalAPI.infraestructura.Mappers;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace arquitecturaHexagonalAPI.infraestructura.Adapters.SearcherAdapter
{
    public class SearcherAdapter(JsonPlaceholderClient _httpClient) : IUserSearcherPort
    {
        public async Task<List<UserDto>> FindByDinamycParameters(DinamycQuery parameters)
        {
            List<UserDto> results = [];
            List<UserEntity> tempResults = await _httpClient.GetAllUsers();

            if (string.IsNullOrEmpty(parameters.Name)
                && parameters.Id == null
                && string.IsNullOrEmpty(parameters.UserName)
                && string.IsNullOrEmpty(parameters.Email)) {

                //CONVIERTO A DTO LOS RESULTADOS CUANDO NO SE ENVIAN FILTROS
                foreach (UserEntity userEntity in tempResults)
                {
                    if (userEntity == null) continue;
                    results.Add(UserMapper.ToDto(userEntity));
                }
                Console.WriteLine("HOLAA");
                return results; 

            }

            var query = tempResults.AsQueryable();

            if (!string.IsNullOrEmpty(parameters.Name))
                query = query.Where(u => u.Nombre.Contains(parameters.Name, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(parameters.UserName))
                query = query.Where(u => u.UserName.Contains(parameters.UserName, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(parameters.Email))
                query = query.Where(u => u.Correo.Contains(parameters.Email, StringComparison.OrdinalIgnoreCase));

            if (parameters.Id.HasValue)
                query = query.Where(u => u.UserId == parameters.Id.Value);

            tempResults = query.ToList();

            //CONVIERTO A DTO LOS RESULTADOS CON FILTROS
            foreach (UserEntity userEntity in tempResults)
            {
                if (userEntity == null) continue;
                results.Add(UserMapper.ToDto(userEntity));
            }

                return results;
        }

        public Task<List<UserDto>> FindByEmailAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<UserDto>> FindByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<UserDto>> FindByNameAsync(string nombre)
        {
            List<UserDto> results = [];
            List<UserEntity> tempResults = await _httpClient.GetAllUsers();

            foreach (UserEntity userEntity in tempResults)
            {
                if (userEntity == null) continue;
                results.Add(UserMapper.ToDto(userEntity));
            }

            if (nombre == null) return results;

            results = results.Where(u => !string.IsNullOrEmpty(u.Nombre) && u.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase)).ToList();
            
            return results;
        }

        public Task<List<UserDto>> FindByUserNameAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<UserEntity>> SearchAsync(CriteriosSearch criterios)
        {
            throw new NotImplementedException();
        }
    }
}
