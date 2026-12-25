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

## Données modifiables sans code (règle prioritaire)
L'auteur doit pouvoir modifier le jeu **depuis l'éditeur Unity, sans ouvrir un script**. Le code fournit des
mécanismes génériques ; le contenu (objets, valeurs, textes, sprites) vit dans des assets.

### Objets
- **Un objet = un asset `ItemDefinition`** (ScriptableObject), un fichier par objet dans `Assets/Data/Items/`.
  Créer un objet = `clic droit > Create > Cursed Commerce > Item`, le remplir, c'est tout.
- Tout ce qui décrit un objet est dans cet asset, jamais dans le code : nom affiché, description, sprite 32×32,
  prix de base (achat / revente), fourchette de négociation, rareté / fréquence d'apparition, jour d'apparition,
  probabilités d'état (authentique / faux / abîmé / maudit), indices visibles à la loupe et à la lampe UV
  (sprites de calques + textes), effet d'un objet maudit, etc.
- **Aucune liste d'objets en dur** : pas d'`enum ItemType`, pas de `switch` sur un nom ou un identifiant d'objet.
  Le code ne référence que des `ItemDefinition`. Le catalogue (`ItemCatalog`) se remplit automatiquement
  (bouton « Rafraîchir » ou recherche des assets du dossier) : ajouter / supprimer un objet ne demande aucune
  modification de code ni de liste à tenir à jour à la main.
- Les **états et indices** (faux, abîmé, maudit, marque UV…) sont eux aussi des assets réutilisables
  (`ItemConditionDefinition`, `ClueDefinition`) qu'on glisse dans un objet, plutôt que des cas codés un par un.
- Les **outils d'examen** (loupe, lampe UV…) sont des assets ; un objet déclare quels indices chaque outil révèle.

### Ergonomie dans l'Inspector
- Chaque champ exposé a un `[Tooltip]` **en français** qui explique son effet en jeu et son unité
  (€, %, secondes réelles, heures de jeu…). Regrouper avec `[Header]`, borner avec `[Range]` / `[Min]`.
- Noms de champs lisibles dans l'Inspector (en anglais dans le code, mais explicites : `basePrice`, `cursedChance`…).
- `OnValidate()` signale les erreurs de saisie dans la console (sprite manquant, prix min > max, probabilités
  dont la somme ≠ 100 %…) au lieu de laisser le jeu planter.
- Pas de valeurs magiques dans les scripts : toute constante de gameplay passe par un ScriptableObject
  (objets, clients, journée, économie, difficulté, tir).

### Même principe pour le reste du contenu
- Clients (bustes, dialogues, comportements, objets recherchés), mimics, zombies, profils de difficulté,
  textes d'interface et de dialogue : assets éditables, créés via le menu `Create > Cursed Commerce`.
- Si une demande de l'auteur **exige vraiment du code** (nouvelle mécanique, nouvel outil au comportement
  inédit), Claude le dit clairement et, si possible, l'expose ensuite sous forme d'asset pour les variantes futures.
- Quand Claude ajoute un type d'asset, il crée au moins un exemple rempli et indique à l'auteur où le trouver
  et comment en créer un nouveau.

## Organisation du projet (étape 0, 2026-11-10)
- `Assets/Art/` : images du jeu (réglages d'import imposés par `SpriteImportPostprocessor`).
  Sous-dossiers : `Characters` (32×64, pivot aux pieds), `Portraits` (bustes 128×128), `Tells` (calques
  d'indices 128×128 alignés sur les bustes), `Tiles` (16×16, + `TileAssets/`), `Props` (mobilier, pivot en bas),
  `Views` (fonds de la vue vendeur 640×360).
- Formes temporaires : menu `Cursed Commerce > Générer les sprites temporaires manquants`
  (`PlaceholderSpriteGenerator`, n'écrase jamais un fichier existant).
- `Assets/Data/` : assets de contenu (ScriptableObjects), ex. `Data/Items/`.
- `Assets/Input/GameControls.inputactions` : actions du projet (asset « project-wide »).
  Carte `Gameplay` : Point (souris), Fire (clic gauche), Reload (R), SwitchView (Tab) ; carte `UI` conservée.
- `Assets/Scripts/Runtime/` (asmdef `CursedCommerce`, espaces de noms `CursedCommerce.*`)
  et `Assets/Scripts/Editor/` (asmdef `CursedCommerce.Editor`).
- Scène `Assets/Scenes/Game.unity` : `ShopView` (origine, tilemaps `Floor`/`Walls`, mobilier),
  `CounterView` (en x = 100), `Main Camera` (Pixel Perfect 640×360, PPU 16, Windowbox), `Systems`
  (`GameInput`, `ViewManager`). `_TemporaryPreview` = personnages d'aperçu, à supprimer à l'étape 2.
- Tri de profondeur : Renderer2D en axe personnalisé (0, 1, 0) → plus bas à l'écran = devant.
- Paquets retirés : Visual Scripting, Unity Version Control, Multiplayer Center.

## Boucle de journée (étape 1, 2026-11-10)
- Réglages dans `Assets/Data/Config/` : `GameConfig` (point d'entrée, référencé par les scènes) →
  `DaySchedule`, `Economy`, `Weapon`, `GameTexts` (tous les textes FR de l'interface, avec `{0}` à conserver).
  Menu de création : `Create > Cursed Commerce > Réglages > …`.
- Code : `Core/RunState` (état sauvegardé, données pures), `Core/ShopServices` (munitions, soins, amélioration,
  loyer), `Core/SaveSystem` (JSON dans `Application.persistentDataPath/save.json`), `Core/GameSession`
  (choix du menu), `Core/GameController` (orchestration de la scène Game), `DayCycle/DayClock` (horloge pure),
  `Interface/*` (HUD, écran pause/nuit, écran de fin, menu).
- Phases : Matin → Fermeture (porte close, on attend que la boutique soit vide via `GameController.IsShopEmpty`,
  à brancher à l'étape 2) → Pause (temps arrêté, écran de services) → Après-midi → Fermeture → Nuit.
- Nuit : faillite si argent < 0 ou loyer impayable ; loyer prélevé automatiquement les nuits des jours multiples
  de `rentIntervalDays` ; victoire à la nuit du jour `daysToWin`.
- Sauvegarde au début de chaque journée ; une défaite propose « Reprendre au début du jour N ».
  « Recommencer » efface la sauvegarde. Lancer directement la scène Game reprend la sauvegarde si elle existe.
- `GameController.debugClockSpeed` (Inspector, objet `Systems`) accélère l'horloge pour les tests.
- Build : `MainMenu` (index 0) puis `Game` (index 1).
- Interface uGUI + TMP (Canvas Overlay, référence 640×360) ; `Editor/UiBuilder` sert à Claude pour monter
  les écrans via MCP. Police temporaire LiberationSans (police pixel à prévoir).
- Tests EditMode : `Assets/Tests/EditMode` (horloge, économie, sauvegarde).
- Piège MCP : `EditorSceneManager.NewScene` décharge les assets chargés avant → recharger les références
  après avoir créé une scène. En Play, si l'éditeur n'a pas le focus, mettre `Application.runInBackground = true`
  pour que les frames avancent.

## Clients et vente (étape 2, 2026-11-10)
- **Contenu** (tout dans `Assets/Data/`, créé via `Create > Cursed Commerce > …`) :
  - `Items/Item_*.asset` (`ItemDefinition`) : nom, nom avec article (dialogues FR), icône 32×32, image d'examen
    optionnelle, cote, prix grossiste (≈55 %), fourchettes acheteur (90–110 %) et vendeur (45–70 %) **par objet**,
    poids de demande / d'apport, jour d'apparition, vendu par le grossiste, liste d'états (état + % + indices).
  - `Conditions/` (`ItemConditionDefinition`) : Authentique, Abîmé (50 %), Faux (10 %, invisible pour l'acheteur,
    −5 confiance à la revente), Maudit (invisible, −10 PV par nuit et par exemplaire en stock, −5 réputation à la
    revente). **Les effets d'un état (dont la malédiction) sont portés par l'état, pas par l'objet.**
  - `Clues/` (`ClueDefinition`) : outil révélateur + calque 32×32 + texte. `Tools/` : Œil nu, Loupe, Lampe UV (teinte).
  - `ItemCatalog.asset` : rempli automatiquement (import d'asset ou menu `Cursed Commerce > Rafraîchir le catalogue`).
  - Les identifiants de sauvegarde = GUID des assets (`ContentDefinition.Id`), recopiés automatiquement.
  - `Customers/Customer_Normal.asset` : sprites, vitesse, % de vendeurs (35), patience, toutes les répliques FR.
  - `Config/Traffic.asset` (12 → 20 clients/jour, ×0,5 à ×1,5 selon la réputation), `Config/Negotiation.asset`.
  - Stock de départ et état standard (Authentique) dans `Config/Economy.asset`.
- **Négociation** (`Trading/Negotiation`, pure) : acheteur = max secret = cote × valeur visible × tirage ×
  (1 + 20 % × confiance/100) ; au-dessus (≤ +25 %) contre-offre (2 max), sinon refus. Vendeur = minimum secret =
  demande − 20 % ; un peu en dessous → contre-offre à mi-chemin, trop bas → refus.
- **Effets** : vente ≤ cote → confiance +2 ; > 110 % → −3 ; client satisfait → réputation +1 ; refus → −1/−1 ;
  rupture de stock, client renvoyé, client impatient → réputation −1. À la vente, l'exemplaire au plus petit
  `saleOrder` part en premier (authentique avant abîmé, faux, maudit).
- **Boutique** : `ShopView/Waypoints` (`ShopLayout` + `ShopWaypoint` reliés, plus court chemin) : porte, 4 places
  d'étagères, 9 places de file (la 0 face au comptoir). `CustomerManager` répartit les arrivées sur les heures
  d'ouverture, gère la file et la patience. Prefab `Assets/Prefabs/Customer.prefab` (collider prêt pour le tir).
- **Comptoir** : `CounterService` (logique) + `CounterPanel` (UI) + `CounterViewPresenter` (buste, objet sur le
  comptoir, objet ×4 en EXAMINER avec calques). Alerte « client au comptoir » en vue boutique.
- **Nuit** : grossiste (`WholesalerPanel`) à gauche de l'écran de nuit ; dégâts des objets maudits en stock.
- Placeholders : `Art/Items/item_*.png` (menu `Générer les icônes temporaires des objets`), `Art/Clues/*.png`.
- Piège MCP : ne jamais modifier un script pendant le Play (recompilation → état perdu, erreurs en cascade).

## Tir, zombies et mimics (étape 3, 2026-11-10)
- **Tir** (`Combat/Gun`) : curseur normal (le viseur a été retiré à la demande de l'auteur),
  clic gauche = tir (jamais sur un bouton d'interface), R = recharger (`Weapon.reloadSeconds`).
  Vue boutique : client le plus « devant » sous le viseur (collider du prefab). Vue vendeur : clic sur le buste
  (collider de `CounterView/CustomerBust`) = tir à bout portant. Pas de tir pendant la pause, la nuit, la fin.
  Règles pures dans `Combat/CombatRules` (munitions, conséquences d'un tir mortel, tirage du type d'arrivée).
- **Types de clients** (`Data/Customers/`) — tout est réglable par type : comportement (Client / Fonceur), PV,
  argent / confiance / réputation si on l'abat (+ message), attaques, indices de visage, état forcé de l'objet apporté.
  - Normal : −150 € (police), confiance −10, réputation −15 ; faux indices possibles (sueur, tic) selon la difficulté.
  - Zombie (Fonceur) : visible, 2 PV, fonce vers `Waypoints/CounterAttack`, mord 10 PV toutes les 2 s ;
    abattu : +40 €, réputation +3, 25 % de chance de vague (2–3 zombies au jour 1, 3–5 au dernier jour).
  - Mimic : apparence d'un client normal, 2–3 indices (sueur, tic, yeux jaunes clignotants), apporte toujours un
    objet « Maudit » ; transaction conclue → attaque 35 PV (`COMMISSION FAILED` si mortelle) ; renvoyé ou vexé →
    30 % d'attaque à 20 PV (`YOU DIED`) ; abattu : +80 €, réputation +5.
- Part des arrivées (`Config/Traffic`) : zombies 10 % → 20 %, mimics 8 % → 15 % du jour 1 au dernier jour.
- **Indices de visage** (`Data/Tells/`, `TellDefinition`) : calque 128×128 aligné sur les bustes, clignotant ou non
  (`Views/TellBlinker`).
- **Difficulté** (`Data/Difficulty/`) : `Difficulty_Normal` (0 % de faux indices) et `Difficulty_Hard` (25 %).
  Changer = glisser l'autre profil dans `GameConfig.difficulty` (pas encore de choix dans le menu).
- Interface : messages temporaires (`HudView.ShowMessage`), voile rouge quand le vendeur perd des PV, alerte
  « zombie entré » en vue vendeur. Un zombie présent empêche la fin de la fermeture (il faut l'abattre).
- Les erreurs « PlayerLoop called recursively » viennent des captures d'écran MCP en Play, pas du jeu.

## Retours de l'auteur (2026-11-10, après l'étape 3)
- **Comptoir pleine hauteur** : de la cloison de l'arrière-boutique (y = 2) jusqu'en bas de l'écran, reculé
  d'une tuile (x = −11, sprite 32×224). Vendeur à x = −14,5 ; place de file 0 et point d'attaque des zombies à x = −8,5.
- **Pas de viseur** : curseur système normal, on tire en cliquant sur un client.
- **Entrée en vue vendeur uniquement via « PARLER »** : bouton flottant au-dessus de la tête du client au comptoir
  (vue boutique). Tab ne mène à la vue vendeur que si un client attend. Retour à la boutique : bouton
  « Retour boutique » / Tab, et **automatique** 1,5 s après le départ du client (`CounterService.returnToShopDelay`).
- **Vue vendeur** : le client est affiché en grand (buste ×2 = 256×256 à l'écran), au centre droit ; c'est là que
  les anomalies se voient. Commandes dans une colonne à gauche, réplique du client en bas, sur le comptoir.

## Refonte du tir et des entités (décidée et implémentée le 2026-11-10) — PRIORITAIRE sur les sections précédentes
Implémentation : `Gun.ShootAt` appelé par le bouton TIRER (`CounterPanel.shootButton`) ; zombie = type « Client »
(Shopper) avec indices `Tell_GreenSkin`, `Tell_GlassyEyes`, `Tell_Wounds` ; risque d'attaque pendant la discussion
= `talkAttackChancePercent` / `talkAttackIntervalSeconds` / `talkAttackDamage` (zombie 15 % / 4 s / 15 PV,
mimic 10 % / 4 s / 15 PV) ; fin d'échange = `attackOnDealChancePercent` (zombie 60 %, mimic 100 %) et
`attackOnRefusalChancePercent` (zombie 40 %, mimic 30 %) ; indices légers en boutique = arrêts brusques
(`oddPauseIntervalSeconds`) ; chaque zombie abattu ajoute `Traffic.zombiePercentBonusPerKill` (5 %) jusqu'au soir,
et 25 % de chance d'une vague de zombies déguisés qui rejoignent la file. Les comportements « Fonceur » et
l'alerte zombie restent dans le code mais ne sont plus utilisés par les assets.
- **En boutique, tout le monde a l'air normal**, zombies compris. Zombies et mimics se promènent et **font la
  queue** comme les clients. La vue boutique sert à observer (avec de **légers indices** : démarche bizarre,
  client figé…) et à appuyer sur PARLER pour le client au comptoir. **On n'y tire plus.**
- **Le tir se fait uniquement en vue vendeur**, avec un **bouton TIRER** dans les commandes (à côté de
  PARLER / EXAMINER).
- **Indices différents en vue vendeur** : zombie = peau verdâtre, yeux vitreux, plaies ; mimic = sueur, tics,
  yeux jaunes. Les deux se tuent pareil.
- **Entité non abattue = chance d'attaque, à deux moments** : petit risque régulier pendant la discussion
  (plus on traîne, plus c'est dangereux) et gros risque à la fin de l'échange (vente, refus, renvoi).
  Mort pendant/après une vente conclue avec l'entité → `COMMISSION FAILED` ; sinon → `YOU DIED`.
- **Tuer un zombie augmente le taux d'apparition des zombies** (pour le reste de la journée) : d'autres zombies
  déguisés entrent et rejoignent la file. Plus de ruée visible vers le comptoir.
- Tuer un client normal : amende, confiance et réputation en baisse (inchangé).

## Retours de l'auteur, 2e série (2026-11-10)
- Comptoir reculé à x = −12 : son bord droit est aligné avec le mur de l'arrière-boutique. Vendeur x = −15,
  place de file 0 et point d'attaque à x = −9,5.
- **1 heure de jeu = 60 s réelles** (`DaySchedule`).
- **Tapis rouge** sous la file d'attente : tilemap `ShopView/Grid/Carpet` (tuile `Art/Tiles/carpet.png`).
- **Prix** : `ItemDefinition.newPrice` (prix neuf, repère) en plus de la cote. Au comptoir : prix neuf, cote,
  prix payé pour l'exemplaire (le stock mémorise le coût, `StockEntry.totalCost`) et **marge colorée** sous le prix
  (vert = gain, rouge = perte) : vente = prix − payé ; rachat = cote − prix proposé.
- **Dialogue lettre par lettre** (`Interface/TypewriterText`, vitesse et pause de ponctuation réglables).
- **Combat en QTE** (remplace la simple perte de PV) : quand une entité attaque (pendant la discussion, après une
  vente, après un refus/renvoi), `Combat/CombatController` lance une suite de QTE (`QteSequence`) : touche affichée
  (selon la disposition du clavier) + barre de temps qui raccourcit. Réglages par type (`qteCount`,
  `qteFirstWindowSeconds`, `qteSpeedupFactor` ; mimic 3 QTE 6 s ×0,7 ≈ 13 s, zombie 3 QTE 5 s ×0,7) et communs
  (`Config/Qte` : touches Espace/E/F/G, mauvaise touche = raté, pauses). Chaque QTE raté = dégâts de l'attaque
  ÷ nombre de QTE ; tout réussir = créature abattue (prime). Sinon elle s'enfuit. Le temps de la boutique est
  suspendu pendant le combat (`GameController.InCombat`).

## Retours de l'auteur, 3e série (2026-11-10)
- Tapis rouge uniquement sous les places d'arrêt (2×2 tuiles par place). Places de file : 0 en (−10, −6),
  puis tous les 3 tuiles de x = −7 à 14 (y = −8). Point d'attaque (−10, −3).
- La porte (point d'apparition / disparition des clients) est à l'intérieur, en (18, −1) : les clients apparaissent
  et disparaissent en touchant la porte, sans traverser le mur.
- Le jeu remplit la fenêtre : Pixel Perfect Camera en **Stretch Fill** (échelle non entière, proportions gardées).
- « Cote » renommée **« Prix conseillé »** dans l'interface (= prix de revente juste d'occasion, `basePrice`).
- **Négociation par humeur** (remplace le nombre fixe de contre-offres) : chaque client a une humeur 0–100
  affichée par une **barre « Humeur »** à droite du buste. Prix refusé → humeur perdue
  (`moodLossPerRefusedOffer` + `moodLossPerPercentGap` × écart %) × sensibilité ; bonne affaire → humeur gagnée ;
  à 0, il part (refus). Réputation + seulement si l'humeur finale ≥ `satisfiedMoodThreshold` (50).
- **Personnalités** (`Data/Personalities/`, `CustomerPersonality`, tirées selon leur poids par type de client) :
  Facile (30 %, humeur 75–95, sensibilité 0,5, paie +10 %), Normal (40 %), Coriace (20 %, sensibilité 1,5, −10 %,
  vend difficilement), Pressé (10 %, perd 1,5 d'humeur par seconde au comptoir).

## Feuille de route décidée le 2026-11-10 (dans l'ordre)
1. **Page d'accueil** : Continuer / Nouvelle partie (choix Normal ou Difficile, gardé dans la sauvegarde) /
   Paramètres (volumes musique et effets, plein écran, vitesse du texte… sauvegardés sur le PC) / Quitter.
2. **Audio** : sons temporaires (cloche de porte, tir, morsure, pièces, « blabla » du dialogue) remplaçables, et
   **emplacements de musique prêts mais vides** (menu, journée, nuit, combat) : l'auteur composera ses musiques.
3. **Bilan de fin de journée** : ventes, achats, amendes, primes, entités abattues, gain net.
4. **Stock visible en journée** (touche dédiée) : quantités, prix payé, demande observée.
5. **Indices de plus en plus subtils au fil du mois** (moins d'indices, plus de clignotement en fin de mois).
6. **Bustes dessinés en 256×256, affichés ×1** (placeholders et calques d'indices à passer en 256×256).
7. **Tutoriel du jour 1** : clients scriptés (normal, faux objet, mimic) avec bulles d'aide.

## Page d'accueil (feuille de route, point 1 — fait le 2026-11-10)
- Scène `MainMenu` : `MenuRoot` (`MainMenuController`) avec 3 panneaux : principal (Continuer « jour N — difficulté »,
  Nouvelle partie, Paramètres, Quitter), difficulté (un bouton par profil de `GameConfig.difficulties` + description,
  avertissement si une sauvegarde va être écrasée), paramètres (musique, effets, vitesse du texte, plein écran).
- `DifficultyProfile` hérite de `ContentDefinition` (identifiant stable) ; la difficulté choisie est enregistrée dans
  `RunState.difficultyId` ; `GameController.Difficulty` la retrouve (sinon `GameConfig.difficulty` par défaut).
- `Core/GameSettings` : paramètres du joueur en PlayerPrefs (volumes, plein écran, vitesse du texte), événement
  `Changed`. La vitesse du texte multiplie celle de `TypewriterText`.

## Audio (feuille de route, point 2 — fait le 2026-11-10)
- `Config/Audio.asset` (`AudioConfig`) : **musiques vides** (menu, journée, nuit, combat) que l'auteur remplira avec
  ses morceaux ; effets : cloche de porte, tir, blessure, pièces, voix du dialogue, QTE réussi / raté.
- Sons retirés le 2026-11-10, puis **remis le 2026-11-16 à la demande de l'auteur** (synthèse plus soignée) :
  menu `Cursed Commerce > Générer les sons temporaires manquants` (`Editor/PlaceholderSoundGenerator`) crée les .wav
  absents dans `Assets/Audio/Sfx/` et remplit les champs vides des `AudioConfig` (n'écrase rien). 20 sons : effets
  (+ `reload`, `emptyClick`, `scream`, `cameraShutter`, `lightSwitch`, `pageTurn`, `uiClick`, `objectiveDone`,
  `endSting`) et boucles (`shopAmbience` horloge, `heartbeat` sous `heartbeatBelowHealthPercent`, `powerHum` en panne)
  gérées par `GameController.UpdateAmbience` via `AudioManager.Loop` (coupées en pause / fin de partie).
  Ambiances adoucies le 2026-12-25 (retour de l'auteur : tic-tac et crépitement stressants) : sons graves, sans bruit ni
  grésillement, `shopAmbienceVolume` 0,15 et `powerHumVolume` 0,1. Garder toute boucle d'ambiance discrète.
  Le clic des boutons est joué par `AudioManager` pour tout bouton ou case interactif sous la souris.
- **Musiques de l'auteur** dans `Assets/Audio/Music/` (mode d'emploi : `LISEZ-MOI.txt` du dossier). Priorités :
  `SeasonDefinition.dayMusic/nightMusic` » `AudioConfig.dayMusic/nightMusic` (`GameController.RefreshMusic`) ;
  `BossDefinition.finalFormMusic` (forme finale) » `BossDefinition.music` » `AudioConfig.bossMusic` » `combatMusic`.
- `Core/AudioManager` (objet `Audio` dans chaque scène) : musique avec fondu, effets, volumes de `GameSettings`.
  API : `AudioManager.Play(a => a.gunshot)`, `AudioManager.Music(a => a.dayMusic)`. Musique de jour pendant
  l'ouverture, de nuit en pause et la nuit, de combat pendant les QTE.

## Bilan et stock (feuille de route, points 3 et 4 — faits le 2026-11-10)
- `Core/DayReport` (pur, remis à zéro chaque matin, non sauvegardé) : ventes (recette, marge), rachats, primes,
  amendes, entités / innocents abattus, clients perdus, loyer, demande par objet. Alimenté par `CounterService`,
  `CustomerManager` et `GameController`.
- `Interface/DayReportScreen` : bilan affiché le soir, avant l'écran de nuit (gain net en vert / rouge).
- `Interface/StockPanel` : touche **I** (action `Gameplay/Inventory`) pour voir le stock en journée : quantité,
  prix payé moyen, nombre de demandes du jour. Le jeu continue pendant qu'il est ouvert.

## Indices et bustes (feuille de route, points 5 et 6 — faits le 2026-11-10)
- `CustomerTypeDefinition.tellCount` (jour 1) → `tellCountLastDay` (dernier jour), progression linéaire ;
  `allTellsBlinkFromProgress` : passé cet avancement du mois, tous ses indices clignotent (`TellBlinker`).
  Mimic : 2–3 indices → 1 ; zombie : 2–3 → 1–2 ; clignotement forcé à partir de 66 % du mois.
- **Bustes et calques d'indices en 256×256, affichés ×1** (`CustomerBust` à l'échelle 1, collider 14×15 unités).
  Placeholders dessinés en 128 puis agrandis ×2 (`Spec.Scale`) : l'auteur dessine directement en 256×256.

## Tutoriel du jour 1 (feuille de route, point 7 — fait le 2026-11-10)
- Tapis rouge : **seulement devant le comptoir** (place 0), à la demande de l'auteur.
- `Data/Tutorial.asset` (`TutorialDefinition`, référencé par `GameConfig.tutorial`) : liste d'étapes éditables
  (message, visiteur préparé optionnel — type, objet, achat/vente, état, caractère, indices, sans attaque — et
  déclencheur : OK, client au comptoir, vue vendeur ouverte, mode EXAMINER, client parti).
- 12 étapes : accueil → client acheteur (montre) → PARLER → vente → client vendeur d'un **faux** (radio) →
  EXAMINER + loupe → renvoi → **mimic** aux 3 indices → TIRER → conclusion.
- `Tutorial/TutorialDirector` : se lance au jour 1 si `RunState.tutorialDone` est faux ; **horloge arrêtée**
  (`GameController.ClockPaused`) et aucune arrivée aléatoire pendant le tutoriel ; bulle d'aide en haut à droite
  (texte lettre par lettre, OK, « Passer le tutoriel »). À la fin : `tutorialDone = true`, la journée reprend.

## Vision à long terme (questions/réponses du 2026-11-10, à implémenter plus tard)
**Prochaine session : commencer par le retour de partie de l'auteur (il joue 2-3 jours), puis équilibrer.**

Structure de jeu
- **Campagne de 6 mois (saisons)** + **mode infini** débloqué ensuite. Le loyer **augmente chaque mois**.
- Chaque mois = 30 jours + **événements** : visite de la police (amende si objet maudit/faux en stock),
  livraison mystère (objet rare ou maudit), panne de courant (indices difficiles à voir, lampe nécessaire),
  nuit sanglante (beaucoup d'entités, primes doublées).
- **Boss en fin de chaque semaine** ; les boss ont un **vrai combat type Undertale/Pokémon** (écran dédié).
  Les entités normales gardent les QTE.
- Saisons : changent le **décor** de la boutique et apportent des **règles spéciales** (ex. hiver : clients pressés).
- **Histoire complète** sur 6 mois (pourquoi la boutique est maudite…), le vendeur est un personnage.

Règles à modifier — **bloc A FAIT le 2026-11-11** (sauf QTE, prévu au bloc B)
- ✅ **Réputation à 0** : plus de défaite (`Economy.lowReputationLosesDay` = faux) ; à réputation 0 il ne vient
  plus que 10 % des clients (`Traffic.reputationMultiplierAt0` = 0,1).
- ✅ **Objets maudits en stock** : plus de dégâts la nuit (`nightDamageWhileInStock` = 0) ; chaque exemplaire gardé
  la nuit ajoute `entityPercentBonusPerUnit` (5) points de % d'entités le lendemain (`RunState.entityBonusPercent`,
  moitié zombies / moitié mimics), annoncé sur l'écran de nuit.
- ✅ **Loyer qui augmente chaque mois** : `ShopServices.RentAmount(day)` = loyer de base + `rentIncreasePerMonth`
  (100 €) × mois écoulés (`daysPerMonth` = 30).
- ✅ **Indices discrets en boutique** (par type de client, en %) : **fixer le vendeur** (`stareChancePercent`,
  `stareSeconds`, sprite `stareSprite` = `Art/Characters/customer_stare.png`), **tourner en rond**
  (`circlingChancePercent`, `circlingLaps`), **ombre bizarre** (`oddShadowChancePercent`, `oddShadowSprite` =
  `shadow_odd.png`). Tous les clients ont une ombre (`Shadow`, enfant du prefab, `shadow.png`).
  Zombie : 30 % / 40 % / 50 % ; mimic : 40 % / 20 % / 40 %.
- ⏳ **QTE** : remplacer les touches par des **cibles à cliquer** (bloc B).
- Innocent abattu : règle actuelle conservée (150 €, −15 réputation, −10 confiance).
- Rappel : un combat (QTE) fige toute la boutique, y compris quand le joueur est en vue boutique.

Interface — **bloc B FAIT le 2026-11-11** (sauf police pixel)
- ✅ **5 emplacements de sauvegarde** (`SaveSystem.SlotCount`, fichiers `save_slot{N}.json`, l'ancien `save.json`
  est déplacé dans l'emplacement 1 s'il est libre). `SaveSystem.CurrentSlot` = partie en cours,
  `LastPlayedSlot` (PlayerPrefs) = « Continuer » de la page d'accueil. Page d'accueil : Continuer / **Jouer**
  (panneau des 5 emplacements : Continuer ou Nouvelle partie → choix de la difficulté) / Paramètres / Quitter.
- ✅ **Menu pause** (Échap, action `Gameplay/Pause`) : `Interface/PauseMenu`, `Time.timeScale = 0`, Reprendre /
  Paramètres / Menu principal (la journée en cours sera rejouée). Tab et I sont ignorés pendant la pause.
- ✅ **QTE en cibles à cliquer** : `QtePanel` place une cible (`Art/UI/qte_target.png`) au hasard dans `TargetArea` ;
  clic sur la cible = réussi, clic à côté = raté (`Qte.wrongClickFails`), temps écoulé = raté ; la cible rétrécit
  (`Qte.targetSize` 40, `targetShrinkPerStep` 0,85). L'ancien mode clavier n'est plus utilisé.
- ✅ **Icônes dans le HUD** (`Art/UI/icon_*.png`, 12×12, remplaçables) ; les textes du HUD ne gardent que les nombres.
- ✅ **Police pixel** : **Pixelify Sans** (Google Fonts, licence SIL OFL 1.1 — `Assets/Fonts/PixelifySans-OFL.txt`
  à garder avec la police), accents français inclus. Police TMP `Assets/Fonts/PixelifySans SDF.asset` en mode
  **SDF** (le mode bitmap brut devenait illisible aux petites tailles), atlas dynamique ; police par défaut de TMP
  (`TMP Settings`) et appliquée à tous les textes des deux scènes ; `UiBuilder.Text` l'utilise automatiquement.

Structure — **bloc C FAIT le 2026-11-11**
- `Data/Campaign.asset` (`CampaignDefinition`, référencé par `GameConfig.campaign`) : **6 mois** (`Data/Seasons/`,
  `SeasonDefinition`) — Automne, Fin d'automne (+5 % d'entités), Début d'hiver (clients pressés +0,5 humeur/s),
  Plein hiver (×0,85 clients, +5 % entités, +1 humeur/s), Printemps (×1,1 clients), Été (×1,2 clients, +5 % entités).
  Chaque mois : tuile de sol (`Art/Tiles/floor_*.png`), lumière ambiante, texte d'introduction, règles spéciales.
- Durée de la partie = mois × `Economy.daysPerMonth` (180 jours) → `GameController.TotalDays`, qui sert aussi
  de repère à la progression (clients 12 → 20, part d'entités, indices de plus en plus discrets) sur toute la campagne.
- **Événements** (`Data/Events/`, `DayEventDefinition`, un au plus par jour, tiré au matin AVANT la sauvegarde pour
  qu'une journée rejouée garde le même) : Nuit sanglante (3 %, dès J10, +30 % d'entités, primes ×2),
  Panne de courant (5 %, dès J5, lumière à 30 %), Visite de la police (6 %, dès J4, 60 € par objet faux/maudit le soir),
  Livraison mystère (6 %, dès J2, objet gratuit en stock, 40 % maudit).
- `Campaign/CampaignDirector` (objet `Systems`) : saison, décor (`Tilemap.SwapTile`), lumière, annonces,
  bonus (entités, clients, humeur, primes), police à la tombée de la nuit.
- **Victoire** à la nuit du dernier jour de la campagne → débloque le **mode infini** (`GameSettings.InfiniteUnlocked`,
  case « Mode infini » dans le choix de la difficulté) : les mois bouclent, +5 % d'entités par tour
  (`infiniteEntityBonusPerLoop`), pas de victoire, l'écran de fin affiche le nombre de jours tenus.
- HUD : « Jour N — Saison » ; les messages temporaires passent en file d'attente (plus d'écrasement).

Boss — **bloc D FAIT le 2026-11-11** (choix de l'auteur : esquive pure, 1 boss par saison, arrivée le soir du 7e jour,
contenu proposé par Claude)
- **1 boss par mois** (`SeasonDefinition.boss`, assets `Data/Bosses/`, `BossDefinition`, menu `Create > Cursed Commerce > Boss`).
  Il vient les jours 7, 14, 21, 28 de chaque mois (`Config/BossFight.asset` : `bossEveryDays` 7, `arrivalHour` 19h),
  de plus en plus fort chaque semaine (PV, vitesse, dégâts, prime en % par semaine) ; la 4e fois = **forme finale**
  (bonus en plus, vagues `finalFormOnly`, répliques `finalIntroLines`). En mode infini, chaque tour ajoute 4 semaines.
- Arrivée : annonce le matin, entre déguisé (`disguise` = client normal, `shopSprite` / `disguisePortrait` facultatifs),
  fait la queue sans s'impatienter ; la fermeture attend qu'il soit vaincu. Au comptoir : réplique `greetingLine`,
  pas de négociation ni de TIRER ; 2 s après l'ouverture de la vue vendeur (`CounterService.bossRevealDelay`), le combat.
- **Combat** (`Combat/BossFightController`, écran `UI/BossFightScreen`, objet `Systems`) : répliques d'intro (Espace / clic),
  puis alternance **esquive** (cœur dans une boîte, flèches / ZQSD — actions `Gameplay/Move` et `Gameplay/Confirm`)
  et **frappe** (jauge de timing : dégâts `playerDamage` min–max selon la précision, zone ratée aux bords).
  Vagues (`BossPattern`) : Pluie, Visée, Éventail, Mur (avec trou), Spirale — toutes réglables (durée, cadence, nombre,
  vitesse, taille, dégâts). Projectile reçu = PV perdus + invincibilité 1 s. Mort = `YOU DIED` (rejouer la journée).
  Victoire = prime (× nuit sanglante) + réputation, le boss disparaît. Règles pures dans `Combat/BossRules` (testées).
- Les 6 boss (placeholders `Art/Portraits/boss_*.png` 256×256, `Art/UI/boss_heart.png`, `boss_projectile.png`) :
  Le Collecteur (automne, la dette de la boutique), La Dame des Brumes, Le Marchand de Givre, La Chose sous la Neige,
  La Floraison, **Le Propriétaire** (été : la boutique et ses malédictions lui appartiennent — amorce d'histoire, à
  valider par l'auteur). PV 70 → 120, primes 150 → 300 €.
- `AudioConfig.bossMusic` (vide = musique de combat).

Sprites temporaires détaillés (2026-11-11, à la demande de l'auteur)
- `Editor/DetailedPlaceholderArt.RedrawAll()` (appelé par Claude via MCP, pas de menu) redessine en code, avec contours
  et ombrage : les 13 icônes d'objets, vendeur / client / client qui fixe / zombie (32×64), **10 bustes de clients**
  (`bust_customer_01..10`, `RedrawCustomerBusts()`, utilisés par les types Normal, Mimic et Zombie) et les 6 boss ; `RedrawOverlays()` : ombres (normale / bizarre), calques `tell_sweat` et `tell_green_skin`,
  indices d'objets `clue_damage`, `clue_fake_logo`, `clue_uv_mark` ; `RedrawShopDecor()` : sols (parquet, dalles givrées
  l'hiver, mousse au printemps), mur en briques, tapis, sol de l'arrière-boutique, comptoir (caisse, sonnette, carnet),
  îlots d'étagères garnis, portes, fond et comptoir de la vue vendeur ; `RedrawInterface()` : icônes du HUD, cible des
  QTE, cœur et projectile du combat de boss ; `RedrawRemainingTells()` : tic, yeux jaunes, yeux vitreux, plaies ;
  `RedrawSeasonWalls()` : murs des 6 mois (`Tiles/wall_<saison>.png` + tuiles `TileAssets/wall_*.asset`, reliées à
  `SeasonDefinition.wallTile`) — lierre roux, humidité, givre, neige et glaçons, mousse, briques délavées ;
  `RedrawBossProjectiles()` : projectiles propres aux boss (`UI/proj_*.png`, couleur du boss mise à blanc) ;
  `RedrawMenuArt()` : `UI/menu_background.png` (la boutique la nuit, 640×360) et `UI/menu_logo.png` (enseigne 256×96).
  Scène MainMenu : image `UI/Background` derrière le menu, `Logo` à la place du titre texte (objet `Title` désactivé),
  fond sombre sous les panneaux difficulté / paramètres / emplacements. **Écrase les fichiers** (GUID
  gardés) : ne plus le lancer une fois que l'auteur a mis ses dessins. Les bustes gardent visage et yeux alignés sur
  les calques d'indices.

Build — **bloc E FAIT le 2026-11-11**
- Build Windows 64 bits (Mono, non « development ») : `Builds/Windows/TheCursedCommerce.exe` (dossier ignoré par Git,
  ≈ 105 Mo, ≈ 2 min 30). Scènes : MainMenu (0), Game (1). Société « PilMix », version 0.1, plein écran fenêtré.
- Refaire un build : menu `File > Build Profiles` (Windows) ou via MCP `manage_build` (action build, target windows64).
- **V1 publiée le 2026-12-25** : release GitHub `v1.0` (zip Windows, `bundleVersion` 1.0). Pour la suivante : augmenter
  `bundleVersion`, refaire le build, zipper sans le dossier `*_DoNotShip` (garder la licence de la police), `gh release create`.
  Sans MCP : copier le projet ailleurs et lancer `Unity.exe -batchmode -quit -buildWindows64Player <exe>` sur la copie.
- Les sauvegardes du build sont dans `%USERPROFILE%\AppData\LocalLow\PilMix\The Cursed Commerce\`.

Animations des personnages (2026-11-11)
- `Visuals/CharacterAnimationSet` (asset, `Create > Cursed Commerce > Animations de personnage`) : images d'attente,
  de marche et de mort + vitesses (images/s) + `corpseSeconds` (temps au sol). `Visuals/CharacterAnimator` (composant
  sur le prefab `Customer` et sur `ShopView/.../Seller`) change le sprite : marche pendant les déplacements, attente
  sinon (aussi pendant les arrêts brusques), suspendu quand le client fixe le vendeur (`stareSprite`), désactivé si
  un boss a un `shopSprite`. Client abattu (`CustomerManager.Shoot`) : retiré de la file puis `Customer.Die` joue la
  mort, et l'objet est détruit à la fin.
- Assets `Data/Animations/` : `Anim_Customer` (clients normaux et mimics), `Anim_DisguisedZombie` (zombie : marche
  comme un client, mais meurt en zombie vert), `Anim_Zombie` (non utilisé), `Anim_Seller` (attente seulement).
  Champ `animations` de chaque type de client.
- Images temporaires `Art/Characters/Anim/<perso>_idle_0..1`, `_walk_0..3`, `_death_0..3`
  (`DetailedPlaceholderArt.RedrawCharacterAnimations()`). Mort = effondrement sur place (la toile fait 32 px de large).
  Pour mettre les siennes : écraser les PNG (même nom), ou changer le nombre d'images dans l'asset d'animation.

Histoire (2026-11-11, proposée par Claude — à valider / réécrire par l'auteur)
- **Écran d'histoire** (`Interface/StoryScreen`, objet `UI/StoryScreen`) : pages (`Campaign/StoryPage` : texte +
  illustration facultative), texte lettre par lettre, Continuer / Passer, horloge arrêtée. Montré au matin
  (`GameController.StoryForToday`) : `Campaign.introPages` au premier jour de la partie, puis
  `SeasonDefinition.storyPages` au premier jour de chaque mois (une fois, `RunState.storyMonthShown` ; pas en boucle
  en mode infini). `Campaign.endingPages` après la victoire, avant l'écran de fin. Textes `storyContinue`/`storySkip`.
- Trame : l'oncle **Armand** a disparu et t'a laissé la boutique + une lettre (porte fermée après 20 h, regarder les
  clients dans les yeux, toujours payer le loyer). Bail au nom de **M. Vautrin, le Propriétaire**. Mois 1 : le
  Collecteur vient pour la dette de la boutique. 2 : lettres d'Armand — chaque objet maudit est un paiement, la
  boutique se nourrit. 3 : « Givre & Fils », boutique rivale de nuit. 4 : l'écharpe d'Armand dans la neige (et autour
  du cou de la Chose en forme finale). 5 : la boutique pousse des racines, elle te reconnaît. 6 : lettre de fin de bail
  de Vautrin (le preneur se remet lui-même au propriétaire). Fin : le contrat brûle, Armand est libéré, tu restes
  (→ mode infini). Victoire : « LE BAIL EST ROMPU ». Les `introText` courts des mois ont été vidés (remplacés par les pages).
- Bustes de clients enrichis : chaque buste a sa variante (`BustDetails` : gilet, écharpe, capuche, collier, cravate ;
  taches de rousseur, rides, barbe naissante, joues, grain de beauté ; bouche), yeux toujours intacts.

Nouvelles mécaniques (questions/réponses du 2026-11-11, avant le test de l'auteur)
- **Campagne en mois de 14 jours** (`Economy.daysPerMonth` = 14 → 84 jours ; boss jours 7 et 14, forme finale le 14).
- **Améliorations de boutique** (`Upgrades/ShopUpgradeDefinition`, `Data/Upgrades/`, liste `GameConfig.shopUpgrades`,
  achetées la nuit dans l'**Atelier** `Interface/NightWorkshopPanel`, colonne de droite de l'écran de nuit ;
  `RunState.upgradeIds`) : Détecteur de porte (bip + message quand une entité entre, 250 €), Caméra (œil rouge
  `UI/camera_mark.png` au-dessus d'une entité, 40 %, 350 €), Outils d'expert (l'examen révèle l'état réel, 60 %,
  300 €), Comptoir blindé (−25 % de dégâts, 450 €). Dégâts du vendeur via `GameController.Hurt` (réduction + événement
  `Hurted`). Règles pures : `Upgrades/UpgradeRules`.
- **Arme** : 3 paliers (`WeaponUpgrade.label`, `magazineBonus`, `bossStrikeBonusPercent`) ; `ShopServices.MagazineSize`,
  `BossStrikeMultiplier`.
- **Réparation** la nuit (Atelier) : `ItemConditionDefinition.repairedCondition` + `repairCostPercent` (Abîmé →
  Authentique, 30 % de la cote ; le coût s'ajoute au prix payé).
- **Marché** (`Config/Market.asset`, `Trading/MarketRules`) : tendances tous les 7 jours (2 objets en vogue +25 %
  prix et ×2 demande, 2 boudés −20 % et ×0,4), tirées le matin avant la sauvegarde, annoncées ; la « cote du jour »
  sert à la négociation et à l'affichage. **Commandes** : un acheteur en rupture passe commande (40 %), revient
  2–4 jours plus tard (prix promis +20 %) ; honorée = réputation +2, manquée = −3. `RunState.orders`, rappel la nuit.
- **Objets mimics** : état `Condition_LivingMimic` (4 % de chaque objet apporté, indices `Clue_MimicEye` à la loupe,
  `Clue_MimicTeeth` sous UV) : si on l'achète, il attaque (QTE avec les réglages du type mimic, 25 PV, prime 40 € si
  terrassé) au lieu d'entrer en stock ; le client, innocent, repart. `CombatController.StartCombat(..., affectsAttacker:false)`.
- **4 clients réguliers** (`Customers/RegularCustomerDefinition`, `Data/Regulars/`, `GameConfig.regulars`, bustes
  `Portraits/bust_regular_*.png`) : visites à jours fixes (réplique `{0}` objet / `{1}` prix, remerciements, objet,
  état, et « devenu » zombie/mimic). Mme Lenoir (veuve, finit mimic J55), Théo (bricoleur, fin heureuse J66),
  M. Garnier (antiquaire ami d'Armand, finit zombie J60), Lucie (journaliste, finit mimic J68). Abattu innocent →
  `RunState.deadRegularIds`, ne revient plus.
- **Effets** (`Visuals/ScreenEffects` sur `Systems`, images `TopUI/ShotFlash` et `TopUI/Fade`) : secousse quand on est
  blessé ou qu'on tire, flash blanc du tir, fondu au début de chaque journée. **Curseur** : `Assets/Cursor/cursor.png`
  (PlayerSettings.defaultCursor).
- **Revolver en vue vendeur** (`CounterView/Revolver`, `Visuals/RevolverView`, images `Art/Views/Revolver/`) : repos,
  tir (flamme, recul, fumée), rechargement ; le vendeur en boutique sursaute (`hurtFrames`) et lève son arme
  (`shootFrames`) — `CharacterAnimator.PlayHurt/PlayShoot`. Événement `Gun.Fired`.
- **Silhouettes des boss en boutique** (`Characters/boss_*_shop.png`, `BossDefinition.shopSprite`) et **images
  d'examen** 128×128 des 13 objets (`Art/Items/Examine/`, `ItemDefinition.examineSprite`) ; les calques d'indices sont
  agrandis ×4 sur une image d'examen dédiée. Dessins : `DetailedPlaceholderArt.RedrawPolishArt()` et suivants.

Retours de l'auteur, 4e série (2026-11-11)
- **Police VT323** (Google Fonts, OFL, `Assets/Fonts/VT323-OFL.txt`) à la place de Pixelify Sans (le 1 ressemblait à
  un 7) : `VT323 SDF.asset`, tailles ×1,25, police par défaut de TMP ; `UiBuilder.Text` multiplie aussi par 1,25.
- **Fouille (mini-jeu)** à la loupe et à la lampe UV (`ExaminationToolDefinition.searchGame`, durée, rayon, temps de
  maintien, image `UI/lens_*.png`) : `Views/ExamineSearch` (sur `CounterView`, image `SearchLens`) ; un indice
  n'apparaît que s'il reste sous l'outil ; zones des indices (`ClueDefinition.hotspot/hotspotRadius`) calculées par
  le menu `Cursed Commerce > Calculer les zones des indices`. L'œil nu montre ses indices tout de suite.
- **Outils à débloquer** : améliorations `UnlockTool` (Loupe dès le jour 15 = mois 2, 200 € ; Lampe UV dès le jour 29
  = mois 3, 300 €). Boutons grisés avec cadenas (`UI/icon_lock.png`) et infobulle ; prêtés pendant le tutoriel.
- **Infobulles** : `Interface/HoverTooltip` + bulle commune `Interface/TooltipView` (`TopUI/Tooltip`) ; textes des
  icônes du HUD dans `GameTexts` (`tip*`).
- **Mimics plus discrets** (`CustomerTypeDefinition`) : `tellRevealSeconds` (indices qui apparaissent un par un au
  comptoir ; aussi pour clients normaux et zombies, pour ne pas trahir le type), `erraticMoodJump` (humeur qui fait
  des bonds), `wallShadow` (`Views/mimic_shadow.png`, ombre griffue sur le mur, `CounterView/WallShadow`, plus nette
  pendant l'examen) ; indices de boutique du mimic réduits (20 / 10 / 20 %).
- **Boutique détaillée** (`ShopView/Decor`, sprites `Art/Props/*`) : 3 rayons muraux, horloge comtoise, plantes,
  vitrine, table de présentation, bibliothèque, porte-parapluies, tonneaux, caisses dans l'arrière-boutique, tapis,
  tableaux et affiche au mur.
- **Économie** : départ 350 €, loyer 300 €/semaine +150 € par mois, **charges chaque soir** 15 € +5 € par mois
  (`Economy.dailyCharges`, ligne dans le bilan), prix grossiste = 60 % de la cote (au lieu de 55 %), soin 30 €,
  innocent abattu −200 €, améliorations 200–500 €, arme 150 / 350 / 600 €. À ajuster après le test de l'auteur.

Créatures, améliorations et histoire (choix de l'auteur, 2026-11-11)
- **Nouvelles créatures** (`Data/Customers/`, champs génériques de `CustomerTypeDefinition` : `isEntity`,
  `noShadowInShop`, `noReflection`, `ghostly`, `immuneToBullets`, `vanishingPayment`, `friendsNextDayIfServed`,
  `transformInto`/`transformSeconds`, `screamAfterSeconds`, `coldPresence`, photo, bestiaire). Part des arrivées :
  `Traffic.extraEntities` (type, premier jour, % début → fin) + `doubleCustomer`.
  - **Vampire** (dès J15) : riche, pas d'ombre ni de reflet, teint cadavérique ; le servir = 2 vampires le lendemain
    (`RunState.vampireGuestsTomorrow`) ; 2 PV, refus = 50 % d'attaque.
  - **Parasité** (dès J8) : client infecté (veines, sueur, arrêts) qui devient zombie après 70 s dans la boutique.
  - **Double** (dès J18, 15 %/jour) : copie nom et visage d'un régulier déjà venu qui n'est pas attendu ce jour-là
    (œil d'une autre couleur) ; attaque à la vente.
  - **Fantôme** (dès J22) : translucide, haleine glacée, balles inutiles ; paie en pièces anciennes qui tombent en
    poussière la nuit (`RunState.vanishingCoins`). Il suffit de le renvoyer.
  - **Hurleur** (dès J12) : bouche trop grande ; au bout de 14 s au comptoir il hurle, tous les clients humains fuient.
- **Interrupteur** (amélioration, J4, 300 €) : bouton en vue boutique, 1 fois par jour, 10 s de noir (image
  `UI/LightsOutDarkness`) où seuls les yeux rouges des entités s'affichent (`Visuals/LightsOutController`).
- **Polaroid** (J6, 250 €, 3 pellicules ; paquets à l'atelier) : bouton PHOTO au comptoir, la photo se développe en 5 s
  (`Visuals/PolaroidController`, cadre `CounterPanel/PhotoFrame`) : visage ordinaire, vraie forme
  (`photoTrueForm`, `Art/Views/Photo/`), personne (pas de reflet) ou « ? » flou (12 %). Le client réagit (humeur,
  attaque possible).
- **Thermomètre** (J29, 200 €) : température du mois (`SeasonDefinition.temperature`) moins le froid de l'entité.
  Chat / chien de la boutique : reporté (l'auteur veut le voir plus tard dans la partie).
- **Carnet** : remplacé par le **Registre** (voir « Retours de l'auteur, 8e série »).
- Le **Colporteur** est insensible aux balles (correctif du 2026-11-16 : on pouvait l'abattre sans pénalité).
  Une créature insensible vaincue en combat s'enfuit (`CombatController.Finish`).
- **8 lettres d'Armand** (`Data/Letters/`, `LetterDefinition`) : 5 % de chance dans un objet racheté, ou vendues par le
  **Colporteur** (créature pacifique, J4 puis tous les 6 jours, objet `Item_SealedLetter` marqué `isStoryLetter`).
- **Maître Ferrand**, huissier de Vautrin (`Regular_Ferrand`, visites `noTrade` les jours de loyer, répliques de plus en
  plus inquiétantes).
- **Givre & Fils** (dès J29) : à l'atelier, rachat de tous les objets maudits à 70 % de la cote
  (`RunState.soldToRival`).
- **Fins multiples** (`Data/Endings/`, `EndingDefinition`, essayées dans l'ordre) : « LE NOUVEAU PROPRIÉTAIRE »
  (≥ 6 objets vendus à Givre), « ARMAND EST LIBRE » (≥ 6 lettres, 0 vente à Givre, ≤ 2 innocents abattus),
  « LE BAIL EST ROMPU » (sinon). `RunState.innocentsKilled`.

Rééquilibrage général (2026-11-11) — **PRIORITAIRE sur les chiffres des sections précédentes**
- **3 difficultés** (`Data/Difficulty/`, champs de `DifficultyProfile` appliqués par le code) :
  Facile (argent ×1,5, loyer ×0,75, créatures ×0,7 et +3 jours, indices ×0,6 du temps, dégâts ×0,6, QTE ×1,4,
  boss ×0,75), Normal (×1, pas de faux indices), Difficile (argent ×0,8, loyer ×1,2, créatures ×1,3 et −2 jours,
  indices ×1,3, dégâts ×1,3, QTE ×0,8, boss ×1,25, 25 % de faux indices). Loyer arrondi à 5 €.
- **Calendrier d'introduction** (Normal ; décalé selon la difficulté), chaque nouveauté annoncée le matin par une
  rumeur (`introMessage`) ou « Nouveau à l'atelier ce soir » :
  J1 tutoriel · J2 mimics · J3 détecteur · J4 zombies, livraison mystère · J6 commandes, Colporteur · J7 1er boss ·
  J8 interrupteur · J10 parasité, police · J12 Polaroid · J15 hurleur, loupe, tendances du marché, panne de courant ·
  J18 vampire · J20 comptoir blindé · J22 Double, caméra, nuit sanglante · J25 outils d'expert · J29 fantôme,
  lampe UV, Givre & Fils · J36 thermomètre. (`Traffic.zombieFromDay/mimicFromDay`, `extraEntities[].fromDay`,
  `Market.trendsFromDay/ordersFromDay`, `minDay` des événements et des améliorations.)
- **Économie** (Normal) : départ 400 €, loyer 250 €/semaine +100 €/mois, charges 10 €/soir +5 €/mois, soin 25 € (25 PV),
  balles 25 € les 6 ; 10 → 18 clients/jour ; zombies 6 → 15 %, mimics 6 → 12 %.
- Dégâts adoucis : mimic 30 (vente) / 12 (discussion) / 18 (refus) ; zombie 20 / 12 / 15 ; premier boss 60 PV.

Contre la répétition, le « grind » et l'économie illisible (retours joueurs, points 1 à 3, 2026-11-11)
- **Objectifs du jour** (`Campaign/DailyObjectiveDefinition`, `Data/Objectives/`, liste `Campaign.objectives`, 80 % des
  jours) : vendre N objets, racheter, contenter des clients, gagner N € (vérifié le soir avant charges et loyer),
  aucun innocent abattu, abattre une créature, fouiller (dès J15, loupe), photographier (dès J12, Polaroid).
  Tiré le matin avant la sauvegarde (`RunState.objectiveId/Day/Progress/Done`), annoncé, affiché sous le HUD
  (`HUD/ObjectiveText`), récompense immédiate (€ + réputation). `CampaignDirector.Progress(kind)`.
- **Avance rapide** (`Visuals/FastForwardController`, bouton `UI/FastForwardButton` en bas à gauche, touche F, ×2,5) :
  seulement en vue boutique pendant l'ouverture ; coupée au comptoir, en combat, à la fermeture ; la pause reste prioritaire.
- **Économie lisible** : au comptoir, chaque vente / rachat / refus / renvoi explique ses effets (« Confiance +2 (prix
  juste) · Réputation +1 (client content) ») ; refus et contre-offres indiquent l'écart en % (`Negotiation.LastGapPercent`) ;
  variations flottantes (+12 €, −1…) sous l'argent, la confiance et la réputation du HUD ; message quand un client part
  lassé d'attendre ; bilan du soir avec confiance et réputation du matin → du soir.
- Événements un peu plus fréquents (livraison 8 %, police 7 %, panne 6 %, nuit sanglante 4 % ≈ 1 jour sur 4).

Retours de l'auteur, 5e série (2026-11-11, après le premier test) — **PRIORITAIRE sur les sections précédentes**
- **Rythme** : 1 heure de jeu = **30 s réelles** (`DaySchedule`) ; l'avance rapide est désactivée (objet et bouton
  masqués, code conservé) ; clients plus rapides (vitesse 4, flânerie 2–5 s).
- Caisses et tonneau de l'arrière-boutique replacés à l'intérieur de la pièce (plus à travers le mur).
- **Lisibilité** : matériau `Fonts/VT323 SDF Outline.mat` (contour sombre + ombre) sur les messages et l'objectif du
  HUD ; boutons de service plus hauts (32 px) avec texte auto-ajusté ; panneau central 210 px.
- **Panier (pause et nuit)** : `Interface/NightCart` (pur, testé) + `ServiceScreen.AddToCart`. Munitions, soins,
  arme, grossiste, améliorations, pellicules et réparations vont dans le panier (limites : une amélioration / une
  arme, soins ≤ PV manquants, réparations ≤ quantité) ; chaque ligne a un bouton « x » ; « Total -X € — Argent :
  A € > B € » ; le bouton « Payer X € — Dormir… » paie tout puis continue. Givre & Fils reste une vente immédiate
  (vide le panier). Textes `cart*` dans `GameTexts`.
- **Améliorations verrouillées visibles** à l'atelier : cadenas (`UI/icon_lock.png`, enfant `Lock` de la ligne) +
  « dès la semaine N (mois M) » (`upgradeLockedFormat`).
- **Combat façon Undertale** (remplace les cibles à cliquer) : `QtePanel` = fond noir plein écran, la créature au
  centre (sa **vraie forme** `photoTrueForm`, sinon son buste), boîte blanche en bas avec une **barre de timing**
  (`Combat/TimingBar`, pur, testé) : un curseur va et vient, Espace / Entrée / clic pour l'arrêter dans la zone verte.
  Réglages `Config/Qte` : `barSweepSeconds` 1,3, `barSpeedupPerStep` 0,82, `zoneWidthPercent` 26,
  `zoneShrinkPerStep` 0,8, `minZoneWidthPercent` 8 ; la difficulté multiplie la durée d'aller (`qteTimeMultiplier`).
  Secousse de la créature quand elle est touchée, rougeur quand on est blessé, PV affichés.
- **Corps assortis aux bustes** : `Visuals/CharacterLook` (`Data/Looks/Look_*`, `Create > Cursed Commerce > Apparence de
  personnage`) = buste + animations 32×64 (`Data/Looks/Anim_*`, images `Art/Characters/Looks/`) + regard fixe.
  Liste `GameConfig.characterLooks` (16 : 10 clients, 4 réguliers, huissier, colporteur). Un client prend le corps
  du buste qu'il reçoit (le Double prend celui du régulier copié). `CharacterAnimator.Body` remplace attente / marche
  / mort ; `CustomerTypeDefinition.deathFromBustLook` = faux pour le zombie (il meurt en zombie). Dessins :
  `DetailedPlaceholderArt.RedrawLooks()` (écrase les PNG : ne plus le lancer après les dessins de l'auteur).
  Nouveau buste dessiné → créer un `Look_` avec ses images et l'ajouter à `GameConfig.characterLooks`.

Retours de l'auteur, 6e série (2026-11-11)
- **Écran de pause / nuit refait** (`Interface/ServiceScreen`, cartes construites par `Interface/NightShopOffers`) :
  fond opaque décoré `Art/UI/Shop/night_background.png` (étagère garnie en haut, comptoir en bas, piliers, équerres
  de laiton, clé, lanterne, sac, sablier dans les coins) ; à gauche (≈ 65 %) la boutique en **onglets** Services /
  Grossiste / Atelier (midi : Services seulement) sous forme de **cartes avec icône** (2 par ligne, largeur adaptée) ;
  à droite (≈ 35 %) le **panier** (icône, nom, prix, « x »), total, « Argent : A € » B € », bouton Payer… Cadres 9-slice
  `Shop/panel.png` (bord 10), `card.png` (6), `button.png` / `tab.png` (4, teintés) affichés au pixel près
  (`pixelsPerUnitMultiplier` 6,25). Icônes : `Shop/icon_*` (services) et `Shop/upg_*`, champ
  `ShopUpgradeDefinition.icon`, icônes des services réglables sur `ServiceScreen.icons`. Dessins :
  `DetailedPlaceholderArt.RedrawNightShopArt()`. `WholesalerPanel` et `NightWorkshopPanel` supprimés.
- Plus de boutique en transparence derrière les écrans : bilan du soir et menu pause sur le fond de nuit opaque,
  écran de fin en noir, combat en noir. L'objectif du HUD passe sous les écrans pleins.
- VT323 n'a pas de « → » : utiliser « » » dans les textes.
- **Tutoriel** : si le joueur va plus vite (ex. conclut la vente avant d'EXAMINER), le visiteur part et l'étape ne
  pouvait plus se terminer → `TutorialDirector.SkipPastVisitor` saute à l'étape qui attendait son départ et affiche
  `GameTexts.tutorialSkippedAhead`.
- Build : **Windows seulement** pour l'instant (Linux retiré à la demande de l'auteur).

Retours de l'auteur, 7e série (2026-11-11)
- **Textes lisibles** : `Interface/TextPlate` (fond sombre bordé de laiton, ajusté au texte) derrière les messages
  (`UI/MessagePlate`) et l'objectif (`UI/ObjectivePlate`), police VT323 sans contour. En vue vendeur, les messages se
  décalent à droite des commandes (`HudView.counterMessageShift`) et l'objectif est masqué ; pendant la bulle du
  tutoriel, messages décalés sous la bulle (`TutorialDirector.messageOffset`) et objectif masqué.
- **Bulle du tutoriel** : bloc encadré (cadre `Shop/panel`) en haut à droite, étiquette « TUTORIEL ».
- **Menu pause** : cadres et boutons du style boutique ; plus de bulle d'aide vide (`TooltipView`).
- **Accueil** : texte vert néon (`Fonts/VT323 SDF Neon.mat`), panneaux à droite (la vitrine reste visible), logo
  seulement sur le panneau principal. Boutons « Charger une sauvegarde » / « Nouvelle partie » → panneau des
  emplacements : on clique un emplacement (cadre vert + petit zoom, `MainMenuController.selectedScale`) puis
  « Charger » ou « Commencer ici » (→ difficulté). Cases à cocher dessinées (`UI/checkbox.png`, `checkbox_mark.png`).
  Créature de la vitrine séparée du fond : `UI/menu_creature.png` (+ `_blink`), animée par `Visuals/UiIdleWiggle`
  (balancement de 2 px, respiration, clignement), masquée par le cadre de la vitrine. Difficultés : boutons de même
  taille, descriptions sur fond noir.
- **Vue vendeur** : revolver tenu à droite (retourné), boîte de dialogue raccourcie pour lui laisser la place ; objet
  sur le comptoir ×2 ; colonne de commandes en cadre bois : PARLER/EXAMINER, TIRER + PHOTO côte à côte, **fiche de
  l'objet** (grande icône + infos, elle prend la place libre), négociation, Retour en bas.
- **Clignement des yeux** : `CharacterLook.blinkSprite` (calques `Art/Portraits/Blink/*_blink.png`, paupières couleur
  peau, dessinés par `RedrawLooks`) ; `CounterViewPresenter` les affiche de temps en temps (parfois deux fois). Les
  indices (yeux jaunes…) restent au-dessus : un mimic ne ferme pas les yeux.
- **Marche** : ligne droite à vitesse constante (l'essai accélération / virages arrondis « glissait », retiré à la
  demande de l'auteur) ; seule la vitesse varie d'un client à l'autre (`walkSpeedVariation`).
- Négociation : boutons −10/−1/+1/+10 étroits (28 px), le prix prend la place libre.
- Messages temporaires placés sous l'objectif du jour quand il est affiché (`HudView.PlaceMessage`).
- Lumière : `CampaignDirector.baseLightIntensity` (1,3) ; la panne de courant la multiplie (0,45).
- Piège : `sed` sur `GameTexts.asset` avec `\xBB` écrit un octet brut et casse le YAML → éditer en Python (octets).

Retours de l'auteur, 8e série (2026-11-12)
- Plus d'annonce « Objectif du jour : … » le matin : l'objectif n'est affiché que dans son cadre (et le registre).
- **Registre** (remplace le carnet `JournalPanel`) : `Interface/LedgerBook` (objet `UI/Ledger`), livre ouvert à deux pages
  (`Art/UI/Ledger/book.png` 528×320, onglets `tab.png`), ouvert par la touche **J** ou en cliquant la **feuille du
  comptoir** (`ShopView/.../LedgerSheet`, `Views/LedgerProp` : survol éclairé + infobulle, `Art/Props/ledger_sheet.png`).
  Onglets : **Journées** (une page par jour : événement, objectif réussi / manqué / en cours, ventes, rachats, primes,
  amendes, créatures, innocents, clients perdus, loyer + charges, confiance et réputation, bilan net ; la journée en
  cours est « en direct »), **Clients** (une page par client : ordinaires, habitués, créatures, boss ; les inconnus
  sont des silhouettes « ??? »), **Bilan** (totaux de la partie, meilleure journée, objectifs, lettres, chasse par
  créature), **Lettres** (lettres d'Armand, scellées tant qu'elles ne sont pas trouvées). Le jeu continue pendant la
  lecture ; un combat referme le livre. Textes `ledger*` dans `GameTexts` ; `BossDefinition.ledgerText` (vide = sa
  dernière réplique).
- Données sauvegardées : `RunState.history` (`DayRecord`, écrit chaque soir par `GameController.BuildDayRecord`),
  `killCounts` et `regularVisits` (`IdCount`). Les parties commencées avant n'ont pas l'historique des jours passés :
  le registre affiche quand même une page par jour (texte `ledgerMissingDay`), du jour 1 au jour en cours.
- `Editor/LedgerSceneBuilder.Build()` remonte le livre et la feuille dans la scène (utilisé par Claude via MCP).

Passe sur les textes (2026-11-16)
- Textes à cadre fixe et contenu variable : retour à la ligne + taille auto (max = taille d'origine, min ≈ 60 %) +
  « … » ; les textes dans des groupes de mise en page agrandissent leur cadre. Un nouveau texte variable doit suivre
  la même règle. `Interface/MoneyText.CleanSignedZeroes` : « -0 € » » « 0 € » (bilan, registre).
- Liste de ce qu'il reste à faire : `RESTE_A_FAIRE.md` (à la racine du projet), tenue à jour.
- Pistes d'amélioration tirées des critiques de jeux proches (2026-11-22) : `AMELIORATIONS.md` (rythme, calendrier
  « une nouveauté par jour », tutoriel court + bulles de première rencontre, rumeur du jour, menu, UI). En attente
  des choix de l'auteur.

Campagne de 12 mois, histoire et conseils (2026-11-22) — **PRIORITAIRE sur les chiffres et le calendrier précédents**
- **Lore complet dans `LORE.md`** (personnages, 8 retournements, 12 lettres, 3 fins, calendrier) : à relire avant
  d'écrire un texte d'histoire. Les textes eux-mêmes sont dans les assets.
- **12 mois de 20 jours** (semaines de 5 jours, 240 jours, ≈ 28 h) : `Economy.daysPerMonth` 20, `rentIntervalDays` 5
  (loyer chaque fin de semaine, 180 € +30 €/mois, charges +3 €/mois). Mois `Data/Seasons/Season_01_September` …
  `Season_12_August` (décors réutilisés : 6 jeux de tuiles). `ShopServices.WeekInMonth` (semaine = loyer).
- **Boss** : `BossFight.bossEveryDays` 10 → 2 par mois (J10, J20 = forme finale) ; 5 donnerait un boss par semaine.
  12 boss `Data/Bosses/Boss_01..12_*` ; nouveaux : L'Horloger, Celle du Miroir, Le Roi des Rats, L'Huissier (Ferrand),
  Le Forain, Celui que tu deviens (dessins temporaires `DrawNewBossArtIfMissing`, qui n'écrase rien). PV 60 → 120.
- **Calendrier** : une nouveauté par jour au plus, jamais un jour de boss (tableau dans `LORE.md`). Un événement est
  **forcé à son `minDay`** ; aucun événement aléatoire un jour de boss ou de nouveauté (`CampaignDirector.IsBossDay /
  IsNoveltyDay`). Le premier jour d'une créature, une **visite de démonstration** arrive avec tous ses indices et
  n'attaque pas pendant la discussion (`CustomerTypeDefinition.introVisitOnFirstDay / introVisitHour`).
- **Tutoriel court** (9 étapes : achat, rachat d'une radio abîmée à l'œil nu, conclusion). Plus de loupe ni de mimic,
  et le tutoriel ne prête plus d'outils.
- **Conseils de première rencontre** dans la bulle du tutoriel (étiquette « CONSEIL », horloge arrêtée, une fois par
  partie, `RunState.seenHintIds`) : `CustomerTypeDefinition.firstEncounterHint` (au comptoir),
  `ShopUpgradeDefinition.firstUseHint`, `DayEventDefinition.firstTimeHint`, `GameTexts.bossFirstHint / rentFirstHint`.
  Case « Conseils » dans les paramètres (`GameSettings.ShowHints`) ; bouton « Plus de conseils » dans la bulle.
- Habitués replanifiés sur 240 jours (Lenoir, Théo, Garnier, Lucie, Ferrand tous les 20 jours jusqu'à J160) ;
  la fausse Lucie (J108) est un Double. Fin « ARMAND EST LIBRE » : 9 lettres sur 12.
- Prochaine étape conseillée : rumeur du jour et bestiaire dans le registre (`AMELIORATIONS.md`).

Rumeur du jour, bestiaire et aide (2026-12-04, AMELIORATIONS 1.3 et 2.4)
- **Rumeurs** (`Campaign/DailyRumorDefinition`, `Data/Rumors/Rumor_*`, `Create > Cursed Commerce > Rumeur du jour`,
  liste `Campaign.rumors`) : une règle temporaire annoncée le matin, **variante des règles existantes** (effets
  facultatifs : indice de visage masqué, éventuellement pour une seule créature ; objet qui arrive souvent dans un
  état imposé — « fausses GameBoy » ; plafond de prix avec amende ; % d'entités en plus / en moins, pour toutes ou une
  créature ; multiplicateur de clients ; humeur perdue par seconde ; multiplicateur de primes). Tirée au matin avant la
  sauvegarde (`RunState.rumorId/rumorDay`), **dès `Campaign.rumorsFromDay` (11)**, `rumorChancePercent` 40 %, seulement
  un jour sans boss, nouveauté ni événement, jamais deux jours de suite la même ; `requiresCreature` = seulement si la
  créature est déjà apparue. Notée sur la page du jour du registre (`DayRecord.rumorName/rumorText`), conseil
  `GameTexts.rumorFirstHint` la première fois. 11 exemples (froid sec, fausses GameBoy, faux bijoux, contrôle des prix,
  lampadaires, jour de marché, pluie, primes +50 %, regards baissés, brume, bal masqué).
- **Bestiaire** (onglet Clients du registre) : chaque créature identifiée affiche sa description, ses **indices
  confirmés** (seulement ceux vus au comptoir sur une créature abattue ou photographiée : `RunState.confirmedTells`,
  `Customer.SeenTells`), son **danger** et **que faire** (`CustomerTypeDefinition.bestiaryDanger/bestiaryHowTo`).
  Texte d'un indice : `TellDefinition.bestiaryNote` (vide = son nom). Les descriptions ne listent plus les indices.
- **Onglet Aide** du registre (5e onglet ; s'il manque dans la scène, `LedgerBook` copie le dernier onglet et resserre
  les onglets avant « Fermer ») : page
  « Aujourd'hui » (loyer à venir, charges, confiance, réputation) + pages `GameTexts.ledgerHelpPages` (Négocier,
  Confiance, Réputation, Loyer et charges, Créatures, Rumeurs), modifiables dans l'Inspector.
- `CombatRules.PickArrivalType` accepte un bonus par créature (jamais sous 0 %).

Ordre de travail convenu le 2026-11-11 : **A** règles (fait) → **B** interface (menu pause, police pixel, icônes HUD,
5 sauvegardes, QTE à cibles) → **C** structure (campagne 6 mois / saisons / mode infini, événements) →
**D** boss hebdomadaires + combat Undertale → **E** build Windows. L'histoire et les boss demandent l'avis de l'auteur.

Interface
- **Menu pause (Échap)**, **police pixel libre de droits avec accents** (à choisir par Claude),
  **icônes dans le HUD**, **5 emplacements de sauvegarde**.
- Jeu **uniquement en français**. **Pas de publication prévue** ; faire un **build Windows** (Linux plus tard).

Contenu et art
- L'auteur dessinera **10 bustes ou plus** (256×256) ; chacun peut servir de zombie / mimic.
  Claude pourra faire des sprites temporaires plus élaborés si utile.
- Animations prévues pour les personnages 32×64 : **marche, attente/respiration, mort**.
- Idées « après avancement » retenues : **arrière-boutique ouverte** (stock, cachette, livraisons) et
  **améliorations de la boutique** (caméra, détecteur, meilleure lampe UV…). Marché en ligne et garde : non prioritaires.

## Décisions en attente
- Structure d'`ItemDefinition` : implémentée selon la proposition du 2026-11-10 (l'auteur a lancé l'étape 2
  sans objection) ; effet de malédiction porté par l'état « Maudit ». À confirmer à l'usage.
- Les clients vendeurs normaux n'apportent jamais d'objet maudit (0 %) : ce seront les mimics (étape 3).
- (Tranché) Bustes en 256×256 affichés ×1 : voir la feuille de route, point 6.
- Plan du prototype validé le 2026-11-10 ; étape 0 terminée.
