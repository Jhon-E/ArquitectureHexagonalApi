using arquitecturaHexagonalAPI.dominio.Entities;
using arquitecturaHexagonalAPI.dominio.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arquitecturaHexagonalAPI.dominio.Ports.SearcherPorts
{
    public interface IUserSearcherBasePort
    {
        Task<IEnumerable<UserEntity>> SearchAsync(CriteriosSearch criterios);
    }
}
