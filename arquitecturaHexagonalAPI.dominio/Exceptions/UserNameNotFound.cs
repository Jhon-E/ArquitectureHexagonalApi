using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arquitecturaHexagonalAPI.dominio.Exceptions
{
    public class UserNameNotFound : DomainNotFoundExceptions
    {
        protected UserNameNotFound(string nombre) : base($"No se encontró el usuario con nombre {nombre}.")
        {
        }
    }
}
