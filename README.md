# GestioneOrdini — ASP.NET Core Web API

API REST sviluppata in **C# / .NET 8** per la gestione di clienti, ordini e autenticazione tramite token **JWT**, realizzata come progetto d'esame da Manuel Magini.

## Architettura della soluzione

La solution [`GestioneOrdini/GestioneOrdini.sln`](GestioneOrdini/GestioneOrdini.sln) è organizzata secondo una struttura a livelli:

- **`GestioneOrdini`** — Web API ASP.NET Core (Controller REST, configurazione Swagger, autenticazione JWT, Dependency Injection e file JSON in `Data/`).
- **`GestioneOrdini.BL`** — Business Logic (`AuthService`, `CustomerService`, `OrderService`, interfacce e profilo `AutoMapper`).
- **`GestioneOrdini.DL`** — Data Layer con repository generico `JsonRepository<TEntity, TReadDto, TCreateUpdateDto>` per la persistenza su file JSON.
- **`GestioneOrdini.Models`** — Entità (`Customer`, `Order`, `User`), DTO (`Auth`, `Customer`, `Order`), enum (`RoleEnum`) e classe di configurazione `JwtConfiguration`.

## Tecnologie utilizzate

- **.NET 8** (`net8.0`) / **ASP.NET Core Web API**
- **Swagger / Swashbuckle** per la documentazione interattiva delle API
- **JWT Bearer Authentication** (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- **AutoMapper** per la mappatura tra entità e DTO
- **Newtonsoft.Json** per la persistenza locale su file JSON

## Endpoint principali

### Autenticazione (`/api/auth`)
| Metodo | Endpoint | Descrizione |
| --- | --- | --- |
| `POST` | `/api/auth/register` | Registra un nuovo utente (`RegisterDto`) e restituisce un token JWT |
| `POST` | `/api/auth/login` | Effettua il login (`LoginDto`) e restituisce un token JWT |

### Clienti (`/api/Customer`)
| Metodo | Endpoint | Descrizione |
| --- | --- | --- |
| `GET` | `/api/Customer` | Restituisce tutti i clienti |
| `GET` | `/api/Customer/{id}` | Restituisce un cliente tramite ID |
| `POST` | `/api/Customer` | Crea un nuovo cliente |
| `PUT` | `/api/Customer/{id}` | Aggiorna un cliente esistente |
| `DELETE` | `/api/Customer/{id}` | Elimina un cliente |

### Ordini (`/api/Order`)
| Metodo | Endpoint | Descrizione |
| --- | --- | --- |
| `GET` | `/api/Order` | Restituisce tutti gli ordini |
| `GET` | `/api/Order/{id}` | Restituisce un ordine tramite ID |
| `POST` | `/api/Order` | Crea un nuovo ordine |
| `PUT` | `/api/Order/{id}` | Aggiorna un ordine esistente |
| `DELETE` | `/api/Order/{id}` | Elimina un ordine |

## Requisiti e avvio in locale

### Prerequisiti
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (v17+) oppure CLI `dotnet`

### Avvio da terminale
Eseguire il progetto dalla cartella `GestioneOrdini/GestioneOrdini` (in modo che i file `appsettings.json` e `Data/*.json` vengano letti dal percorso corretto):

```bash
cd GestioneOrdini/GestioneOrdini
dotnet restore
dotnet run
```

In alternativa, aprire `GestioneOrdini/GestioneOrdini.sln` con Visual Studio e avviare il profilo `https` o `http`.

### Swagger UI
In ambiente `Development`, l'interfaccia Swagger è disponibile su:
- `https://localhost:7147/swagger` (profilo `https`)
- `http://localhost:5028/swagger` (profilo `http`)

## Note sul progetto

- I dati vengono salvati localmente in formato JSON nella cartella `GestioneOrdini/GestioneOrdini/Data/` (`Customer.json`, `Order.json`, `User.json`).
- Il progetto ha finalità didattiche/d'esame: le impostazioni JWT presenti in `appsettings.json` e le credenziali statiche di test (`admin` / `123` in `AuthService.Login`) sono pensate esclusivamente per test locali.
