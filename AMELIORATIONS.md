# The Cursed Commerce — pistes d'amélioration (2026-11-22)

Basé sur l'état actuel du jeu et sur les critiques de jeux proches. Les sources sont en bas du document.

Légende : ⭐ priorité haute · 🔧 effort (S = quelques heures, M = une session, L = plusieurs sessions) ·
🎨 travail de l'auteur

---

## 0. Ce que disent les critiques, en une page

| Jeu | Ce qui plaît | Ce qui est reproché |
|---|---|---|
| *That's not my Neighbor* | Concept, paranoïa, fins multiples, pas de chrono | **Répétitif vite**, contenu peu varié, **règles mal expliquées**, différences visuelles **trop minuscules** (frustrant) |
| *No, I'm not a Human* | Ambiance, paranoïa | **Rythme**, répétition, dialogues trop longs, « excellente démo, ne transforme pas l'essai » |
| *HELLMART* | Mélange magasin + horreur, fins multiples, peur imprévisible | **Tutoriel trop long**, tâches de jour lentes, **horreur sans escalade**, peu de rejouabilité, mode infini promis absent, plantages |
| *Retail Hell* | Bien noté | Ouverture lente : **pavé d'histoire au début** |
| *Papers, Please* | Une **règle nouvelle par jour** (bulletin), difficulté qui reste « un pas devant le joueur », **choix moraux qui tirent dans des sens opposés** (argent / compassion / survie) | — |
| *Recettear*, *Moonlighter* | Le début du commerce est très amusant | Fin de partie **monotone** ; la fixation des prix devient « régler des menus » sans réflexion |
| *Potionomics* | **Négociation en cartes**, plusieurs stratégies possibles | Courbe d'apprentissage raide, stress du délai |
| *FNAF* (1 vs suites) | Chaque nuit monte d'un cran, une menace nouvelle à la fois | Les suites **empilent trop de systèmes** et deviennent moins effrayantes |
| *Strange Antiquities* | Ambiance, déduction | Structure trop semblable d'un jour à l'autre |

**Ce qu'on en retient pour nous**
1. Le danger n°1 n'est pas le manque de contenu (on en a beaucoup) : c'est la **routine**. L'autre danger est **trop
   de systèmes d'un coup**, comme les suites de FNAF.
2. Chaque jour doit avoir **une** petite chose qui le distingue, mais **jamais trois nouveautés le même jour**.
3. Le joueur doit **comprendre pourquoi** il a perdu ou gagné, et les indices doivent être **nets**, pas des
   jeux des 7 erreurs.

---

## 1. Rythme et répétition (le plus important)

### ⭐ 1.1 La campagne est longue pour son contenu — 🔧 S (réglage) à M
- Aujourd'hui : 6 mois × 14 jours = **84 jours**, soit environ 6–7 min par jour, donc **9 à 10 heures**.
- Les nouveautés s'arrêtent au **jour 36**. Ensuite, **48 jours** n'apportent que des boss et des pages d'histoire.
- On reproduit exactement le reproche fait à Recettear et Moonlighter : une fin de partie monotone.
- **Option A (recommandée)** : mois de **7 jours** (42 jours, environ 5 h) avec un boss par mois en fin de mois.
  Le mode infini sert à ceux qui veulent plus.
- **Option B** : garder 84 jours et **étaler les nouveautés jusqu'au jour 80**, au rythme d'environ une par
  semaine (voir 1.2 et la section 3).
- Ce n'est qu'un réglage (`Economy.daysPerMonth`, `BossFight.bossEveryDays`) plus le recalage du calendrier.

### ⭐ 1.2 Une seule nouveauté à la fois — 🔧 S
Le calendrier actuel empile plusieurs nouveautés certains jours :
- **J4** : zombies et livraison mystère ;
- **J15** : Hurleur, loupe, tendances du marché et panne de courant (**4 nouveautés**) ;
- **J22** : Double, caméra et nuit sanglante ;
- **J29** : Fantôme, lampe UV et Givre & Fils.

Règle à suivre, comme Lucas Pope dans *Papers, Please* :
- **une nouveauté par jour au plus** ;
- **aucune nouveauté le jour d'un boss** ni d'un événement ;
- une créature nouvelle arrive toujours sur un **jour calme**.

On étale en **décalant les `fromDay` / `minDay`** dans les assets, sans code.

### ✅ ⭐ 1.3 La « rumeur du jour » (le bulletin de *Papers, Please*) — 🔧 M
- Chaque matin, une feuille sur le comptoir annonce **une règle temporaire**. Exemples :
  - « Les mimics ne transpirent pas par ce froid. »
  - « Un faux GameBoy circule dans le quartier. »
  - « La police contrôle les prix aujourd'hui (au-dessus de 120 % = amende). »
  - « Les zombies évitent la lumière : ils restent loin de la vitrine. »
- Le jeu change un peu chaque jour **sans nouvelle mécanique** : ce sont des variantes de règles existantes.
  C'est l'outil anti-routine le plus rentable.
- Mise en œuvre : un asset `DailyRumorDefinition` (texte + effet générique : indice retiré ou ajouté, objet
  contrefait du jour, plafond de prix…), tiré comme les événements. Il est noté dans le registre.

### ⭐ 1.4 Des dilemmes, pas seulement des choix évidents — 🔧 M
C'est la grande force de *Papers, Please* : les récompenses tirent dans des sens opposés. Chez nous, la bonne
réponse est presque toujours évidente (abattre l'entité, payer le juste prix). Exemples de clients qui créent un
vrai dilemme :
- une mère sans argent qui veut la boîte à musique pour son enfant malade : la donner coûte de l'argent et
  rapporte de la confiance ;
- un client qui propose le **double du prix** pour un objet **maudit** en sachant ce qu'il est : vendre rapporte
  gros, mais il reviendra changé ;
- l'huissier qui propose de **réduire le loyer** si tu lui livres un habitué ;
- un enfant perdu avec **un seul** indice : innocent ou piège ?

Ce sont des « visites scriptées » : le système des habitués et du tutoriel sait déjà le faire. Il faut les
répartir dans la campagne, environ 1 tous les 3–4 jours. Les choix peuvent nourrir les fins multiples.

### 1.5 Des journées qui ne se ressemblent pas — 🔧 M
- Il manque des **types de journée** : soldes (2× clients), brouillard (vitrine opaque, plus d'entités),
  marché aux puces (que des vendeurs), jour férié (peu de clients, mais des habitués). Ce sont des événements
  avec des réglages déjà existants.
- **Variation dans la journée** : la deuxième moitié de l'après-midi plus dangereuse (la nuit tombe à la
  vitrine, plus d'entités après 18 h), et une montée de tension avant la fermeture.

### 1.6 Une négociation plus riche (c'est notre cœur de jeu, comme pour *Recettear*) — 🔧 M à L
Moonlighter montre ce qu'il faut éviter : un « prix à régler » sans réflexion. Pistes :
- **Le client parle selon son humeur** : « C'est un peu cher… », « Vous vous moquez de moi ? ». Aujourd'hui
  seule la barre le montre ; il faut des répliques par palier.
- **Arguments** (2–3 boutons, à la *Potionomics* en plus simple) :
  - « Pièce rare » : +prix, risque si c'est faux ;
  - « Je vous fais un geste » : −prix, +humeur ;
  - « Montrer le défaut » au client vendeur : −prix demandé.
- **Indices de budget** : un client bien habillé paie plus, un client pressé accepte vite. Ça se lit sur le buste.
- **Échange** : le client propose un objet contre un autre.

### 1.7 Escalade visible de l'horreur — 🔧 M
- *HELLMART* : « l'horreur ne monte pas ». Chez nous, la difficulté monte mais l'**ambiance** reste la même.
- Pistes :
  - la boutique **se dégrade** au fil des mois (taches, racines, objets qui bougent tout seuls, ampoule qui
    grésille) ;
  - les clients normaux **parlent de disparitions** ;
  - des « faux sursauts » rares (une silhouette dans la vitrine, la sonnette qui sonne sans personne).
- C'est surtout de l'art et des événements, peu de code.

---

## 2. Tutoriel : plus court et étalé

État actuel : **12 étapes au jour 1**, horloge arrêtée. On y apprend l'achat, la vente, EXAMINER, la **loupe**, le
**mimic** et TIRER, plus **3 pages d'histoire** avant. Deux problèmes :
- c'est long (le reproche n°1 fait à *HELLMART*) ;
- **on apprend la loupe au jour 1 alors qu'elle n'est débloquée qu'au jour 15** : c'est déroutant.

### ⭐ 2.1 Un tutoriel en 3 temps — 🔧 M
- **Jour 1 (≈ 2 min)** : accueil → vendre un objet → racheter un objet (EXAMINER à l'œil nu) → « Bonne journée ».
  4–5 bulles, puis l'horloge tourne.
- **Première rencontre** de chaque nouveauté : **une bulle courte, une seule fois**, au moment où elle arrive.
  Exemples :
  - premier mimic : « Ce client transpire… et ses yeux ? Méfie-toi. Tu peux TIRER. » ;
  - première loupe achetée : « Clique EXAMINER, puis LOUPE : balaie l'objet. » ;
  - premier boss ;
  - premier objet maudit ;
  - premier soir avec le panier.
- Ce système remplace les annonces actuelles des nouveautés (`introMessage`) et réutilise la bulle du tutoriel.
- **Premier mimic scripté** (J2) aux indices **exagérés**, qui n'attaque pas, pour apprendre en jouant plutôt
  qu'en lisant.

### 2.2 Règles d'écriture des bulles — 🔧 S
- **2 lignes au plus** par bulle.
- **Flèche ou halo** sur le bouton à utiliser, plutôt que de le décrire.
- Un verbe d'action en premier : « Clique PARLER », pas « Pour parler au client, il faut… ».

### 2.3 Options — 🔧 S
- « Passer le tutoriel » existe déjà. Ajouter **« Conseils : oui / non »** dans les paramètres pour les joueurs
  qui recommencent.
- **Histoire d'introduction** : 3 pages, c'est la limite haute (critique de *Retail Hell*). Garder 2 pages courtes
  et laisser le reste aux lettres d'Armand.

### ✅ 2.4 Des règles toujours consultables — 🔧 M
C'est le reproche « règles mal expliquées » de *That's not my Neighbor*.
- Le **registre** reçoit une page **« Bestiaire »** remplie à la **première rencontre** : dessin, indices
  confirmés, danger, comment s'en débarrasser.
- Il reçoit aussi une page **« Aide »** : la négociation, la confiance, la réputation, le loyer.
- Les indices ne s'y écrivent **qu'une fois vus** : le joueur constitue lui-même son guide.

---

## 3. Calendrier proposé (exemple pour une campagne de 42 jours)

Une nouveauté au plus par jour, jamais le jour d'un boss (jours 7, 14, 21, 28, 35, 42).

| Jours | Nouveauté |
|---|---|
| 1 | Tutoriel court (vendre, racheter) |
| 2 | Mimic (rencontre scriptée) |
| 3 | Détecteur à l'atelier |
| 4 | Zombie |
| 5 | Livraison mystère |
| 6 | Colporteur, première lettre |
| 7 | **Boss 1** |
| 8 | Interrupteur |
| 9 | Parasité |
| 10 | Rumeur du jour (commence) |
| 11 | Commandes |
| 12 | Polaroid |
| 13 | Police |
| 14 | **Boss 2** |
| 15 | Loupe |
| 16 | Hurleur |
| 17 | Tendances du marché |
| 18 | Vampire |
| 19 | Panne de courant |
| 20 | Comptoir blindé |
| 21 | **Boss 3** |
| 22 | Double |
| 23 | Caméra |
| 24 | Nuit sanglante |
| 25 | Outils d'expert |
| 26 | Fantôme |
| 27 | Lampe UV |
| 28 | **Boss 4** |
| 29 | Givre & Fils |
| 30 | Thermomètre |
| 31–41 | Nouveaux types de journée, dilemmes, nouvelles créatures si on en ajoute |
| 35, 42 | **Boss 5 et 6** |

---

## 4. Menu d'accueil

Le menu actuel est déjà atmosphérique (vitrine de nuit, créature qui respire, néon). Pistes pour aller plus loin :

### ⭐ 4.1 La vitrine qui vit — 🔧 M
- Les **yeux de la créature suivent la souris**. Elle se cache parfois et réapparaît ailleurs (rare).
- Le **fond change avec la saison** de la dernière partie jouée (feuilles, neige, fleurs) et avec l'avancée de
  l'histoire (racines au mois 5).
- **Clignotement du néon**, pluie ou neige devant la vitrine, sonnette au survol de « Jouer ».

### 4.2 Des boutons dans le décor (menu « diégétique », comme *Inscryption*) — 🔧 M
- Survoler un bouton allume une partie de la vitrine. « Quitter » fait tourner le panneau sur « FERMÉ ».
- Lancer une partie : **la porte s'ouvre**, la clochette sonne, puis fondu vers la boutique.

### 4.3 Plus d'informations utiles — 🔧 S à M
- **« Continuer »** affiche un aperçu : « Jour 12 — Automne — 340 € — Normal », avec une miniature de la saison.
- **Emplacements** : jour, argent, temps de jeu, date ; **confirmation** avant d'écraser.
- **Nouveaux boutons** :
  - **Bestiaire** (créatures déjà rencontrées, toutes parties confondues) ;
  - **Fins découvertes** (silhouettes pour les autres) ;
  - **Succès** ;
  - **Crédits** ;
  - **Version** en petit (v0.1).

### 4.4 Paramètres complets — 🔧 M
- Résolution / fenêtré.
- **Touches reconfigurables** (le nouvel Input System le permet).
- Taille du texte.
- **Secousses et flash désactivables** (épilepsie).
- Mode **daltonien** (les indices reposent sur le jaune et le vert).
- Pause automatique quand la fenêtre perd le focus.
- Conseils oui / non.

---

## 5. Interface en jeu

### ⭐ 5.1 Lisibilité des indices — 🔧 S à M
- *That's not my Neighbor* est critiqué pour ses différences **minuscules**. Nos indices doivent rester
  **nets**. La difficulté vient de leur **nombre** et de leur **apparition progressive**, pas de leur taille.
- Les calques 🎨 doivent être bien visibles. En fin de campagne, on réduit le nombre d'indices, pas leur contraste.
- **Forme en plus de la couleur** pour les daltoniens (yeux jaunes = pupille fendue, peau verte = texture).

### 5.2 Vue vendeur — 🔧 S
- **Raccourcis clavier affichés** sur les boutons : 1 PARLER, 2 EXAMINER, 3 TIRER, 4 PHOTO, Entrée = proposer
  le prix, flèches = ±1/±10.
- **Bouton TIRER à part et rouge**, avec une confirmation optionnelle (maintenir 0,5 s) pour éviter les
  innocents abattus par erreur de clic.
- **Réaction visible** du client à chaque proposition : expression du buste (sourcil, bouche) en plus de la barre.

### 5.3 Vue boutique — 🔧 S à M
- **Horloge plus visible** : une petite pendule ou une barre de journée, avec les heures clés (midi, 20 h).
- **Nombre de clients en file**, et alerte sonore et visuelle quand quelqu'un attend au comptoir depuis longtemps.
- Les **objets en stock visibles sur les étagères** : les îlots se vident (retour immédiat sur le stock).

### 5.4 « Juice » (sensations) — 🔧 S
- Vente conclue : pièces qui volent vers le compteur d'argent, petit tampon « VENDU ».
- Le compteur d'argent **défile** au lieu de sauter.
- Entité abattue : arrêt sur image de 0,1 s.
- Objectif atteint : bannière.
- Le reste a déjà ses sons temporaires.

### 5.5 Soir et nuit — 🔧 S
- **Conseils du soir** dans le bilan :
  - « 2 objets maudits en stock : +10 % d'entités demain » ;
  - « Loyer dans 2 jours : 250 € » ;
  - « 3 clients ont demandé une radio ».
- Le joueur comprend les conséquences de ses choix (critique « règles mal expliquées »).
- **Compte à rebours du loyer** dans le HUD.

---

## 6. Rejouabilité et fin de partie

- ✅ Fins multiples et mode infini : déjà là. C'est ce qui manque à *HELLMART*.
- **Défis / modificateurs** (débloqués après une victoire) — 🔧 M :
  - « Pas d'arme » ;
  - « Que des mimics » ;
  - « Loyer ×2 » ;
  - « Indices cachés » ;
  - « Une seule vie ».
- **Succès** (première créature, 0 innocent, toutes les lettres, chaque fin) — 🔧 M.
- **Graine du jour** (même partie pour tout le monde) : seulement si tu publies le jeu un jour.

---

## 7. Qualité technique

Les crashs et les problèmes de performance sont le premier motif d'avis négatifs sur *HELLMART* et *That's not my
Neighbor*.
- ⭐ **Version de sauvegarde** et migration (`RunState`) avant d'autres changements de structure — 🔧 S.
- **Tests de scénario** (une journée, un combat, sauvegarde / reprise) — 🔧 M.
- Tester sur un PC modeste, et en fenêtré / plein écran à plusieurs résolutions — 🔧 S.

---

## Ordre conseillé

1. ✅ **Recalage du calendrier** (1.1 + 1.2 + section 3) — fait le 2026-11-22, sur 12 mois de 20 jours (voir `LORE.md`).
2. ✅ **Tutoriel court + bulles de première rencontre** (2.1, 2.2), et retrait de la loupe du jour 1 — fait le 2026-11-22.
3. ✅ **Rumeur du jour** (1.3) et **bestiaire / aide dans le registre** (2.4) — fait le 2026-12-04 (rumeurs dès le jour 11).
4. **Conseils du soir**, raccourcis, TIRER sécurisé, horloge visible (5.2, 5.3, 5.5).
5. **Menu** : aperçu « Continuer », vitrine vivante, paramètres complets (4.1, 4.3, 4.4).
6. **Dilemmes scriptés** et **négociation enrichie** (1.4, 1.6).
7. **Escalade d'ambiance**, types de journée, juice (1.5, 1.7, 5.4).
8. Défis, succès, version de sauvegarde, tests (6, 7).

---

## Sources

- [That's not my Neighbor — résumé des avis Steam (vaporlens)](https://vaporlens.app/app/3431040/thats_not_my_neighbor.md) ·
  [Page Steam](https://store.steampowered.com/app/3431040) · [GameBrain](https://gamebrain.co/game/thats-not-my-neighbor)
- [No, I'm not a Human — Notebookcheck](https://www.notebookcheck.net/No-I-m-not-a-Human-review-spoiler-free.1120344.0.html) ·
  [Gaming Trend](https://gamingtrend.com/reviews/no-im-not-a-human-review-are-you-alone/) ·
  [MoviesGamesAndTech](https://moviesgamesandtech.com/2025/09/29/review-no-i-am-not-human/) ·
  [OpenCritic](https://opencritic.com/game/19293/no-im-not-a-human) ·
  [Avis joueurs (vaporlens)](https://vaporlens.app/app/3180070/no_im_not_a_human)
- [HELLMART — résumé des avis Steam (vaporlens)](https://vaporlens.app/app/3762550/hellmart) ·
  [Gaming.net](https://www.gaming.net/reviews/hellmart-review-pc/)
- [Papers, Please — Game Developer : couches d'engagement](https://www.gamedeveloper.com/design/what-games-can-learn-from-the-engagement-layers-of-papers-please) ·
  [Game Developer : Designing the bleak genius of Papers, Please](https://www.gamedeveloper.com/design/designing-the-bleak-genius-of-i-papers-please-i-) ·
  [Devlog de Lucas Pope](https://dukope.com/devlogs/papers-please/tig-03) ·
  [PC Gamer](https://www.pcgamer.com/papers-please-review-1)
- [Recettear — vaporlens](https://vaporlens.app/app/70400/recettear_an_item_shops_tale) ·
  [VGChartz](https://www.vgchartz.com/article/257847/recettear-an-item-shops-tale/) ·
  [PC Gamer](https://www.pcgamer.com/recettear-review/)
- [Moonlighter — Game Informer](https://gameinformer.com/games/moonlighter/b/playstation4/archive/2018/05/31/moonlighter-review-gameinformer) ·
  [GameSpot](https://gamespot.com/reviews/moonlighter-review-open-for-business/1900-6416930/) ·
  [Gaming Trend](https://gamingtrend.com/the-daily-grind-moonlighter-review/)
- [Potionomics — RPGFan](https://www.rpgfan.com/review/potionomics/) ·
  [PC Gamer](https://www.pcgamer.com/i-wish-every-shop-sim-made-ruthless-capitalism-this-relaxing/)
- [Strange Antiquities — PC Gamer](https://www.pcgamer.com/games/puzzle/strange-antiquities-review) ·
  [Thinky Games](https://thinkygames.com/reviews/strange-antiquities-review-both-cozy-and-creepy-the-perfect-puzzle-game-for-dark-autumnal-nights/)
- [FNAF — Game Developer : « Fear Complex »](https://gamedeveloper.com/design/fear-complex-how-five-nights-at-freddy-s-overcomplicated-it-s-scares) ·
  [GameSkinny](https://www.gameskinny.com/opinion/is-five-nights-at-freddys-the-best-horror-game-ever-made/)
- [Inscryption — Game Rant (interview)](https://gamerant.com/inscryption-interview-horror-genre-medium-blending-world-design/)
- Tutoriels : [Apple — Onboarding for Games](https://developer.apple.com/app-store/onboarding-for-games/) ·
  [Game Developer — onboarding](https://gamedeveloper.com/design/how-onboarding-should-be-applied-to-tutorials)
