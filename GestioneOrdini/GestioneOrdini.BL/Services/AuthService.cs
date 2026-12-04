using GestioneOrdini.BL.Interfaces;
using GestioneOrdini.DL.Interfaces;
using GestioneOrdini.Models.Dto.Auth;
using GestioneOrdini.Models.Entities;
using GestioneOrdini.Models.Enums;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ProgettoAPI.Models.Configurations;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace GestioneOrdini.BL.Services
{
    public class AuthService : IAuthService
    {

        private readonly JwtConfiguration _jwtConfig;
        // AuthService.cs - iniezione con tipo corretto per creazione
        private readonly IGenericJsonRepository<User, UserReadDto, UserCreateDto> _repository;

        public AuthService(
            IGenericJsonRepository<User, UserReadDto, UserCreateDto> repository,
            IOptions<JwtConfiguration> jwtConfig)
        {
            _repository = repository;
            _jwtConfig = jwtConfig.Value;
        }

        public async Task<string> Register(RegisterDto dto, RoleEnum role)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("Username e Password sono obbligatori.");

            var existingUsers = await _repository.GetAllAsync();
            if (existingUsers.Any(u => u.Username.Equals(dto.Username, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Username già esistente.");

            // Creo il DTO di creazione (UserCreateDto)
            var userToCreate = new UserCreateDto
            {
                Username = dto.Username,
                PasswordHash = HashPassword(dto.Password),
                Role = role
            };

            // Salvo usando AddAsync con UserCreateDto
            var createdUser = await _repository.AddAsync(userToCreate);

            // Genero token JWT
            return GenerateJwtToken(createdUser.Username, createdUser.Role.ToString());
        }



        public string Login(string username, string password)
        {
            // Controllo input base e credenziali fisse (solo per test)
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) ||
                username != "admin" || password != "123")
            {
                throw new UnauthorizedAccessException("Credenziali errate");
            }

            // Login statico: assegna ruoli fissi
            return GenerateJwtToken(username, "Admin", "User");
        }





        private string GenerateJwtToken(string username, params string[] roles)
        {
            var keyBytes = Convert.FromBase64String(_jwtConfig.Key);
            var securityKey = new SymmetricSecurityKey(keyBytes);

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var now = DateTime.UtcNow;
            var expires = now.AddDays(_jwtConfig.ExpireDays);

            // Preparo claims nome e ruoli
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username)
            }
            .Concat(roles.Select(role => new Claim(ClaimTypes.Role, role)))
            .ToArray();

            var tokenDescriptor = new JwtSecurityToken(
                issuer: _jwtConfig.Issuer,
                audience: _jwtConfig.Audience,
                claims: claims,
                notBefore: now,
                expires: expires,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }


        private string HashPassword(string password)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
