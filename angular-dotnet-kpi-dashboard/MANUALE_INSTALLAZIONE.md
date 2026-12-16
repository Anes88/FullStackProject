# Manuale di installazione — Angular + .NET KPI Dashboard

Guida gratuita per **Windows** e **Mac**: installi Visual Studio Code, .NET 8 SDK e Node.js, poi avvii backend e frontend del progetto e verifichi che tutto funzioni.

Tempi indicativi: 15–30 minuti, download esclusi.

## 1. Cosa installare

| Strumento | A cosa serve | Link ufficiale |
|---|---|---|
| Visual Studio Code | Editor gratuito per backend e frontend | https://code.visualstudio.com/download |
| .NET 8 SDK | Compila ed esegue l'API ASP.NET Core | https://dotnet.microsoft.com/download/dotnet/8.0 |
| Node.js LTS (18 o superiore) | Esegue Angular e npm | https://nodejs.org |
| Git (consigliato) | Versionamento del codice | https://git-scm.com/downloads |

> Attenzione: serve l'**.NET 8 SDK**, non solo il Runtime. Senza SDK il comando `dotnet run` non compila il progetto.

## 2. Installazione su Windows

1. **Visual Studio Code**: scarica l'installer Windows dal link sopra, eseguilo e lascia attive le opzioni proposte (in particolare "Aggiungi a PATH" se presente).
2. **.NET 8 SDK**: nella pagina .NET scegli **SDK 8.0.x → Windows → x64** (x86 solo su PC molto vecchi, Arm64 solo su PC ARM), scarica ed esegui l'installer.
3. **Node.js**: scarica la versione **LTS** per Windows (.msi), eseguila con le opzioni predefinite; npm è incluso.
4. **Git** (opzionale): installer dal link sopra, opzioni predefinite.
5. **Chiudi e riapri** terminale/VS Code: i nuovi comandi vengono riconosciuti solo nelle finestre aperte dopo l'installazione.

## 3. Installazione su Mac

1. **Visual Studio Code**: scarica la versione per il tuo Mac (**Apple Silicon** per M1/M2/M3/M4, **Intel** per i Mac più vecchi), apri il file scaricato e trascina Visual Studio Code in **Applicazioni**.
2. **.NET 8 SDK**: nella pagina .NET scegli **SDK 8.0.x → macOS → Arm64** (Apple Silicon) oppure **x64** (Intel), scarica il file `.pkg` ed eseguilo.
3. **Node.js**: scarica la versione **LTS** per macOS (.pkg, Apple Silicon o Intel come sopra) ed eseguila; npm è incluso.
4. **Git** (opzionale): su Mac è spesso già presente; in caso contrario installer dal link sopra.
5. **Chiudi e riapri** Terminale/VS Code dopo le installazioni.

## 4. Estensioni VS Code consigliate

Apri VS Code → icona **Estensioni** (quadrati, barra sinistra) e installa:

- **C# Dev Kit** (Microsoft) — supporto C#/.NET, debug incluso.
- **Angular Language Service** (Angular) — completamento e controllo dei template Angular.

Sono gratuite. Al primo avvio C# Dev Kit può chiedere qualche minuto per preparare il progetto.

## 5. Verifica delle installazioni

Apri un terminale (su Windows: PowerShell; su Mac: Terminale; oppure terminale integrato di VS Code con menu **Terminale → Nuovo terminale**) ed esegui:

```bash
dotnet --version
node --version
npm --version
git --version
```

Risultato atteso (numeri di versione simili, non identici):

```text
8.0.xxx
v20.x.x   (o v18/v22: va bene da 18 in su)
10.x.x
git version 2.x.x
```

Se un comando risponde "non riconosciuto" / "command not found", vedi la sezione **Problemi frequenti**.

Angular CLI non è obbligatoria per questo progetto (si avvia con `npm start`). Se vuoi usarla comunque:

```bash
npm install -g @angular/cli
ng version
```

## 6. Apri il progetto

1. Apri VS Code → **File → Apri cartella…** e seleziona la cartella `angular-dotnet-kpi-dashboard`.
2. Apri due terminali integrati (**Terminale → Nuovo terminale**, poi icona **+** per il secondo): uno per il backend, uno per il frontend. Entrambi devono restare aperti mentre usi l'app.

## 7. Avvio backend (.NET)

Nel primo terminale:

```bash
cd backend/KpiDashboard.Api
dotnet restore
dotnet run
```

- `dotnet restore` scarica i pacchetti NuGet (solo la prima volta ci mette un po').
- `dotnet run` compila e avvia l'API. Al primo avvio crea il database SQLite locale `kpi.db` con i dati di esempio: nessuna configurazione richiesta.
- Quando leggi nel terminale che l'app è in ascolto su `http://localhost:5000`, il backend è attivo. **Lascia il terminale aperto.**

Verifica backend: apri nel browser http://localhost:5000/swagger — deve comparire la pagina Swagger con gli endpoint `/api/kpi/...` e `/api/sales`. Puoi anche aprire direttamente http://localhost:5000/api/kpi/summary e vedere i dati JSON.

Per fermare il backend: torna nel suo terminale e premi **Ctrl+C**.

## 8. Avvio frontend (Angular)

Nel secondo terminale, dalla cartella principale del progetto:

```bash
cd frontend
npm install
npm start
```

- `npm install` scarica le dipendenze (solo la prima volta; può richiedere qualche minuto).
- `npm start` compila e avvia Angular. Quando leggi `Local: http://localhost:4200/`, apri quell'indirizzo nel browser.
- **Lascia il terminale aperto.** Per fermare: **Ctrl+C**.

Verifica frontend: su http://localhost:4200 deve comparire la dashboard con le card KPI (vendite, ordini, ticket medio) e le tabelle per regione/mese. Se vedi un messaggio "API non raggiungibile", il backend non è avviato: ripeti il passo 7.

## 9. Checklist finale

- [ ] `dotnet --version` mostra 8.0.x
- [ ] `node --version` mostra v18 o superiore
- [ ] http://localhost:5000/swagger si apre
- [ ] http://localhost:4200 mostra la dashboard con i dati KPI

Se tutte le caselle sono spuntate, l'installazione è completa. 🎉

## 10. Problemi frequenti

**"dotnet non è riconosciuto" / "command not found: dotnet"**
Hai installato solo il Runtime, oppure il terminale era già aperto prima dell'installazione. Installa l'**.NET 8 SDK** dal link in alto, poi chiudi e riapri terminale e VS Code.

**"node / npm non riconosciuto"**
Chiudi e riapri terminale/VS Code. Se persiste, reinstalla Node.js LTS lasciando le opzioni predefinite.

**Windows PowerShell: "l'esecuzione di script è disabilitata" usando npm**
Usa `npm.cmd` al posto di `npm` (es. `npm.cmd install`), oppure avvia i comandi dal terminale integrato di VS Code impostato su Command Prompt.

**Porta 5000 o 4200 già in uso**
Un'altra copia dell'app è già avviata, oppure un altro programma usa quella porta. Chiudi i terminali precedenti con Ctrl+C e riprova. Per Angular puoi usare un'altra porta: `npm start -- --port 4201`.

**`dotnet run` segnala errori di compilazione la prima volta**
Esegui di nuovo `dotnet restore` nella cartella `backend/KpiDashboard.Api` (serve connessione internet per scaricare i pacchetti) e ripeti `dotnet run`.

**La dashboard si apre ma senza dati**
Backend fermo o avviato dopo il frontend. Avvia prima il backend (passo 7), verifica Swagger, poi ricarica la pagina http://localhost:4200.

**Mac: "Visual Studio Code non può essere aperto perché lo sviluppatore non può essere verificato"**
Scarica VS Code solo dal link ufficiale in alto; se il messaggio persiste, apri **Impostazioni di sistema → Privacy e sicurezza** e premi **Apri comunque**.

## 11. Passo successivo (opzionale): database online gratuito

Il progetto funziona già con SQLite locale. Per usare PostgreSQL gratuito su Neon o Supabase, segui la sezione "Usare un database online gratuito" nel `README.md` del progetto: la connection string va salvata con `dotnet user-secrets`, mai scritta nel codice.
