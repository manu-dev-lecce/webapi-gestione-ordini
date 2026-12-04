using GestioneOrdini.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GestioneOrdini.Models.Dto.Auth
{
    //Dati in chiaro da registrare
    public class RegisterDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public RoleEnum Role { get; set; } = RoleEnum.User;
    }
}