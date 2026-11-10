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
- Import des sprites : Filter Mode **Point**, Compression **None**, **PPU 16** pour tous les sprites
  (1 unité = 1 tuile ; personnage = 2×4 unités ; objet = 2×2 ; écran = 40×22,5 unités).
- Attention : 360 px = 22,5 tuiles de 16 → la boutique tient sur 22 rangées + 8 px (ou un fond unique 640×360).
- Code : classes / variables **en anglais**, commentaires **en français**.
- **Tout l'équilibrage est réglable dans l'Inspector** (ScriptableObjects), jamais en dur dans le code.
- Les formes temporaires doivent pouvoir être remplacées facilement par les sprites finaux.

## Workflow Unity / MCP
- Après création ou modification d'un script : attendre la fin de compilation
  (`mcpforunity://editor/state` → `data.compilation.is_compiling == false`) puis `read_console` (erreurs).
- Vérifier les API Unity avec `unity_reflect` avant de les utiliser (éviter les API inventées ou obsolètes).
- Les captures MCP vont dans `Assets/Screenshots/` (ignoré par Git).

## Git
- Dépôt GitHub `PilMix/The-Cursed-Commerce`, l'auteur est seul contributeur. Commits réguliers sur `main`,
  à chaque étape qui fonctionne ; push quand c'est pertinent.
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

## Décisions prises (2026-11-10)
- **Dépôt** : `origin` = `https://github.com/PilMix/The-Cursed-Commerce.git` (l'autre dépôt daté est abandonné).
- **Pixel Perfect** : composant URP, pas de paquet séparé. TMP Essential Resources importées.
- **PPU 16** pour tous les sprites.
- **Zombie visible, mimic caché** : le zombie se reconnaît en vue boutique (démarche, teint), fonce vers le comptoir
  et attaque s'il l'atteint. Le mimic ressemble à un client normal, fait la queue, et se trahit en vue vendeur
  (sueur, tics, yeux jaunes, marque sous UV sur son objet). Conclure une transaction avec un mimic → il attaque
  (`COMMISSION FAILED` si c'est mortel).
- **Faux indices selon la difficulté** : en *Normal*, un client normal ne montre jamais d'indice ;
  en *Difficile*, il peut en montrer un (sueur, tic). → profil de difficulté en ScriptableObject.
- **Achat ET vente au comptoir** : clients acheteurs (veulent un objet du stock, le joueur fixe le prix)
  et clients vendeurs (apportent un objet : on l'EXAMINE — faux, abîmé, maudit — puis on propose un prix de rachat).
- **Le temps continue en vue vendeur** : la boutique vit pendant la vente ; alerte quand un zombie entre ;
  bascule de vue à tout moment ; **tir possible dans les deux vues** (à bout portant en vue vendeur).
- **Portraits** : buste dédié en vue vendeur (≈128×128) + calques d'indices réutilisables
  (sueur, yeux jaunes, tic). Les mimics réutilisent les bustes des clients normaux + calques.
- **Rythme** : 1 heure de jeu ≈ 45 s réelles (journée de boutique ≈ 7 min 30) ; ~12 clients au jour 1,
  ~20 au jour 30. Réglable dans l'Inspector.

## Décisions techniques (Claude)
- Une seule scène Unity de jeu contenant les deux vues (boutique + vendeur), puisque le temps continue
  pendant la vente. Scène de menu séparée.
- Les sprites ne sont référencés que via les ScriptableObjects ; les formes temporaires sont de vrais PNG
  aux dimensions finales : l'auteur écrase le PNG par son export (même nom) → GUID conservé, rien à relier.
- Un `AssetPostprocessor` impose les réglages d'import (Point, None, PPU 16) dans le dossier d'art.

- **Langue du jeu : français** pour tous les textes visibles (dialogues, objets, UI, menus).
  Les textes restent stockés hors du code (ScriptableObjects) pour une éventuelle traduction plus tard.
  Exception : les titres des fins gardent le libellé choisi par l'auteur (`NO MONEY LEFT`, `YOU DIED`,
  `COMMISSION FAILED`) sauf avis contraire.

## Décisions en attente
- Validation du plan du prototype proposé le 2026-11-10.
