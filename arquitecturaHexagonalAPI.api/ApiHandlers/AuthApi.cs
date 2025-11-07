using arquitecturaHexagonalAPI.infraestructura.Interfaces;
using Microsoft.AspNetCore.Identity.Data;

namespace arquitecturaHexagonalAPI.aplicacion.ApiHandlers
{
    public static class MapTokenApi
    {
        public static RouteGroupBuilder MapAuthApi(this RouteGroupBuilder group)
        {
            group.MapPost("/", (LoginRequest request, ITokenService tokenService) =>
            {
                if (request.Email == "admin@gmail.com" && request.Password == "123456789")
                {
                    var token = tokenService.GenerateToken(userId: "1", username: request.Email, roles: ["Admin"]);
                    return Results.Ok(new { token });
                }

                if (request.Email == "jhone@gmail.com" && request.Password == "1234")
                {
                    var token = tokenService.GenerateToken(userId: "2", username: request.Email, roles: ["User"]);
                    return Results.Ok(new { token });
                }

                return Results.Unauthorized();
            });

            return group;
        }
    }
}
