Media Ratings Platform (MRP)

Projektbeschreibung:
Die Media Ratings Platform (MRP) ist ein REST-basierter HTTP-Server, der es Benutzern ermöglicht, Medieninhalte zu verwalten und zu bewerten.

Die Anwendung wurde ohne ASP.NET umgesetzt und verwendet einen eigenen HTTP-Server auf Basis von HttpListener, um die Funktionsweise von REST, Routing und Authentifizierung darzustellen.


Features:
Benutzerregistrierung und Login
Token-basierte Authentifizierung
Medien erstellen, bearbeiten und löschen (CRUD)
Medien bewerten (1–5 Sterne) und kommentieren
Bewertungen liken
Medien als Favoriten markieren
Suche, Filterung und Sortierung von Medien
Empfehlungen (Genre- und Content-basiert)
Leaderboard


Technologien
Programmiersprache: C#
HTTP-Server: HttpListener
Datenbank: PostgreSQL
Datenbankzugriff: Npgsql
Tests: Unit-Tests mit .NET Testframework
API-Tests: Postman


Projekt starten

Voraussetzungen:
.NET SDK installiert
PostgreSQL (lokal oder über Docker)
Optional: Docker Desktop
Postman (für API-Tests)

Starten des Servers
In das Projektverzeichnis wechseln
Server starten: dotnet run

Der Server läuft standardmäßig unter:http://localhost:8080


Datenbank

Die Anwendung verwendet eine PostgreSQL-Datenbank zur Speicherung aller Daten (User, Media, Ratings, Favorites).

Die Verbindung wird über Npgsql hergestellt.
Die notwendigen Verbindungsparameter sind im Code konfiguriert.


Authentifizierung

Die API verwendet eine token-basierte Authentifizierung.

Registrieren:	POST /api/users/register
Login: 		POST /api/users/Login  ->liefert einen Token
Authentifizierte Requests:
Das Token muss bei allen geschützten Endpoints im Header mitgeschickt werden:Authentication: Bearer <TOKEN>
Alle Endpoints außer Login und Registrierung sind geschützt.


Tests
Zur Qualitätssicherung werden 20 Unit Tests implementiert.

Getestet werden insbesondere:
Authentifizierungs- und Token-Logik
Zentrale Repository-Funktionen
Hilfsfunktionen der Business-Logik

GitHub:	https://github.com/Hrxit/Media-Ratings-Platform-.git










