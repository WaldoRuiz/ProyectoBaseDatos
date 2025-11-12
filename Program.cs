using AutoMapper;
using BibliotecaEscolar.Mapper.RoleMapper;
using BibliotecaEscolar.Repository.JwtRepository;
using BibliotecaEscolar.Repository.UsuarioRoleRepo;
using BibliotecaEscolar.Repository.UsuarioRoleRepo.UsuarioRoleIRepo;
using BibliotecaEscolarB.Dtos;
using BibliotecaEscolarB.Mapper;
using BibliotecaEscolarB.Model;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

//var origenesPermitidos = builder.Configuration
//    .GetSection("origenesPermitidos")
//    .Get<string[]>()!;
//builder.Services.AddCors(options =>
//{
//    options.AddDefaultPolicy(opcionesCORS =>
//    {
//        opcionesCORS
//        .WithOrigins(origenesPermitidos)
//            .AllowAnyMethod()
//            .AllowAnyHeader();
//    });
//});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});
var cadenaConexion = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ModelContext>(x =>
    x.UseOracle(cadenaConexion)
);

//Repositorios
builder.Services.AddScoped<IUsuarioRepo, UsuarioRepository>();
builder.Services.AddScoped<IJwtRepository,JwtRepository>();

builder.Services.AddControllers();
//Mappers
builder.Services.AddAutoMapper(typeof(UsuarioMapper));
builder.Services.AddAutoMapper(typeof(PersonaMapper));
builder.Services.AddAutoMapper(typeof(SancionMapper));
builder.Services.AddAutoMapper(typeof(LibroMapper));
builder.Services.AddAutoMapper(typeof(PrestamoMapper));
builder.Services.AddAutoMapper(typeof(EventoMapper));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
