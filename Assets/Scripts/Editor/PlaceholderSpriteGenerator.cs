using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CursedCommerce.EditorTools
{
    /// <summary>
    /// Génère des sprites TEMPORAIRES (formes simples) aux dimensions finales, sous Assets/Art/.
    /// Pour mettre ton dessin à la place : exporte ton PNG par-dessus le fichier temporaire, sous le même nom.
    /// Unity garde le même identifiant (GUID), donc tout ce qui l'utilise se met à jour sans rien relier.
    /// Ce générateur n'écrase JAMAIS un fichier existant : il ne crée que ceux qui manquent.
    /// </summary>
    public static class PlaceholderSpriteGenerator
    {
        private const string MenuPath = "Cursed Commerce/Générer les sprites temporaires manquants";

        private delegate void Painter(Canvas canvas);

        private readonly struct Spec
        {
            public readonly string Path;
            public readonly int Width;
            public readonly int Height;
            public readonly Painter Paint;

            /// <summary>Le dessin est fait à (taille / Scale) puis agrandi pixel par pixel.</summary>
            public readonly int Scale;

            public Spec(string path, int width, int height, Painter paint, int scale = 1)
            {
                Path = path;
                Width = width;
                Height = height;
                Paint = paint;
                Scale = scale;
            }
        }

        // Palette des formes temporaires.
        private static readonly Color32 Skin = new Color32(232, 190, 150, 255);
        private static readonly Color32 ZombieSkin = new Color32(120, 170, 90, 255);
        private static readonly Color32 Outline = new Color32(25, 20, 30, 255);
        private static readonly Color32 EyeDark = new Color32(30, 30, 40, 255);

        private static readonly Spec[] Specs =
        {
            // Personnages 32×64 (pivot aux pieds).
            new Spec("Characters/seller.png", 32, 64, c => PaintCharacter(c, new Color32(60, 70, 140, 255), Skin, EyeDark)),
            new Spec("Characters/customer_normal.png", 32, 64, c => PaintCharacter(c, new Color32(150, 120, 90, 255), Skin, EyeDark)),
            new Spec("Characters/customer_stare.png", 32, 64, PaintStaringCustomer),
            new Spec("Characters/shadow.png", 24, 8, c => PaintShadow(c, false)),
            new Spec("Characters/shadow_odd.png", 32, 16, c => PaintShadow(c, true)),
            new Spec("Characters/zombie.png", 32, 64, c => PaintCharacter(c, new Color32(90, 70, 60, 255), ZombieSkin, new Color32(200, 30, 30, 255))),

            // Buste de la vue vendeur 256×256 (affiché ×1), et calques d'indices alignés dessus.
            new Spec("Portraits/bust_customer_01.png", 256, 256, PaintBust, 2),
            new Spec("Tells/tell_sweat.png", 256, 256, PaintTellSweat, 2),
            new Spec("Tells/tell_yellow_eyes.png", 256, 256, PaintTellYellowEyes, 2),
            new Spec("Tells/tell_tic.png", 256, 256, PaintTellTic, 2),
            new Spec("Tells/tell_green_skin.png", 256, 256, PaintTellGreenSkin, 2),
            new Spec("Tells/tell_glassy_eyes.png", 256, 256, PaintTellGlassyEyes, 2),
            new Spec("Tells/tell_wounds.png", 256, 256, PaintTellWounds, 2),

            // Tuiles 16×16.
            new Spec("Tiles/floor.png", 16, 16, c => PaintTile(c, new Color32(150, 110, 75, 255), new Color32(125, 90, 60, 255))),
            new Spec("Tiles/wall.png", 16, 16, c => PaintTile(c, new Color32(70, 60, 80, 255), new Color32(55, 45, 65, 255))),
            new Spec("Tiles/backroom_floor.png", 16, 16, c => PaintTile(c, new Color32(60, 50, 45, 255), new Color32(50, 40, 38, 255))),
            // Sols des saisons (campagne).
            new Spec("Tiles/floor_autumn.png", 16, 16, c => PaintTile(c, new Color32(160, 100, 60, 255), new Color32(130, 80, 45, 255))),
            new Spec("Tiles/floor_late_autumn.png", 16, 16, c => PaintTile(c, new Color32(120, 90, 75, 255), new Color32(95, 70, 60, 255))),
            new Spec("Tiles/floor_winter.png", 16, 16, c => PaintTile(c, new Color32(140, 140, 150, 255), new Color32(115, 115, 130, 255))),
            new Spec("Tiles/floor_spring.png", 16, 16, c => PaintTile(c, new Color32(140, 120, 80, 255), new Color32(110, 120, 70, 255))),
            new Spec("Tiles/floor_summer.png", 16, 16, c => PaintTile(c, new Color32(190, 150, 95, 255), new Color32(165, 125, 75, 255))),
            new Spec("Tiles/carpet.png", 16, 16, c => PaintTile(c, new Color32(150, 30, 35, 255), new Color32(120, 20, 28, 255))),

            // Mobilier de la boutique (pivot en bas).
            new Spec("Props/shelf_island.png", 96, 48, PaintShelfIsland),
            new Spec("Props/counter.png", 32, 224, PaintCounter),
            new Spec("Props/door.png", 16, 48, c => PaintBox(c, new Color32(110, 70, 40, 255))),
            new Spec("Props/backroom_door.png", 32, 48, c => PaintBox(c, new Color32(80, 50, 35, 255))),

            // Calques d'indices 32×32, alignés sur l'icône de l'objet (agrandis ×4 en mode EXAMINER).
            new Spec("Clues/clue_damage.png", 32, 32, PaintClueDamage),
            new Spec("Clues/clue_fake_logo.png", 32, 32, PaintClueFakeLogo),
            new Spec("Clues/clue_uv_mark.png", 32, 32, PaintClueUvMark),

            // Interface : icônes du HUD 12×12 et cible des QTE 32×32.
            new Spec("UI/icon_day.png", 12, 12, c => PaintIcon(c, new Color32(200, 200, 210, 255), 0)),
            new Spec("UI/icon_clock.png", 12, 12, c => PaintIcon(c, new Color32(230, 230, 230, 255), 1)),
            new Spec("UI/icon_money.png", 12, 12, c => PaintIcon(c, new Color32(240, 200, 60, 255), 1)),
            new Spec("UI/icon_trust.png", 12, 12, c => PaintIcon(c, new Color32(90, 160, 240, 255), 2)),
            new Spec("UI/icon_reputation.png", 12, 12, c => PaintIcon(c, new Color32(250, 220, 90, 255), 3)),
            new Spec("UI/icon_health.png", 12, 12, c => PaintIcon(c, new Color32(220, 50, 60, 255), 4)),
            new Spec("UI/icon_ammo.png", 12, 12, c => PaintIcon(c, new Color32(200, 160, 90, 255), 5)),
            new Spec("UI/qte_target.png", 32, 32, PaintQteTarget),
            new Spec("UI/boss_heart.png", 16, 16, PaintHeart),
            new Spec("UI/boss_projectile.png", 16, 16, PaintOrb),

            // Boss (bustes 256×256, dessinés en 128 puis agrandis ×2).
            new Spec("Portraits/boss_collector.png", 256, 256, c => PaintBossBust(c, new Color32(170, 165, 160, 255), new Color32(40, 35, 45, 255), new Color32(240, 200, 60, 255), 0), 2),
            new Spec("Portraits/boss_mist_lady.png", 256, 256, c => PaintBossBust(c, new Color32(215, 220, 225, 255), new Color32(90, 95, 110, 255), new Color32(20, 20, 30, 255), 1), 2),
            new Spec("Portraits/boss_frost_merchant.png", 256, 256, c => PaintBossBust(c, new Color32(170, 210, 240, 255), new Color32(60, 90, 150, 255), new Color32(240, 250, 255, 255), 2), 2),
            new Spec("Portraits/boss_snow_thing.png", 256, 256, c => PaintBossBust(c, new Color32(235, 235, 240, 255), new Color32(200, 200, 210, 255), new Color32(200, 30, 40, 255), 3), 2),
            new Spec("Portraits/boss_bloom.png", 256, 256, c => PaintBossBust(c, new Color32(150, 190, 110, 255), new Color32(70, 110, 50, 255), new Color32(250, 120, 180, 255), 4), 2),
            new Spec("Portraits/boss_landlord.png", 256, 256, c => PaintBossBust(c, new Color32(220, 180, 150, 255), new Color32(30, 30, 35, 255), new Color32(230, 30, 30, 255), 5), 2),

            // Vue vendeur 640×360.
            new Spec("Views/counter_view_background.png", 640, 360, PaintCounterBackground),
            new Spec("Views/counter_view_desk.png", 640, 96, PaintCounterDesk),
        };

        [MenuItem(MenuPath)]
        public static void GenerateMissing()
        {
            var created = new List<string>();
            foreach (Spec spec in Specs)
            {
                string assetPath = SpriteImportPostprocessor.ArtRoot + spec.Path;
                string fullPath = Path.GetFullPath(assetPath);
                if (File.Exists(fullPath)) continue;

                Directory.CreateDirectory(Path.GetDirectoryName(fullPath) ?? throw new InvalidOperationException(fullPath));
                File.WriteAllBytes(fullPath, Render(spec).EncodeToPng());
                created.Add(assetPath);
            }

            foreach (string assetPath in created)
            {
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            }

            Debug.Log(created.Count == 0
                ? "Sprites temporaires : rien à générer, tous les fichiers existent déjà."
                : $"Sprites temporaires générés ({created.Count}) :\n" + string.Join("\n", created));
        }

        /// <summary>
        /// (Claude) Redessine un sprite TEMPORAIRE existant (ex. après un changement de taille), en gardant son GUID.
        /// À n'utiliser que sur un fichier encore temporaire, jamais sur un dessin de l'auteur.
        /// </summary>
        public static void RegeneratePlaceholder(string relativePath)
        {
            foreach (Spec spec in Specs)
            {
                if (spec.Path != relativePath) continue;
                string assetPath = SpriteImportPostprocessor.ArtRoot + spec.Path;
                File.WriteAllBytes(Path.GetFullPath(assetPath), Render(spec).EncodeToPng());
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                return;
            }
            Debug.LogError($"Sprite temporaire inconnu : {relativePath}");
        }

        /// <summary>
        /// Crée une icône temporaire 32×32 pour chaque objet qui n'en a pas (Assets/Art/Items/item_nom.png)
        /// et l'assigne à l'objet. N'écrase jamais un fichier existant.
        /// </summary>
        [MenuItem("Cursed Commerce/Générer les icônes temporaires des objets")]
        public static void GenerateItemIcons()
        {
            int created = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(CursedCommerce.Items.ItemDefinition)))
            {
                var item = AssetDatabase.LoadAssetAtPath<CursedCommerce.Items.ItemDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (item == null || item.icon != null) continue;

                string slug = item.name.StartsWith("Item_") ? item.name.Substring(5) : item.name;
                string assetPath = SpriteImportPostprocessor.ArtRoot + "Items/item_" + slug.ToLowerInvariant() + ".png";
                string fullPath = Path.GetFullPath(assetPath);
                if (!File.Exists(fullPath))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(fullPath) ?? throw new InvalidOperationException(fullPath));
                    var canvas = new Canvas(32, 32);
                    PaintItemIcon(canvas, item.name.GetHashCode());
                    File.WriteAllBytes(fullPath, canvas.EncodeToPng());
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                    created++;
                }
                item.icon = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
                EditorUtility.SetDirty(item);
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"Icônes temporaires d'objets : {created} créée(s).");
        }

        private static Canvas Render(Spec spec)
        {
            var canvas = new Canvas(spec.Width / spec.Scale, spec.Height / spec.Scale);
            spec.Paint(canvas);
            return spec.Scale > 1 ? canvas.Upscale(spec.Scale) : canvas;
        }

        // ---------------------------------------------------------------- Dessins

        private static void PaintItemIcon(Canvas c, int seed)
        {
            var random = new System.Random(seed);
            var main = new Color32((byte)random.Next(70, 230), (byte)random.Next(70, 230), (byte)random.Next(70, 230), 255);
            var dark = new Color32((byte)(main.r / 2), (byte)(main.g / 2), (byte)(main.b / 2), 255);
            int w = random.Next(16, 27);
            int h = random.Next(12, 25);
            int x = (32 - w) / 2;
            int y = (32 - h) / 2;
            c.BoxWithOutline(x, y, w, h, main, Outline);
            c.Fill(x + 3, y + 3, Mathf.Max(2, w / 3), Mathf.Max(2, h / 3), dark); // détail
        }

        private static void PaintClueDamage(Canvas c)
        {
            var crack = new Color32(20, 15, 15, 255);
            for (int i = 0; i < 10; i++) c.Fill(8 + i, 22 - i, 1, 1, crack);
            for (int i = 0; i < 6; i++) c.Fill(18 + i, 12 + (i % 2), 1, 1, crack);
        }

        private static void PaintClueFakeLogo(Canvas c)
        {
            var red = new Color32(230, 40, 40, 255);
            for (int i = 0; i < 6; i++)
            {
                c.Fill(20 + i, 20 + i, 1, 1, red);
                c.Fill(25 - i, 20 + i, 1, 1, red);
            }
        }

        private static void PaintClueUvMark(Canvas c)
        {
            var glow = new Color32(120, 255, 200, 255);
            c.Fill(13, 8, 6, 1, glow);
            c.Fill(15, 9, 2, 12, glow);
            c.Fill(12, 14, 8, 1, glow);
            c.Fill(13, 21, 6, 1, glow);
        }

        private static void PaintCharacter(Canvas c, Color32 body, Color32 head, Color32 eyes)
        {
            c.BoxWithOutline(6, 0, 20, 42, body, Outline);   // corps
            c.BoxWithOutline(9, 41, 14, 19, head, Outline);  // tête
            c.Fill(12, 50, 2, 3, eyes);                      // yeux
            c.Fill(18, 50, 2, 3, eyes);
        }

        /// <summary>Client normal qui regarde vers la gauche (le comptoir) : yeux décalés.</summary>
        private static void PaintStaringCustomer(Canvas c)
        {
            c.BoxWithOutline(6, 0, 20, 42, new Color32(150, 120, 90, 255), Outline);
            c.BoxWithOutline(9, 41, 14, 19, Skin, Outline);
            c.Fill(10, 50, 2, 3, EyeDark);
            c.Fill(15, 50, 2, 3, EyeDark);
        }

        /// <summary>Ombre au sol : ellipse normale, ou forme anormale (cornes, trop large).</summary>
        private static void PaintShadow(Canvas c, bool odd)
        {
            var dark = new Color32(0, 0, 0, 90);
            float rx = c.Width / 2f, ry = odd ? c.Height / 4f : c.Height / 2f;
            for (int y = 0; y < c.Height; y++)
            {
                for (int x = 0; x < c.Width; x++)
                {
                    float dx = (x + 0.5f - rx) / rx, dy = (y + 0.5f - ry) / ry;
                    if (dx * dx + dy * dy <= 1f) c.Fill(x, y, 1, 1, dark);
                }
            }
            if (!odd) return;
            // Excroissances : des « cornes » et des griffes qui dépassent de l'ombre.
            c.Fill(8, 8, 2, 7, dark);
            c.Fill(22, 8, 2, 7, dark);
            c.Fill(2, 3, 3, 2, dark);
            c.Fill(27, 3, 3, 2, dark);
        }

        /// <summary>Icône simple : 0 carré, 1 rond, 2 losange, 3 étoile (croix), 4 cœur, 5 balle.</summary>
        private static void PaintIcon(Canvas c, Color32 color, int shape)
        {
            for (int y = 0; y < 12; y++)
            {
                for (int x = 0; x < 12; x++)
                {
                    float dx = x - 5.5f, dy = y - 5.5f;
                    bool inside;
                    switch (shape)
                    {
                        case 1: inside = dx * dx + dy * dy <= 30f; break;
                        case 2: inside = Mathf.Abs(dx) + Mathf.Abs(dy) <= 6f; break;
                        case 3: inside = (Mathf.Abs(dx) <= 1.5f && Mathf.Abs(dy) <= 5.5f) || (Mathf.Abs(dy) <= 1.5f && Mathf.Abs(dx) <= 5.5f)
                                         || Mathf.Abs(Mathf.Abs(dx) - Mathf.Abs(dy)) <= 0.8f && Mathf.Abs(dx) <= 4f; break;
                        case 4: inside = ((x - 3.5f) * (x - 3.5f) + (y - 7.5f) * (y - 7.5f) <= 8f)
                                         || ((x - 7.5f) * (x - 7.5f) + (y - 7.5f) * (y - 7.5f) <= 8f)
                                         || (y <= 7 && Mathf.Abs(dx) <= y - 0.5f); break;
                        case 5: inside = Mathf.Abs(dx) <= 2f && y >= 1 && y <= 10 - (Mathf.Abs(dx) > 1f && y > 8 ? 1 : 0); break;
                        default: inside = x >= 1 && x <= 10 && y >= 1 && y <= 10; break;
                    }
                    if (inside) c.Fill(x, y, 1, 1, color);
                }
            }
        }

        /// <summary>Cible des QTE : anneaux rouge et blanc.</summary>
        private static void PaintQteTarget(Canvas c)
        {
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float d = Mathf.Sqrt((x - 15.5f) * (x - 15.5f) + (y - 15.5f) * (y - 15.5f));
                    if (d > 15.5f) continue;
                    var color = d > 12f || (d > 5f && d <= 8.5f) ? new Color32(220, 40, 40, 255) : new Color32(250, 245, 235, 255);
                    if (d <= 2.5f) color = new Color32(220, 40, 40, 255);
                    c.Fill(x, y, 1, 1, color);
                }
            }
        }

        private static void PaintBust(Canvas c)
        {
            c.BoxWithOutline(14, 0, 100, 40, new Color32(150, 120, 90, 255), Outline); // épaules
            c.BoxWithOutline(54, 36, 20, 10, Skin, Outline);                            // cou
            c.BoxWithOutline(36, 44, 56, 72, Skin, Outline);                            // tête
            c.Fill(46, 82, 10, 6, EyeDark);                                             // yeux
            c.Fill(72, 82, 10, 6, EyeDark);
            c.Fill(54, 58, 20, 3, new Color32(150, 80, 70, 255));                       // bouche
        }

        /// <summary>Cœur rouge du combat de boss.</summary>
        private static void PaintHeart(Canvas c)
        {
            var red = new Color32(230, 40, 60, 255);
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    float fx = x + 0.5f, fy = y + 0.5f;
                    bool lobes = (fx - 5f) * (fx - 5f) + (fy - 10.5f) * (fy - 10.5f) <= 16f
                                 || (fx - 11f) * (fx - 11f) + (fy - 10.5f) * (fy - 10.5f) <= 16f;
                    bool point = fy <= 10.5f && Mathf.Abs(fx - 8f) <= (fy - 1f) * 0.8f;
                    if (lobes || point) c.Fill(x, y, 1, 1, red);
                }
            }
        }

        /// <summary>Projectile : rond blanc (teinté par la couleur du boss).</summary>
        private static void PaintOrb(Canvas c)
        {
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    float d = Mathf.Sqrt((x - 7.5f) * (x - 7.5f) + (y - 7.5f) * (y - 7.5f));
                    if (d <= 7.5f) c.Fill(x, y, 1, 1, d <= 4f ? new Color32(255, 255, 255, 255) : new Color32(220, 220, 220, 255));
                }
            }
        }

        /// <summary>Buste temporaire d'un boss : visage, vêtement, yeux, et un signe distinctif selon <paramref name="style"/>.</summary>
        private static void PaintBossBust(Canvas c, Color32 skin, Color32 clothes, Color32 eyes, int style)
        {
            c.BoxWithOutline(10, 0, 108, 44, clothes, Outline);     // épaules
            c.BoxWithOutline(54, 38, 20, 10, skin, Outline);        // cou
            c.BoxWithOutline(34, 46, 60, 70, skin, Outline);        // tête
            c.Fill(44, 84, 12, 7, eyes);                            // yeux
            c.Fill(72, 84, 12, 7, eyes);
            c.Fill(50, 60, 28, 4, Outline);                         // bouche
            switch (style)
            {
                case 0: // haut-de-forme
                    c.BoxWithOutline(30, 112, 68, 6, clothes, Outline);
                    c.BoxWithOutline(42, 116, 44, 12, clothes, Outline);
                    break;
                case 1: // voile
                    c.Fill(30, 96, 68, 24, new Color32(150, 150, 165, 200));
                    c.Fill(26, 50, 8, 50, new Color32(150, 150, 165, 200));
                    c.Fill(94, 50, 8, 50, new Color32(150, 150, 165, 200));
                    break;
                case 2: // couronne de glace
                    for (int i = 0; i < 5; i++) c.Fill(38 + i * 12, 114, 6, 12 - (i % 2) * 5, new Color32(220, 245, 255, 255));
                    break;
                case 3: // fourrure et crocs
                    c.Fill(28, 104, 72, 16, clothes);
                    for (int i = 0; i < 4; i++) c.Fill(52 + i * 7, 54, 4, 6, new Color32(250, 250, 250, 255));
                    break;
                case 4: // fleurs
                    for (int i = 0; i < 4; i++) c.BoxWithOutline(34 + i * 16, 112, 10, 10, eyes, Outline);
                    break;
                default: // cravate et cornes
                    c.Fill(60, 4, 8, 34, new Color32(160, 20, 30, 255));
                    c.Fill(36, 112, 8, 14, Outline);
                    c.Fill(84, 112, 8, 14, Outline);
                    break;
            }
        }

        private static void PaintTellSweat(Canvas c)
        {
            var sweat = new Color32(120, 190, 255, 255);
            c.Fill(40, 96, 3, 6, sweat);
            c.Fill(86, 92, 3, 6, sweat);
            c.Fill(62, 104, 3, 5, sweat);
        }

        private static void PaintTellYellowEyes(Canvas c)
        {
            var yellow = new Color32(255, 220, 30, 255);
            c.Fill(46, 82, 10, 6, yellow);
            c.Fill(72, 82, 10, 6, yellow);
            c.Fill(50, 83, 2, 4, EyeDark); // pupilles fendues
            c.Fill(76, 83, 2, 4, EyeDark);
        }

        private static void PaintTellTic(Canvas c)
        {
            var red = new Color32(220, 50, 50, 255);
            c.Fill(84, 90, 6, 1, red);
            c.Fill(86, 93, 6, 1, red);
            c.Fill(84, 79, 6, 1, red);
        }

        private static void PaintTellGreenSkin(Canvas c)
        {
            c.Fill(37, 45, 54, 70, new Color32(90, 160, 70, 110)); // voile verdâtre sur le visage
        }

        private static void PaintTellGlassyEyes(Canvas c)
        {
            var pale = new Color32(205, 215, 220, 255);
            c.Fill(46, 82, 10, 6, pale);
            c.Fill(72, 82, 10, 6, pale);
        }

        private static void PaintTellWounds(Canvas c)
        {
            var blood = new Color32(120, 20, 25, 255);
            c.Fill(42, 64, 6, 3, blood);
            c.Fill(44, 61, 3, 3, blood);
            c.Fill(80, 100, 4, 7, blood);
            c.Fill(30, 20, 12, 4, blood);
        }

        private static void PaintTile(Canvas c, Color32 main, Color32 line)
        {
            c.Fill(0, 0, c.Width, c.Height, main);
            c.Fill(0, 0, c.Width, 1, line);
            c.Fill(0, 0, 1, c.Height, line);
        }

        private static void PaintBox(Canvas c, Color32 main)
        {
            c.BoxWithOutline(0, 0, c.Width, c.Height, main, Outline);
        }

        private static void PaintShelfIsland(Canvas c)
        {
            c.BoxWithOutline(0, 0, 96, 32, new Color32(110, 80, 55, 255), Outline);   // face avant
            c.BoxWithOutline(0, 31, 96, 17, new Color32(150, 115, 80, 255), Outline); // dessus
            for (int x = 8; x < 88; x += 16)
            {
                c.Fill(x, 6, 10, 10, new Color32(190, 190, 200, 255));                 // marchandise
            }
        }

        private static void PaintCounter(Canvas c)
        {
            c.BoxWithOutline(0, 0, c.Width, c.Height, new Color32(120, 85, 55, 255), Outline);
            c.BoxWithOutline(4, 16, c.Width - 8, c.Height - 20, new Color32(160, 120, 80, 255), Outline); // plateau
        }

        private static void PaintCounterBackground(Canvas c)
        {
            c.Fill(0, 0, c.Width, c.Height, new Color32(70, 60, 80, 255));
            for (int y = 120; y < c.Height; y += 64)
            {
                c.Fill(0, y, c.Width, 6, new Color32(110, 80, 55, 255)); // étagères du fond
            }
        }

        private static void PaintCounterDesk(Canvas c)
        {
            c.BoxWithOutline(0, 0, c.Width, c.Height, new Color32(120, 85, 55, 255), Outline);
            c.Fill(1, c.Height - 12, c.Width - 2, 11, new Color32(160, 120, 80, 255)); // bord du comptoir
        }

        // ---------------------------------------------------------------- Toile minimale

        /// <summary>Petite toile de pixels (origine en bas à gauche, comme les textures Unity).</summary>
        private sealed class Canvas
        {
            private readonly Color32[] pixels;
            public int Width { get; }
            public int Height { get; }

            public Canvas(int width, int height)
            {
                Width = width;
                Height = height;
                pixels = new Color32[width * height]; // transparent par défaut
            }

            public void Fill(int x, int y, int w, int h, Color32 color)
            {
                for (int py = Mathf.Max(0, y); py < Mathf.Min(Height, y + h); py++)
                {
                    for (int px = Mathf.Max(0, x); px < Mathf.Min(Width, x + w); px++)
                    {
                        pixels[py * Width + px] = color;
                    }
                }
            }

            public void BoxWithOutline(int x, int y, int w, int h, Color32 fill, Color32 outline)
            {
                Fill(x, y, w, h, outline);
                Fill(x + 1, y + 1, w - 2, h - 2, fill);
            }

            /// <summary>Agrandit la toile pixel par pixel (×factor).</summary>
            public Canvas Upscale(int factor)
            {
                var result = new Canvas(Width * factor, Height * factor);
                for (int y = 0; y < result.Height; y++)
                {
                    for (int x = 0; x < result.Width; x++)
                    {
                        result.pixels[y * result.Width + x] = pixels[(y / factor) * Width + x / factor];
                    }
                }
                return result;
            }

            public byte[] EncodeToPng()
            {
                var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
                texture.SetPixels32(pixels);
                texture.Apply();
                byte[] png = texture.EncodeToPNG();
                UnityEngine.Object.DestroyImmediate(texture);
                return png;
            }
        }
    }
}
