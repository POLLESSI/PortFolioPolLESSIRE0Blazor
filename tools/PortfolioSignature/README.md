# Signature des données publiques

Le vérificateur console est indépendant de Blazor. Il ne fait aucun appel réseau. Les huit tableaux lus par le frontend en mode statique sont couverts par une signature. Les réponses API, le serveur, le workflow, le code C#, les autres fichiers du site et la connexion TLS sont hors de son périmètre.

## Protocole v1

- Projet local .NET 10, dépendances NuGet verrouillées. La version 2.7.0 de BouncyCastle.Cryptography signale sa prise en charge post-quantique comme expérimentale. Le projet est un prototype et ne revendique aucune certification.
- PublicData.Project prépare les données en mémoire. Les fins de ligne CRLF deviennent LF. Seules les fiches marquées IsPublic sont exportées. La fiche 1 de Pol Lessire conserve son e-mail, sans téléphone ni site. Les employeurs, écoles et centres de formation peuvent afficher leurs coordonnées. Une cessation d’activité masque les trois liens. Vérifier les coordonnées avant signature. Un lancement local de Blazor sert le fichier source de wwwroot, même si la page masque certains champs. L’outil ne supprime aucune fiche du dépôt ni de son historique.
- Le manifeste UTF-8 sans BOM commence par la ligne de domaine et de version définie dans PublicData.cs. Pour chaque nom fixe, il contient le nom du fichier, un espace, l’empreinte SHA-384 hexadécimale majuscule du contenu public et un LF. Le manifeste ne contient aucun chemin lu depuis une entrée non fiable. ML-DSA-87 pur signe ce manifeste avec un contexte vide. Il ne s’agit pas de HashML-DSA.
- La preuve JSON contient la clé publique brute et la signature en Base64. L’empreinte SHA-384 de confiance est celle des octets de la clé publique brute. Elle est établie séparément par le signataire et configurée dans la variable de dépôt PORTFOLIO_MLDSA_SHA384. Ne jamais apprendre cette empreinte depuis la preuve à vérifier.
- Le workflow prépare seulement les données authentifiées et les contrôle à nouveau avant le transfert vers Pages. Il refuse les fichiers supplémentaires dans le dossier publié et compare les versions gzip et Brotli présentes aux originaux. La preuve est ensuite copiée à la racine du site.
- Le workflow, les outils de vérification et les réglages GitHub doivent rester dignes de confiance. La signature seule ne bloque ni une ancienne version correctement signée ni une personne qui contrôle simultanément le déploiement et l’empreinte. Une altération postérieure au contrôle reste possible. Le navigateur n’effectue aucune vérification automatique.
- Un processus exécuté sous le même compte Windows peut utiliser DPAPI. Ne jamais lancer la signature dans une branche non relue ou sur un poste non fiable. Ne placer aucune clé privée dans wwwroot, Git ou GitHub Actions.

## Utilisation depuis la racine de la nouvelle copie

Sur Windows, lire les sources du projet et le script avant utilisation.

```powershell
& .\tools\Signer-Portfolio.ps1 -Test
& .\tools\Signer-Portfolio.ps1 -Signer
```

La première commande utilise une clé éphémère. La seconde crée ou réutilise la clé Windows et met à jour security/portfolio.mldsa.json. La signer de nouveau après toute modification des fichiers publics. Configurer la variable Actions du dépôt avec les 96 caractères de l’empreinte indiquée par le signataire. Pour contrôler localement la signature avec cette empreinte de confiance, utiliser les commandes suivantes.

```powershell
$empreinte = Read-Host "Empreinte de confiance"
& .\tools\Signer-Portfolio.ps1 -Empreinte $empreinte
```

## Signature détachée facultative d’un binaire

Une fois le projet compilé, les commandes suivantes signent puis vérifient un fichier que tu as sélectionné. Conserver les deux fichiers ensemble. L’outil ajoute le suffixe .mldsa.json et refuse d’écraser une preuve existante. Il signe le contenu du fichier via un manifeste de domaine distinct. Le chemin du binaire ne fait pas partie de cette preuve. Cette fonction ne remplace ni Authenticode, ni la signature Git, ni le contrôle des fichiers JSON.

```powershell
$fichier = Read-Host "Chemin complet du binaire à signer"
dotnet run --project tools/PortfolioSignature -c Release --no-build -- sign-file "$fichier"
$env:PORTFOLIO_MLDSA_SHA384 = Read-Host "Empreinte de confiance du signataire"
dotnet run --project tools/PortfolioSignature -c Release --no-build -- verify-file "$fichier"
```

## Rotation

La clé privée est stockée sous %LOCALAPPDATA%\PolLessire\Portfolio\mldsa87-v1.dpapi avec la protection CurrentUser. Perdre l’accès au profil peut rendre la clé inutilisable. Pour changer de clé, conserver une sauvegarde protégée de l’ancienne preuve et de son empreinte, préparer la nouvelle clé sur un profil de confiance et déplacer l’ancienne preuve hors du dépôt avant de signer. Actualiser la variable via le compte administrateur et vérifier la PR avant de fusionner. En cas de compromission, suspendre toute publication jusqu’à la fin de la rotation.

## Références

- https://csrc.nist.gov/pubs/fips/204/final
- https://www.nuget.org/packages/BouncyCastle.Cryptography/2.7.0
- https://learn.microsoft.com/dotnet/standard/security/cross-platform-cryptography
- https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-variables
