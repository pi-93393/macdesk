# MacDesk

Transforme ton bureau Windows en bureau façon macOS : un **dock translucide** en bas de l'écran et une **barre de menu** en haut avec la musique en cours, l'heure, la date, le Wi-Fi et la batterie.

![MacDesk](https://img.shields.io/badge/platform-Windows%2010%2F11-blue)

## Fonctionnalités

- **Dock** en bas de l'écran, façon macOS :
  - effet **acrylique translucide** (la transparence est réglable dans les préférences) ;
  - **agrandissement des icônes** au survol ;
  - point d'indication des **applications en cours d'exécution** ;
  - clic pour lancer, **clic droit** pour retirer une application du dock ;
  - icônes réelles extraites des exécutables.
- **Barre de menu** en haut de l'écran :
  - menu MacDesk (Réglages, Quitter) ;
  - **widget musique** : titre, artiste, pochette, boutons précédent / play-pause / suivant — fonctionne avec **tout lecteur compatible avec l'API média de Windows** (Spotify, navigateur, etc.) ;
  - **Wi-Fi / réseau** : nom du réseau et état de connexion (clic → ouvre les réglages réseau de Windows) ;
  - **batterie** (pourcentage) ;
  - **horloge et date** localisées (français ou anglais).
- **Barre des tâches Windows masquée** automatiquement (réglable).
- **Réglages** : langue (FR/EN), taille des icônes, opacité du dock, affichage du dock et de la barre de menu, démarrage automatique avec Windows.
- **Icône dans la zone de notification** (près de l'horloge) : double-clic pour ouvrir les réglages, menu pour restaurer la barre des tâches ou quitter proprement.

## Prérequis

- Windows 10 (1809+) ou Windows 11 (Windows 11 recommandé : coins arrondis et acrylique plus jolis)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (pour compiler) — le runtime est inclus dans la compilation en fichier unique

## Compiler

```bash
dotnet build MacDesk.sln -c Release
```

L'exécutable se trouve dans `src/MacDesk/bin/Release/net8.0-windows10.0.19041.0/MacDesk.exe`.

Pour produire un **fichier unique** portable :

```bash
dotnet publish src/MacDesk -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

## Utilisation

1. Lance `MacDesk.exe` : le dock et la barre de menu apparaissent, la barre des tâches Windows se masque automatiquement.
2. Clic droit sur une icône du dock → « Retirer du dock ».
3. Icône **M** près de l'horloge → Réglages, restaurer la barre des tâches, ou quitter.

## Configuration manuelle

Les réglages sont enregistrés dans :

```
%APPDATA%\MacDesk\settings.json
```

Pour épingler des applications, ajoute leurs chemins (ou noms d'exécutables) dans la liste `PinnedApps` :

```json
{
  "PinnedApps": [
    "explorer.exe",
    "msedge.exe",
    "C:\\Program Files\\Mozilla Firefox\\firefox.exe",
    "ms-settings:",
    "spotify.exe"
  ]
}
```

- Chemin complet ou nom d'exécutable : l'icône réelle est extraite automatiquement.
- Valeur contenant `://` ou `ms-settings:` : ouverte comme URI.

## Notes techniques

- La transparence utilise l'API `SetWindowCompositionAttribute` (effet acrylique).
- La barre des tâches est masquée via `SHAppBarMessage` ; elle est **restaurée automatiquement** à la fermeture de MacDesk (ou via l'icône de notification).
- La musique utilise `GlobalSystemMediaTransportControlsSessionManager` (SMTC) : aucun identifiant ni accès réseau, tout reste local.
- Départ automatique : clé `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`.

## Licence

[MIT](LICENSE)
