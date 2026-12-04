using GestioneOrdini.Models.Dto.Auth;
using GestioneOrdini.Models.Enums;
using System.Threading.Tasks;

namespace GestioneOrdini.BL.Interfaces
{
    /// <summary>
    /// Interfaccia per il servizio di autenticazione e gestione token JWT.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Effettua il login con username e password statici e ritorna un token JWT.
        /// </summary>
        /// <param name="username">Username dell'utente.</param>
        /// <param name="password">Password dell'utente.</param>
        /// <returns>Token JWT come stringa.</returns>
        /// <exception cref="UnauthorizedAccessException">Se credenziali non valide.</exception>
        string Login(string username, string password);

        /// <summary>
        /// Registra un nuovo utente con ruolo specificato e ritorna il token JWT.
        /// </summary>
        /// <param name="dto">Dati di registrazione (username, password).</param>
        /// <param name="role">Ruolo dell'utente da assegnare.</param>
        /// <returns>Token JWT come stringa.</returns>
        /// <exception cref="ArgumentException">Se dati non validi o username già esistente.</exception>
        Task<string> Register(RegisterDto dto, RoleEnum role);
    }
}
