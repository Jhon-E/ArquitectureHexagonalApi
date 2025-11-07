using arquitecturaHexagonalAPI.aplicacion.ApiHandlers;
using arquitecturaHexagonalAPI.dominio.Ports.JsonPlaceholderPorts;
using arquitecturaHexagonalAPI.dominio.Ports.SearcherPorts;
using arquitecturaHexagonalAPI.infraestructura.Adapters.JsonPlaceholderAdapter;
using arquitecturaHexagonalAPI.infraestructura.Adapters.SearcherAdapter;
using arquitecturaHexagonalAPI.infraestructura.Clients;
using arquitecturaHexagonalAPI.infraestructura.Interfaces;
using arquitecturaHexagonalAPI.infraestructura.Services;
using ArquitecturaHexagonalAPI.Api.ApiHandlers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var key = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key no configurada");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };
});

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IUserPort, UserPortAdapter>();
builder.Services.AddScoped<IUserSearcherPort, SearcherAdapter>();

builder.Services.AddHttpClient<JsonPlaceholderClient>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("searchPolicy", opt =>
    {
        opt.Window = TimeSpan.FromSeconds(10);
        opt.PermitLimit = 5;
        opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 2;
    });
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRateLimiter();


//LOGGER SENCILLO PARA EJEMPLO PRACTICO PARA UNA CLASE DE LA U
app.Use(async (context, next) =>
{
    var sw = Stopwatch.StartNew();
    await next();
    sw.Stop();

    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    var path = context.Request.Path;
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {ip} {path} -> {context.Response.StatusCode} in {sw.ElapsedMilliseconds}ms");
});

app.UseAuthentication();
app.UseAuthorization();

app.MapGroup("/api/users").MapUsersApiEndpoints();
app.MapGroup("/api/login").MapAuthApi();

try { app.Run(); }
catch (Exception ex) { Console.WriteLine(ex); throw; }
