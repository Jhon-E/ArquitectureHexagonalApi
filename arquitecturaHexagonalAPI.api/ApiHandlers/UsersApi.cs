using arquitecturaHexagonalAPI.dominio.Ports.JsonPlaceholderPorts;
using arquitecturaHexagonalAPI.dominio.Ports.SearcherPorts;
using arquitecturaHexagonalAPI.dominio.Queries;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ArquitecturaHexagonalAPI.Api.ApiHandlers
{
    public static class MapUsersApi
    {
        public static RouteGroupBuilder MapUsersApiEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/getById", async (IUserPort userPort, int id) =>
            {
                var result = await userPort.FindByIdAsync(id);
                return Results.Ok(result);
            });

            group.MapGet("/getAllByParameters", async (IUserSearcherPort _userPort, [AsParameters] DinamycQuery parameters, ClaimsPrincipal user) =>
            {
                try
                {
                    var userId = user.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
                    var username = user.Identity?.Name;

                    var result = await _userPort.FindByDinamycParameters(parameters);
                    return Results.Ok(new { requestedBy = username, userId, data = result });
                }
                catch (HttpRequestException ex) { 
                    return Results.BadRequest(ex.Message);
                }
            })
                .RequireRateLimiting("searchPolicy")
                .RequireAuthorization("AdminOnly");
            return group;
        }
    }
}