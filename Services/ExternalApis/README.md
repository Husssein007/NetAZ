# 🔌 Services d'APIs Externes

Ce dossier contient les services pour intégrer les APIs externes (NBA, Football, News).

## Services Disponibles

### 1. NbaApiService.cs

**API** : balldontlie.io  
**URL** : `https://api.balldontlie.io/v1`  
**Gratuit** : Oui (pas de clé requise)

#### Endpoints Utilisés

```csharp
GET /teams              // 30 équipes NBA
GET /players            // Joueurs NBA (paginé)
GET /games              // Matchs NBA (par date)
```

#### Méthodes

```csharp
Task<List<NbaTeamDto>> GetTeamsAsync()
Task<List<NbaPlayerDto>> GetPlayersAsync(int page, int perPage)
Task<List<NbaGameDto>> GetGamesAsync(DateTime? startDate, DateTime? endDate)
```

#### Fallback

- **30 équipes NBA** complètes (Hawks, Celtics, Lakers, etc.)
- **10 joueurs stars** (LeBron, Curry, Durant, etc.)
- Activé automatiquement si l'API retourne une erreur

#### Configuration

```csharp
// Dans Program.cs
builder.Services.AddHttpClient<NbaApiService>();
```

---

### 2. ScoreBatService.cs

**API** : ScoreBat  
**URL** : `https://www.scorebat.com/video-api/v3/feed/`  
**Gratuit** : Oui (pas de clé requise)

#### Endpoints Utilisés

```csharp
GET /feed/              // Highlights vidéo football
```

#### Méthodes

```csharp
Task<List<ScoreBatHighlight>> GetHighlightsAsync()
```

#### Fallback

- **5 highlights** de matchs populaires
- Thumbnails placeholder
- Activé automatiquement si l'API retourne 403

#### Headers Requis

```csharp
User-Agent: Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36
Accept: application/json
Referer: https://www.scorebat.com/
```

#### Configuration

```csharp
// Dans Program.cs
builder.Services.AddHttpClient<ScoreBatService>();
```

---

### 3. RssNewsService.cs

**API** : Flux RSS multiples  
**Gratuit** : Oui (flux publics)

#### Flux Utilisés

```csharp
ESPN_NBA      → https://www.espn.com/espn/rss/nba/news
NBA           → https://www.nba.com/news/rss.xml
BBC_Football  → https://feeds.bbci.co.uk/sport/football/rss.xml
```

#### Méthodes

```csharp
Task<List<RssNewsItem>> GetNewsAsync(string? feedKey = null)
```

#### Fallback

- **5 actualités** sportives génériques
- NBA et Football
- Activé automatiquement si tous les flux échouent

#### Gestion des Erreurs

- **DTD ignorés** (DtdProcessing.Ignore)
- **Parsing item par item** (une erreur ne bloque pas tout)
- **Dates robustes** (fallback si format invalide)
- **HTML nettoyé** (descriptions sans balises)

#### Configuration

```csharp
// Dans Program.cs
builder.Services.AddHttpClient<RssNewsService>();
```

---

## Architecture de Fallback

```
┌─────────────────────────────────────────┐
│         Appel API Externe                │
└────────────────┬────────────────────────┘
                 │
     ┌───────────┴───────────┐
     │                       │
  Succès                  Échec
     │                       │
     ▼                       ▼
Données API          Données Statiques
     │                       │
     └───────────┬───────────┘
                 │
                 ▼
         Retour au Service
```

### Avantages

1. **Résilience** : Application fonctionne toujours
2. **Développement** : Pas besoin d'APIs fonctionnelles
3. **Production** : Pas de crash si API down
4. **UX** : Toujours du contenu affiché

---

## Utilisation dans DataSyncService

```csharp
public class DataSyncService
{
    private readonly NbaApiService _nbaService;
    private readonly ScoreBatService _scoreBatService;
    private readonly RssNewsService _newsService;

    public async Task SyncNbaTeamsAsync()
    {
        var teams = await _nbaService.GetTeamsAsync();
        // teams contient soit les données API, soit le fallback

        foreach (var team in teams)
        {
            // Sauvegarder en DB
        }
    }
}
```

---

## Logging

Tous les services loggent leurs actions :

```csharp
[INFO] Fetching NBA teams from https://api.balldontlie.io/v1/teams
[WARN] NBA API returned 404. Using fallback static data.
[INFO] Successfully fetched 30 NBA teams
```

### Niveaux de Log

- **Information** : Opérations normales
- **Warning** : Fallback utilisé
- **Error** : Erreur inattendue

---

## Tests

### Via Swagger

1. Lancer l'API : `dotnet run`
2. Ouvrir : `http://localhost:5000/swagger`
3. Tester les endpoints qui utilisent ces services

### Via Logs

```bash
tail -f logs/arenazone-*.txt
```

Vous verrez les appels aux APIs externes et les fallbacks.

---

## Troubleshooting

### Problème : Toujours des données fallback

**Causes possibles** :

1. APIs externes down
2. Connexion internet coupée
3. Firewall bloquant les requêtes
4. Rate limiting des APIs

**Solution** :

- Vérifier les logs pour voir l'erreur exacte
- Tester les URLs manuellement dans un navigateur
- Attendre quelques minutes et réessayer

### Problème : Erreurs de parsing RSS

**Causes possibles** :

1. Format RSS invalide
2. DTD non supporté
3. Dates dans un format non standard

**Solution** :

- Les erreurs sont gérées automatiquement
- Les items problématiques sont ignorés
- Le fallback est utilisé si nécessaire

---

## Alternatives

Si les APIs actuelles restent instables, considérer :

### NBA

- **NBA Official API** (nécessite clé)
- **SportsData.io** (nécessite clé)
- **RapidAPI Sports** (nécessite clé)

### Football

- **Football-Data.org** (gratuit avec clé)
- **API-Football** (nécessite clé)

### News

- **NewsAPI** (gratuit avec clé)
- **Scraping** (plus complexe)

---

## Maintenance

### Vérifier les APIs

Tester régulièrement les URLs :

```bash
curl https://api.balldontlie.io/v1/teams
curl https://www.scorebat.com/video-api/v3/feed/
curl https://www.espn.com/espn/rss/nba/news
```

### Mettre à Jour les Fallbacks

Si de nouvelles équipes/joueurs sont ajoutés, mettre à jour les données statiques dans les méthodes `GetStatic*()`.

---

## Documentation Externe

- [balldontlie.io Docs](https://www.balldontlie.io/home.html#introduction)
- [ScoreBat API](https://www.scorebat.com/video-api/)
- [RSS 2.0 Spec](https://www.rssboard.org/rss-specification)

---

**Dernière mise à jour** : 9 Décembre 2024  
**Version** : 1.1.0
