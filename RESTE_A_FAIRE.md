# The Cursed Commerce — ce qu'il reste à faire (bilan du 2026-11-16)

> **2026-12-04** : **rumeur du jour** (11 rumeurs, dès le jour 11), **bestiaire** (indices confirmés, danger, que
> faire) et onglet **Aide** dans le registre. Suite conseillée : conseils du soir, raccourcis, TIRER sécurisé, horloge
> visible (`AMELIORATIONS.md`, point 4).
>
> **2026-11-22** : campagne passée à **12 mois de 20 jours** (240 jours, ≈ 28 h), 12 boss, histoire complète
> (`LORE.md`), tutoriel court, conseils de première rencontre. À faire ensuite : **rumeur du jour** et **bestiaire /
> aide dans le registre** (`AMELIORATIONS.md`, point 3 de l'ordre conseillé). 🎨 Les 6 nouveaux boss ont des dessins
> temporaires (`Art/Portraits/boss_{clockmaker,mirror_bride,rat_king,bailiff,showman,future_you}.png` et leurs
> silhouettes `Art/Characters/boss_*_shop.png`). 🟠 Économie à rééquilibrer sur 240 jours après un test.

Légende : 🔴 bloquant / bug · 🟠 important · 🟢 confort ou idée · 🎨 travail de l'auteur (dessin, musique, écriture)

---

## 1. Bugs et incohérences repérés dans le code

- ✅ **Le Colporteur pouvait être abattu gratuitement** (et valider l'objectif « Abattre une créature ») :
  il est maintenant insensible aux balles (« La balle le traverse… »), comme une vraie apparition.
- ✅ **Combat gagné contre une créature insensible aux balles** : elle s'enfuit au lieu de rester au comptoir.
- 🟠 **Créatures sans danger** : le Parasité (avant transformation), le Hurleur et le Fantôme ont 0 % d'attaque
  partout. Le Hurleur ne fait que faire fuir les clients. Vérifier que c'est voulu, sinon leur donner un risque.
- 🟢 **Code mort à nettoyer** : comportement « Fonceur » (états `Rushing` / `Attacking`), alerte zombie, `Anim_Zombie`,
  `FastForwardController` (désactivé), ancien mode QTE clavier / cibles. À supprimer, ou à garder pour un futur mode.
- 🟢 Les parties commencées avant le registre ont des pages vides pour les jours passés (normal, mais à savoir).

## 2. Textes qui se superposent — ✅ passe faite le 2026-11-16

- ✅ Les textes à cadre fixe dont le contenu varie passent à la ligne et **rétrécissent tout seuls** (taille auto,
  jusqu'à ~60 % de leur taille, puis « … ») : réplique du client, légende de la photo, thermomètre, onglets et titre
  du registre, combat de boss (nom, PV, répliques, consigne, résultat), écran d'histoire, boutons et emplacements du menu.
- ✅ Les textes dans des groupes de mise en page (HUD, bilan, stock, colonne du comptoir) s'agrandissent avec leur
  cadre : vérifiés en jeu avec des valeurs extrêmes (123 456 €, message d'effets sur 3 lignes, réplique de 4 lignes).
- ✅ « -0 € » / « +0 € » affichés « 0 € » (bilan du soir et registre, `Interface/MoneyText`).
- ✅ Registre : fond totalement opaque (le titre chevauchait l'objectif du jour vu par transparence).
- ✅ Menu : l'emplacement sélectionné ne déborde plus sur le cadre (zoom 1,07 » 1,02).
- À surveiller : l'écran d'histoire et les répliques de boss n'ont pas été vus en jeu avec tes textes définitifs.

## 3. Contenu de jeu manquant

### Événements (4 aujourd'hui : nuit sanglante, panne, police, livraison mystère)
Les avis des jeux du même genre reprochent surtout la **répétition** : il en faut beaucoup plus, dont certains scriptés.
- 🟠 **Inspection sanitaire / fiscale** : contrôle des prix (trop de marges abusives = amende).
- 🟠 **Soldes / jour de marché** : 2× plus de clients, ils négocient plus dur.
- 🟠 **Brouillard / tempête de neige** (selon la saison) : moins de clients, mais plus d'entités ; la vitrine est opaque.
- 🟠 **Cambriolage nocturne** : un objet du stock disparaît si on n'a pas acheté de verrou (amélioration).
- 🟠 **Client VIP / collectionneur** : veut un objet précis à prix d'or, revient le lendemain.
- 🟠 **Enchère** la nuit : objet rare (peut-être maudit) à remporter contre Givre & Fils.
- 🟢 **Pleine lune** : les zombies sont plus rapides, primes +50 %.
- 🟢 **Éclipse / heure maudite** : 1 h de jeu où tous les clients ont des indices (vrais ou faux).
- 🟢 **Fuite / inondation** : un rayon inutilisable, réparation à payer.
- 🟢 **Visite d'Armand ?** (rêve, nuit) — moment d'histoire.
- ✅ **Rumeur du jour** (façon « bulletin » de Papers, Please) : « Les mimics transpirent moins par temps froid »,
  « Un faux GameBoy circule » → une règle qui change chaque jour, garde le joueur attentif.

### Créatures
- 🟠 Varier les **comportements en boutique** au-delà de « fixer / tourner en rond / ombre » : se cacher derrière un
  rayon, voler un objet, bousculer la file, se dédoubler, entrer par l'arrière-boutique.
- 🟢 Nouvelles idées : **le Voleur** (humain, pas une créature : vole un objet, à abattre ou pas ?), **l'Enfant perdu**
  (piège ? innocent ?), **le Marionnettiste** (contrôle un client normal), **le Collectionneur d'yeux**
  (ne fait que regarder les objets).
- 🟢 **Chat / chien de la boutique** (reporté) : il grogne près des entités.

### Boutique et décor
- 🟠 **Décor saisonnier** : aujourd'hui seuls le sol et le mur changent. Ajouter citrouilles et feuilles (automne),
  guirlandes et sapin (hiver), fleurs et pollen (printemps), ventilateur (été), changés par `SeasonDefinition`.
- 🟠 **Décor qui évolue avec l'histoire** : racines au mois 5, givre sur la vitrine au mois 3, portrait d'Armand
  qui change, taches au sol après une nuit sanglante, impacts de balles et sang qui restent jusqu'au soir.
- 🟢 Nouveaux objets de décor : caisse enregistreuse animée, lampe à huile qui vacille, carillon de porte animé,
  toiles d'araignée, miroir (reflet des vampires !), fenêtre avec la rue (passants, temps, nuit qui tombe), affiches
  « recherché », piège à souris, pile de cartons de livraison, enseigne extérieure, plantes mortes en hiver.
- 🟢 **Arrière-boutique ouverte** (idée retenue) : stock visible, livraisons, cachette pendant un boss ?
- 🟢 **Les objets en stock visibles sur les étagères** (les îlots se vident quand on n'a plus de stock).

### Objets
- 🟢 13 objets (+ la lettre). En ajouter par saison (luge, parapluie, éventail, poupée, gramophone, ouija, masque…)
  pour casser la routine de la négociation.
- 🟢 Objets « rares » (édition limitée, prix ×3) qui demandent un examen poussé.

### Histoire
- 🎨 **Relire / réécrire l'histoire** (pages de chaque mois, 8 lettres d'Armand, répliques des habitués et des boss,
  3 fins) : proposée par Claude, jamais validée par toi. Les avis sur *No, I'm not a Human* citent l'écriture
  comme point faible : c'est là que le jeu peut se démarquer.
- 🟢 Illustrations des pages d'histoire (le champ existe, aucune image).
- 🟢 Plus de **moments scriptés** dans la campagne (pas seulement le matin) : un habitué qui revient blessé,
  l'huissier qui entre en plein milieu d'une vente, une lettre glissée sous la porte la nuit.

## 4. Art (🎨 auteur) — tout est encore temporaire

- Bustes 256×256 : 10 clients, 4 habitués, l'huissier, le colporteur, 6 boss (+ variantes déguisées).
- Calques d'indices 256×256 (11 : sueur, tic, yeux jaunes, vitreux, peau verte, plaies, pâleur, veines, haleine,
  mâchoire, œil dépareillé) + clignements des yeux de chaque buste.
- Vraies formes des créatures (photo Polaroid / écran de combat).
- Corps 32×64 de chaque personnage : attente, marche, mort (+ vendeur : sursaut, tir).
- 13 icônes d'objets 32×32 + 13 images d'examen 128×128 + calques d'indices d'objets.
- Tuiles (6 sols, 6 murs), mobilier, décor, comptoir, fond de la vue vendeur, revolver.
- Interface : icônes du HUD, écran de nuit, registre, menu, logo, curseur, cible / cœur / projectiles des boss.
- Rappel : écraser les PNG avec le même nom garde tous les liens. **Ne plus lancer `DetailedPlaceholderArt`**
  une fois tes dessins en place.

## 5. Son et musique — sons temporaires en place (2026-11-16)

- ✅ **20 sons temporaires** synthétisés (`Assets/Audio/Sfx/`, rangés dans `Config/Audio.asset`) : cloche de porte,
  tir, rechargement, barillet vide, blessure, pièces, voix du dialogue, combat réussi / raté, bip du détecteur,
  hurlement, Polaroid, interrupteur, page du registre, clic des boutons, objectif atteint, fin de partie ; en boucle :
  horloge comtoise (boutique ouverte), battement de cœur (PV < 30 %), grésillement (panne de courant).
- 🎨 Remplacer ces sons par de vrais sons (même nom de fichier) quand tu veux.
- 🟢 Pas encore de sons : pas des clients, porte qui se ferme, combat de boss (projectiles), sons propres à chaque
  créature (grognement du zombie, rire du mimic…).
- 🎨 Musiques : menu, journée, nuit, combat, boss ; emplacements prêts aussi par mois (jour / nuit) et par boss
  (+ forme finale). Mode d'emploi : `Assets/Audio/Music/LISEZ-MOI.txt`.

## 6. Interface et confort

- 🟠 Passe sur les textes (section 2).
- 🟠 **Paramètres** : résolution / mode fenêtré, touches reconfigurables, taille du texte, secousses d'écran
  désactivables, flash du tir désactivable (épilepsie).
- 🟠 **Accessibilité daltonisme** : les indices reposent beaucoup sur la couleur (yeux jaunes, peau verte, zone
  verte de la barre de combat) → option « contraste élevé » ou formes en plus des couleurs.
- 🟠 **Pause automatique** quand la fenêtre perd le focus.
- 🟢 Tutoriel plus court ou découpé (les avis de *HELLMART* reprochent un tutoriel trop long) ; rappels contextuels
  à la première apparition de chaque créature / outil plutôt que tout au jour 1.
- 🟢 Écran de fin plus riche (stats de la partie, reprise du registre).
- 🟢 Succès (première créature, 0 innocent, toutes les lettres…).

## 7. Équilibrage — jamais testé sur une vraie campagne

- 🔴 **Partie test longue** (au moins le mois 1 complet, idéalement jusqu'au mois 3) pour régler : argent de départ,
  loyer, prix des améliorations, fréquence des créatures, dégâts, difficulté des boss, durée d'une journée.
- 🟠 Vérifier la **courbe de difficulté** : les avis reprochent souvent une horreur « qui ne monte pas ».
  Chaque semaine doit apporter quelque chose de nouveau (le calendrier existe jusqu'au jour 36 ; ensuite il n'y a
  plus de nouveauté jusqu'au jour 84).
- 🟠 Mode **Facile / Difficile** : jamais testés.
- 🟢 Mode infini : jamais testé.

## 8. Technique

- 🟠 **Tests en jeu (PlayMode)** : il n'y a que 63 tests EditMode (règles pures). Ajouter des tests de scénario
  (une journée complète, un combat, une sauvegarde / reprise).
- 🟠 **Version de sauvegarde** : ajouter un numéro de version dans `RunState` pour pouvoir migrer les anciennes
  sauvegardes quand la structure change.
- 🟢 Performances : à mesurer sur un PC modeste (les avis de *HELLMART* et *No, I'm not a Human* citent des crashs).
- 🟢 Page **itch.io** (prévue dans `idees.txt`), captures, bande-annonce — si tu décides de le publier.

## 9. Ce que disent les avis de jeux similaires (et ce qu'on en retient)

| Jeu | Ce qui plaît | Ce qui est reproché | Pour nous |
|---|---|---|---|
| *Papers, Please* | Tension par le temps et l'argent ; règles qui changent chaque jour ; deux systèmes qui se contredisent | — | Une **règle / rumeur du jour** ; un dilemme moral (vendre un objet maudit pour payer le loyer ?) |
| *That's not my Neighbor* | Concept, paranoïa | Devient **répétitif** une fois la routine apprise | Plus d'événements, de créatures et de comportements ; indices qui évoluent |
| *No, I'm not a Human* | Ambiance, paranoïa, **fins multiples**, personnages variés | Répétition, rythme, **écriture**, fins un peu plates, crashs | Soigner l'histoire et les habitués ; fins plus marquées |
| *Recettear* | La **négociation** (contre-offres) est le point fort | Fin de partie monotone | Enrichir la négociation : réactions du client, dialogues, marchandage d'objets en échange |
| *HELLMART*, *Shift At Midnight* | — | Tâches lentes, tutoriel long, **horreur sans escalade**, journées identiques | Escalade claire semaine après semaine ; jours qui ne se ressemblent pas |
| *Retail Hell* | Très bien noté : boutique + horreur | — | Le genre plaît : on est sur la bonne voie |

---

**Ordre conseillé** : 1) bugs (section 1) → 2) passe sur les textes (section 2, Unity reconnecté) → 3) sons
temporaires (section 5) → 4) partie test longue et équilibrage (section 7) → 5) événements et rumeur du jour
(section 3) → 6) décor saisonnier et évolutif → 7) ton art et tes musiques au fil de l'eau.
