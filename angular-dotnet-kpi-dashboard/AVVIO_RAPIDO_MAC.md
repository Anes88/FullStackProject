# Avvio rapido su Mac — Angular + .NET KPI Dashboard

Hai già Node.js v26.1.0: non reinstallarlo.

## 1. Apri il progetto
1. Scarica e scompatta lo ZIP.
2. Apri la cartella `angular-dotnet-kpi-dashboard` in Visual Studio Code.
3. VS Code ti proporrà le estensioni consigliate: installale (GitLens per Git, C# Dev Kit, Angular Language Service).

## 2. Verifica .NET
Nel terminale integrato di VS Code:

```bash
dotnet --version
git --version
node --version
```

Se `dotnet` non viene trovato, installa .NET 8 SDK per macOS (Arm64 per M1/M2/M3/M4, x64 per Intel): https://dotnet.microsoft.com/download/dotnet/8.0

## 3. Avvia il backend (terminale 1)
```bash
cd backend/KpiDashboard.Api
dotnet restore
dotnet run
```
Verifica: http://localhost:5000/swagger

## 4. Avvia il frontend (terminale 2)
```bash
cd frontend
npm install
npm start
```
Apri: http://localhost:4200

Se Angular segnala la versione di Node come non supportata, non reinstallare tutto: dimmelo e aggiorniamo il progetto a una versione Angular compatibile con Node 26.
