using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgettoAPI.Models.Configurations
{
    public class JwtConfiguration
    {
        public string Key { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public string Password { get; set; }
        public int ExpireMinutes { get; set; }
        public int TempExpireMinutes { get; set; }
        public int ExpireDays { get; set; }
        public int TempExpireDays { get; set; }
        public int MaxAttempts { get; set; }
        public int TimeToWait { get; set; }
    }
}
