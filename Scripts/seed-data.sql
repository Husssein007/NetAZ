-- Script pour ajouter des données de base si la sync automatique échoue

-- Leagues
IF NOT EXISTS (SELECT 1 FROM Leagues WHERE Name = 'NBA')
BEGIN
    INSERT INTO Leagues (Name, Sport, ExternalId, LogoUrl)
    VALUES ('NBA', 'NBA', 'nba', 'https://cdn.nba.com/logos/leagues/logo-nba.svg');
END

IF NOT EXISTS (SELECT 1 FROM Leagues WHERE Name = 'Premier League')
BEGIN
    INSERT INTO Leagues (Name, Sport, ExternalId, LogoUrl)
    VALUES ('Premier League', 'Football', 'premier-league', '');
END

-- Note: Les équipes, joueurs, matchs, highlights et news seront automatiquement
-- synchronisés par le DataSyncHostedService au démarrage de l'API.

-- Pour forcer une synchronisation manuelle, redémarrez l'API.
