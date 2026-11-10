# The Cursed Commerce — mémoire de projet

Ce fichier résume le contexte et les décisions prises. **À relire en début de session, à mettre à jour à chaque décision.**
Notes de conception brutes de l'auteur : `idees.txt` (notes en vrac, pas un document figé).

## Rôles
- **Claude** : développeur principal. Écrit tout le C# et construit les scènes dans Unity via le serveur MCP « UnityMCP » (paquet `com.coplaydev.unity-mcp`).
- **L'auteur (PilMix)** : seul sur le projet. Pixel art (Aseprite / Krita), tests, validation.
- Être direct : signaler tout problème de gameplay, de technique ou d'ampleur, et proposer mieux.

## Le jeu
- 2D gestion / horreur / survie. On tient une boutique ; clients normaux + entités anormales (zombies, mimics).
  On achète, expertise, négocie, vend. Objectif : tenir **1 mois** sans faillite ni mort.
- Inspirations : Papers, Please ; FNAF ; Papa Louie ; Undertale ; Pokémon.
- **Vue boutique** (dessus 3/4) : porte à droite, file d'attente, 4 îlots d'étagères au centre, comptoir à gauche,
  arrière-boutique fermée en haut à gauche. Le vendeur reste derrière le comptoir. Visée souris, tir au clic gauche.
- **Vue vendeur** (face au client) : mode PARLER (dialogue, négociation, observation du visage : sueur, tics,
  yeux jaunes = mimic) et mode EXAMINER (objet : lampe UV, loupe…).
- **Journée** : 8h→12h boutique, pause 12h→14h (soins, munitions, améliorations d'armes), 14h→20h boutique,
  nuit 20h→8h (stocks, achats, soins).
- **Gestion** : argent (loyer, stock, munitions, amendes), confiance (prix justes ; élevée → jusqu'à +20 % sur le prix),
  réputation (fréquentation ; trop basse = défaite).
- **Tir** : tuer un client normal → confiance/réputation en baisse + amende police. Tuer un zombie → récompense,
  ou déclenchement d'une vague.
- **Sauvegarde** : au début de la dernière journée non terminée. Menu : « Continuer » / « Recommencer ».
- **Fins** : `NO MONEY LEFT`, `YOU DIED` (tué hors vente), `COMMISSION FAILED` (tué à cause d'une mauvaise vente).
- **Objets (13)** : Montre, Radio, Appareil photo, GameBoy, Bague, Miroir, Sac, Boîte à musique, Casque, Piano,
  Clavier, Souris, Ordinateur.

## Moteur et paquets
- Unity **6.2 (6000.2.8f1)**, 2D URP (17.2), **nouvel Input System uniquement** (`activeInputHandler: 1`).
- Pixel Perfect Camera : composant **intégré à URP 2D** (`UnityEngine.Rendering.Universal.PixelPerfectCamera`).
  Ne PAS installer l'ancien paquet `com.unity.2d.pixel-perfect` (réservé au Built-in RP).
- TextMeshPro : intégré à `com.unity.ugui` 2.0 ; ressources essentielles importées dans `Assets/TextMesh Pro/`.
- 2D Aseprite Importer (`com.unity.2d.aseprite`) installé : les `.aseprite` peuvent être importés directement.
- Groupes d'outils MCP utiles à activer en session : `docs` (vérifier les API via `unity_reflect`),
  `scripting_ext` (ScriptableObjects), `testing` (tests).

## Normes techniques
- Résolution de référence **640×360** (16:9), rendu pixel-perfect.
- Personnages (vendeur, clients, zombies, mimics) : **32 px de large × 64 px de haut**.
- Objets : **32×32 px**. Tuiles de la boutique : **16×16 px**.
- Import des sprites : Filter Mode **Point**, Compression **None**, PPU **à confirmer** (voir « Décisions en attente »).
- Code : classes / variables **en anglais**, commentaires **en français**.
- **Tout l'équilibrage est réglable dans l'Inspector** (ScriptableObjects), jamais en dur dans le code.
- Les formes temporaires doivent pouvoir être remplacées facilement par les sprites finaux.

## Workflow Unity / MCP
- Après création ou modification d'un script : attendre la fin de compilation
  (`mcpforunity://editor/state` → `data.compilation.is_compiling == false`) puis `read_console` (erreurs).
- Vérifier les API Unity avec `unity_reflect` avant de les utiliser (éviter les API inventées ou obsolètes).
- Les captures MCP vont dans `Assets/Screenshots/` (ignoré par Git).

## Git
- Dépôt GitHub de l'auteur, seul contributeur. Commits réguliers sur `main`, à chaque étape qui fonctionne ;
  push quand c'est pertinent.
- `.gitignore` Unity standard (+ `Assets/Screenshots/`, `.claude/settings.local.json`, `.idea/`, `.vscode/`).
- `.gitattributes` : Unity YAML en `eol=lf`, Git LFS pour images / audio / polices (Git LFS est installé).
  Sources `.aseprite` / `.ase` / `.kra` marquées binaires.
- Messages de commit en français.

## Périmètre actuel : prototype jouable sans vrais sprites
1. Horloge et boucle d'une journée (8h→12h, pause, 14h→20h, nuit).
2. Clients et vente (file d'attente, vue vendeur, négociation, effets sur argent / confiance / réputation).
3. Tir et mimics (viser, tirer, amende, récompense, vague de zombies).

**Hors périmètre pour l'instant** : combat Undertale-like (une attaque retire simplement des PV), vrais graphismes,
menus soignés, idées « après avancement » de `idees.txt` (difficultés, marché en ligne, arrière-boutique ouverte…).

## Décisions prises
- 2026-11-10 : pas de paquet Pixel Perfect séparé (composant URP). TMP Essential Resources importées.

## Décisions en attente
- Dépôt distant : `origin` pointe vers `PilMix/The-Cursed-Commerce-2026-11-10_17-51-07`,
  alors que l'auteur parle de `PilMix/The-Cursed-Commerce`. À trancher avant le premier push.
- PPU (32 demandé, 16 envisagé), distinction zombie / mimic, déroulé d'une vente, nombre de clients par jour,
  portraits de la vue vendeur… → voir les questions de la session du 2026-11-10.
