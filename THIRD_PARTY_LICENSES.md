# Dépendances tierces

Versions directes :

| Composant | Version | Licence déclarée / source |
|---|---|---|
| .NET SDK local | 10.0.404 | MIT et notices Microsoft, https://github.com/dotnet/runtime |
| Microsoft.Data.Sqlite | 10.0.15 | MIT, https://github.com/dotnet/efcore |
| SQLitePCLRaw.bundle_e_sqlite3 | 3.0.5 | Apache-2.0, https://github.com/ericsink/SQLitePCL.raw |
| SQLite natif | transitif | Domaine public SQLite, https://sqlite.org/copyright.html |
| AngleSharp | 1.11.0 | MIT, https://github.com/AngleSharp/AngleSharp |
| CommunityToolkit.Mvvm | 8.4.0 | MIT, https://github.com/CommunityToolkit/dotnet |
| xUnit | 2.9.3 | Apache-2.0, développement uniquement |
| xunit.runner.visualstudio | 3.1.4 | Apache-2.0, développement uniquement |
| Microsoft.NET.Test.Sdk | 17.14.1 | MIT, développement uniquement |

Windows OCR est une API du système, aucune bibliothèque Tesseract ni modèle OCR externe n'est redistribué. Le runtime Windows autonome comprend des dépendances Microsoft et leurs notices. Les fichiers de licence présents dans les packages utilisés sont regroupés dans la livraison lorsque disponibles ; les métadonnées complètes figurent dans les fichiers NuGet `.nuspec` du cache de développement.

Les données du jeu proviennent exclusivement des pages wiki publiques liées dans DATA_SOURCES.md. Aucune licence générale de redistribution de leurs illustrations n'a été établie : aucune image de poisson issue du wiki ou du client n'est embarquée. Le logo textuel de l'application est distinct d'un statut officiel ; l'application n'est pas un produit officiel FISHAO.

## 01/12/2026 — composant de consultation du marché
Microsoft.Web.WebView2 1.0.4370.26 : composant officiel de navigation Microsoft Edge, licence du package conservée dans la livraison. Le runtime WebView2 est une installation Microsoft distincte ; aucune modification de ses protections. Seule la page publique du marché est lue par l'application.
