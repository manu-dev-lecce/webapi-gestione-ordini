using GestioneOrdini.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace GestioneOrdini.Models.Dto.Auth
    {
    //Dati da salvare (password hashata)
    public class UserCreateDto
        {
            public string Username { get; set; } = string.Empty;
            public string PasswordHash { get; set; } = string.Empty;
            public RoleEnum Role { get; set; } = RoleEnum.User;
        }
    }