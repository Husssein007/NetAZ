# ArenaZone Backend API

## Services Externes Intégrés

### NBA API (balldontlie.io)
- **Équipes NBA** : Récupération de toutes les équipes NBA
- **Joueurs NBA** : Liste des joueurs avec leurs stats
- **Matchs NBA** : Scores et calendrier des matchs

### ScoreBat API
- **Highlights Football** : Vidéos des meilleurs moments
- **Scores** : Résultats des matchs de football

### RSS News
- **ESPN NBA** : Actualités NBA
- **NBA.com** : News officielles NBA
- **BBC Sport** : Actualités football

## Endpoints Disponibles

### Auth
- `POST /api/auth/register` - Créer un compte
- `POST /api/auth/login` - Se connecter

### Matchs
- `GET /api/matches/today?sport=NBA` - Matchs du jour
- `GET /api/matches/week?sport=Football` - Matchs de la semaine
- `GET /api/matches/{id}` - Détail d'un match

### Équipes
- `GET /api/teams?sport=NBA` - Liste des équipes
- `GET /api/teams/{id}` - Détail d'une équipe avec joueurs

### Joueurs
- `GET /api/players?teamId=1&search=LeBron` - Liste des joueurs
- `GET /api/players/{id}` - Détail d'un joueur

### Highlights
- `GET /api/highlights?range=week&sport=Football` - Vidéos highlights

### News
- `GET /api/news?q=NBA` - Actualités sportives

### Health
- `GET /api/health` - Status de l'API

## Synchronisation Automatique

Le `DataSyncHostedService` synchronise automatiquement les données toutes les 2 heures :

1. **Équipes NBA** → Stockées en DB
2. **Joueurs NBA** → Stockés en DB
3. **Matchs NBA** → Mis à jour avec scores
4. **Highlights Football** → Stockés en DB
5. **News RSS** → Stockées en DB

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ArenaZoneDb;..."
  },
  "JwtSettings": {
    "Secret": "your-secret-key-min-32-chars",
    "ExpirationMinutes": 60
  }
}
```

## Démarrage

```bash
# Restaurer les packages
dotnet restore

# Créer la base de données
dotnet ef migrations add InitialCreate
dotnet ef database update

# Lancer l'API
dotnet run
```

L'API démarre sur `http://localhost:5000`

La synchronisation initiale des données se lance automatiquement au démarrage.

## Cache & Performance

- Les données sont stockées en DB pour un accès rapide
- Synchronisation toutes les 2h pour des données fraîches
- Pas besoin d'appeler les APIs externes à chaque requête

## Logs

Les logs sont écrits dans :
- Console (développement)
- Fichiers `logs/arenazone-{date}.txt`

Utilisez Serilog pour le monitoring.
