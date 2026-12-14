# CargoHubAPI

## Installatie

### JWT-configuratie instellen

Iedere ontwikkelaar moet eenmalig de lokale JWT-configuratie instellen voordat de API gestart kan worden.

1. Clone de repository.
2. Open PowerShell in de hoofdmap van het project.
3. Voer het volgende commando uit:

```powershell
.\setup.ps1
```

Het script controleert automatisch of de volgende JWT-instellingen bestaan:

- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:Secret`

Ontbrekende instellingen worden automatisch aangemaakt. Als er nog geen JWT-secret bestaat, genereert het script een nieuwe, cryptografisch veilige sleutel.

De instellingen worden opgeslagen met .NET User Secrets. Deze gegevens blijven lokaal op de computer van de ontwikkelaar en worden niet opgenomen in Git.

**Let op:** iedere ontwikkelaar krijgt een eigen JWT-secret. Voer het script niet uit in een productieomgeving.