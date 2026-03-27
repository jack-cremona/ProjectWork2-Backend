# 🖥️ ProjectWork2 — Backend

> Progetto sviluppato dal **Gruppo 2** nell'ambito del Project Work 2.
> Backend RESTful sviluppato in **C#** con **ASP.NET Core**.

---

## 📋 Indice

- [Descrizione](#-descrizione)
- [Tecnologie utilizzate](#-Tecnologie-utilizzate)
- [Struttura del progetto](#-struttura-del-progetto)
- [Prerequisiti](#-prerequisiti)
- [Installazione e configurazione](#-installazione-e-configurazione)
- [Avvio del progetto](#-avvio-del-progetto)
- [Endpoint API](#-endpoint-api)
- [Variabili d'ambiente](#-variabili-dambiente)
- [Licenza](#-licenza)

---

## 📖 Descrizione

Questo repository contiene il **backend** del Project Work 2, realizzato dal Gruppo 2.
Il progetto espone una **REST API** sviluppata con ASP.NET Core, progettata per gestire la logica applicativa e l'accesso ai dati del sistema.

> ⚠️ **Nota:** Per il corretto funzionamento dell'applicazione completa, assicurarsi di avviare anche il progetto **frontend** (se presente in una repo separata) e configurare correttamente la stringa di connessione al database.

---

## 🛠️ Tecnologie utilizzate

| Tecnologia | Versione |
|---|---|
| **Linguaggio** | C# |
| **Framework** | ASP.NET Core |
| **IDE consigliato** | Visual Studio 2022 |
| **Formato soluzione** | `.slnx` (Visual Studio nuovo formato) |
| **Licenza** | MIT |

> Le dipendenze NuGet specifiche sono definite nel file `PW2-Gruppo2/PW2-Gruppo2.csproj`.

---

## 📁 Struttura del progetto

```
ProjectWork2-Backend/
├── PW2-Gruppo2/                # Progetto principale ASP.NET Core
│   ├── Controllers/            # Controller delle API REST
│   ├── Models/                 # Modelli / Entità
│   ├── Data/                   # Context Entity Framework / accesso dati
│   ├── Services/               # Logica di business
│   ├── appsettings.json        # Configurazione dell'applicazione
│   ├── appsettings.Development.json
│   └── Program.cs              # Entry point dell'applicazione
├── PW2-Gruppo2.slnx            # File soluzione Visual Studio
├── .gitignore
├── .gitattributes
├── LICENSE.txt
└── README.md
```

---

## ✅ Prerequisiti

Prima di avviare il progetto, assicurati di avere installato:

- [.NET SDK](https://dotnet.microsoft.com/download) (versione 8.0 o superiore)
- [Visual Studio 2022](https://visualstudio.microsoft.com/it/) (con workload **ASP.NET e sviluppo Web**)
- Un database compatibile (SQL Server / SQLite / PostgreSQL — vedi `appsettings.json`)
- [Git](https://git-scm.com/)

---

## ⚙️ Installazione e configurazione

### 1. Clona il repository

```bash
git clone https://github.com/jack-cremona/ProjectWork2-Backend.git
cd ProjectWork2-Backend
```

### 2. Configura la stringa di connessione

Apri il file `PW2-Gruppo2/appsettings.json` e modifica la stringa di connessione con i tuoi dati:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PW2Database;Trusted_Connection=True;"
  }
}
```

### 3. Ripristina le dipendenze NuGet

```bash
cd PW2-Gruppo2
dotnet restore
```

### 4. Applica le migrazioni (se si usa Entity Framework Core)

```bash
dotnet ef database update
```

> Se `dotnet-ef` non è installato:
> ```bash
> dotnet tool install --global dotnet-ef
> ```

---

## 🚀 Avvio del progetto

### Tramite CLI

```bash
cd PW2-Gruppo2
dotnet run
```

L'applicazione sarà disponibile di default su:
- `https://localhost:7XXX` (HTTPS)
- `http://localhost:5XXX` (HTTP)

### Tramite Visual Studio 2022

1. Apri `PW2-Gruppo2.slnx` con Visual Studio 2022
2. Seleziona `PW2-Gruppo2` come progetto di avvio
3. Premi **F5** (Debug) oppure **Ctrl+F5** (senza debug)

### Interfaccia Swagger (sviluppo)

In modalità Development, Swagger UI è accessibile all'indirizzo:

```
https://localhost:{PORT}/swagger
```

---

## 📡 Endpoint API

> Di seguito una panoramica generica degli endpoint. Aggiorna questa sezione con gli endpoint reali del progetto.

| Metodo | Endpoint | Descrizione | Auth richiesta |
|--------|----------|-------------|:--------------:|
| `GET` | `/api/[risorsa]` | Restituisce l'elenco delle risorse | ❌ |
| `GET` | `/api/[risorsa]/{id}` | Restituisce una risorsa per ID | ❌ |
| `POST` | `/api/[risorsa]` | Crea una nuova risorsa | ✅ |
| `PUT` | `/api/[risorsa]/{id}` | Aggiorna una risorsa esistente | ✅ |
| `DELETE` | `/api/[risorsa]/{id}` | Elimina una risorsa | ✅ |

> 📌 Consulta la documentazione Swagger per la lista completa e aggiornata degli endpoint.

---

## 🔐 Variabili d'ambiente

Per ambienti di produzione, si consiglia di definire le variabili sensibili come variabili d'ambiente o tramite **User Secrets** (in sviluppo):

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "la_tua_stringa_di_connessione"
```

---

## 📄 Licenza

Questo progetto è distribuito sotto licenza **MIT**.
Consulta il file [LICENSE.txt](./LICENSE.txt) per i dettagli.

---
