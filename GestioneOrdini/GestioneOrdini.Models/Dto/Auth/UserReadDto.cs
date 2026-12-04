using GestioneOrdini.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GestioneOrdini.Models.Dto.Auth
{
    public class UserReadDto
    {
        //Dati letti dal repository
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RoleEnum Role { get; set; } = RoleEnum.User;
    }
}
