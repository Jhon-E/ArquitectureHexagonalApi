using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arquitecturaHexagonalAPI.infraestructura.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(string userId, string username, IEnumerable<string>? roles = null);
    }
}
