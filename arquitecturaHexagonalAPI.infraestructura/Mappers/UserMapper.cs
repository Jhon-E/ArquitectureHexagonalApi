using arquitecturaHexagonalAPI.dominio.Entities;
using arquitecturaHexagonalAPI.infraestructura.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arquitecturaHexagonalAPI.infraestructura.Mappers
{
    public static class UserMapper
    {
        public static UserDto ToDto (UserEntity user)
        {
            if (user == null) throw new ArgumentNullException("user");

            return new UserDto()
            {
                Id = user.UserId,
                UserName = user.UserName,
                Nombre = user.Nombre,
                Email = user.Correo,
                Direccion = user.Direccion,
                Company = user.Company,
            };
        }
    }
}
