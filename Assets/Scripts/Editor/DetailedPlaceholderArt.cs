using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CursedCommerce.EditorTools
{
    /// <summary>
    /// (Claude) Sprites temporaires « détaillés » : icônes d'objets, personnages, bustes de clients et de boss,
    /// dessinés en code avec contours et ombrage. ÉCRASE les fichiers listés (en gardant leur GUID) :
    /// à ne lancer que tant que ce sont encore des sprites temporaires, jamais sur les dessins de l'auteur.
    /// Les bustes gardent la position du visage et des yeux des calques d'indices (Tells).
    /// </summary>
    public static class DetailedPlaceholderArt
    {
        private const string Root = "Assets/Art/";

        public static void RedrawAll()
        {
            // Objets (32×32)
            Save("Items/item_watch.png", 32, 32, 1, Watch);
            Save("Items/item_radio.png", 32, 32, 1, Radio);
            Save("Items/item_camera.png", 32, 32, 1, CameraIcon);
            Save("Items/item_gameboy.png", 32, 32, 1, Handheld);
            Save("Items/item_ring.png", 32, 32, 1, Ring);
            Save("Items/item_mirror.png", 32, 32, 1, Mirror);
            Save("Items/item_bag.png", 32, 32, 1, Bag);
            Save("Items/item_musicbox.png", 32, 32, 1, MusicBox);
            Save("Items/item_headphones.png", 32, 32, 1, Headphones);
            Save("Items/item_piano.png", 32, 32, 1, Piano);
            Save("Items/item_keyboard.png", 32, 32, 1, Keyboard);
            Save("Items/item_mouse.png", 32, 32, 1, MouseIcon);
            Save("Items/item_computer.png", 32, 32, 1, Computer);

            // Personnages en boutique (32×64)
            Save("Characters/seller.png", 32, 64, 1, c => Person(c, Rgb(70, 90, 160), Rgb(60, 50, 45), Skin, Rgb(80, 50, 30), 0, true, false));
            Save("Characters/customer_normal.png", 32, 64, 1, c => Person(c, Rgb(150, 110, 80), Rgb(60, 70, 100), Skin, Rgb(60, 40, 25), 0, false, false));
            Save("Characters/customer_stare.png", 32, 64, 1, c => Person(c, Rgb(150, 110, 80), Rgb(60, 70, 100), Skin, Rgb(60, 40, 25), -2, false, false));
            Save("Characters/zombie.png", 32, 64, 1, c => Person(c, Rgb(90, 80, 70), Rgb(50, 55, 50), Rgb(125, 165, 95), Rgb(40, 45, 35), 0, false, true));

            RedrawCustomerBusts();

            // Boss (256×256)
            Save("Portraits/boss_collector.png", 256, 256, 2, Collector);
            Save("Portraits/boss_mist_lady.png", 256, 256, 2, MistLady);
            Save("Portraits/boss_frost_merchant.png", 256, 256, 2, FrostMerchant);
            Save("Portraits/boss_snow_thing.png", 256, 256, 2, SnowThing);
            Save("Portraits/boss_bloom.png", 256, 256, 2, Bloom);
            Save("Portraits/boss_landlord.png", 256, 256, 2, Landlord);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Les 10 bustes de clients (256×256, dessinés en 128). Utilisés par clients, mimics et zombies.</summary>
        public static void RedrawCustomerBusts()
        {
            Save("Portraits/bust_customer_01.png", 256, 256, 2, c => Bust(c, Skin, Rgb(170, 130, 90), Rgb(90, 60, 35), HairShort, false, variant: 1));
            Save("Portraits/bust_customer_02.png", 256, 256, 2, c => Bust(c, Rgb(240, 200, 170), Rgb(70, 120, 90), Rgb(170, 60, 40), HairLong, false, variant: 2));
            Save("Portraits/bust_customer_03.png", 256, 256, 2, c => Bust(c, Rgb(210, 165, 125), Rgb(70, 90, 140), Rgb(200, 200, 200), HairBald, true, variant: 3));
            Save("Portraits/bust_customer_04.png", 256, 256, 2, c => Bust(c, Rgb(140, 95, 65), Rgb(200, 170, 60), Rgb(30, 25, 25), HairCurly, false, variant: 4));
            Save("Portraits/bust_customer_05.png", 256, 256, 2, c => Bust(c, Rgb(245, 215, 190), Rgb(150, 60, 110), Rgb(235, 210, 120), HairBun, false, earrings: true, variant: 5));
            Save("Portraits/bust_customer_06.png", 256, 256, 2, c => Bust(c, Rgb(225, 180, 140), Rgb(110, 110, 115), Rgb(50, 40, 35), HairCap, false, beard: true, capColor: Rgb(180, 50, 50), variant: 6));
            Save("Portraits/bust_customer_07.png", 256, 256, 2, c => Bust(c, Rgb(195, 150, 110), Rgb(40, 40, 50), Rgb(60, 140, 200), HairSpiky, false, variant: 7));
            Save("Portraits/bust_customer_08.png", 256, 256, 2, c => Bust(c, Rgb(105, 70, 50), Rgb(230, 225, 210), Rgb(20, 20, 20), HairBun, true, earrings: true, variant: 8));
            Save("Portraits/bust_customer_09.png", 256, 256, 2, c => Bust(c, Rgb(235, 195, 160), Rgb(120, 80, 50), Rgb(150, 150, 150), HairShort, false, beard: true, variant: 9));
            Save("Portraits/bust_customer_10.png", 256, 256, 2, c => Bust(c, Rgb(225, 190, 155), Rgb(60, 130, 140), Rgb(110, 60, 30), HairLong, true, variant: 10));
        }

        /// <summary>Calques d'indices restants : tic, yeux jaunes (mimic), yeux vitreux, plaies (zombie).</summary>
        public static void RedrawRemainingTells()
        {
            Save("Tells/tell_tic.png", 256, 256, 2, TellTic);
            Save("Tells/tell_yellow_eyes.png", 256, 256, 2, TellYellowEyes);
            Save("Tells/tell_glassy_eyes.png", 256, 256, 2, TellGlassyEyes);
            Save("Tells/tell_wounds.png", 256, 256, 2, TellWounds);
        }

        /// <summary>Tic nerveux : paupière droite crispée, sourcil tordu, traits de tressautement.</summary>
        private static void TellTic(Pix c)
        {
            Color32 lid = Rgba(150, 100, 80, 230), mark = Rgb(220, 60, 60);
            c.Rect(72, 86, 10, 2, lid);                       // paupière à demi fermée
            c.Rect(71, 92, 4, 2, Ink); c.Rect(75, 93, 4, 2, Ink); c.Rect(79, 91, 4, 2, Ink); // sourcil en zigzag
            c.Rect(86, 89, 5, 1, mark); c.Rect(87, 85, 6, 1, mark); c.Rect(86, 81, 5, 1, mark); // traits de mouvement
            c.Rect(73, 59, 3, 1, Rgb(150, 80, 70)); c.Rect(76, 60, 2, 1, Rgb(150, 80, 70)); // coin de bouche qui tire
            c.Rect(84, 76, 2, 2, Rgba(150, 100, 80, 160));    // petite ride qui frémit
        }

        /// <summary>Yeux jaunes de mimic : iris doré, pupille fendue verticale, petit éclat.</summary>
        private static void TellYellowEyes(Pix c)
        {
            foreach (int x in new[] { 46, 72 })
            {
                c.Rect(x, 82, 10, 6, Rgb(255, 215, 40));
                c.Rect(x, 82, 10, 1, Rgb(200, 140, 20));
                c.Rect(x, 87, 10, 1, Rgb(230, 170, 20));
                c.Rect(x + 4, 82, 2, 6, Ink);
                c.Set(x + 4, 88, Ink); c.Set(x + 5, 81, Ink);
                c.Set(x + 7, 86, White);
            }
        }

        /// <summary>Yeux vitreux de zombie : voile laiteux, pupille à peine visible, cernes rougies.</summary>
        private static void TellGlassyEyes(Pix c)
        {
            foreach (int x in new[] { 46, 72 })
            {
                c.Rect(x, 82, 10, 6, Rgb(210, 220, 225));
                c.Rect(x + 3, 83, 4, 4, Rgb(175, 190, 200));
                c.Rect(x + 4, 84, 2, 2, Rgb(150, 160, 170));
                c.Rect(x + 1, 86, 2, 1, White);
                c.Rect(x, 81, 10, 1, Rgba(170, 60, 60, 170));
                c.Set(x + 9, 84, Rgb(200, 90, 90));
            }
        }

        /// <summary>Plaies de zombie : griffures sanglantes sur la joue, morsure au cou, coupure au front.</summary>
        private static void TellWounds(Pix c)
        {
            Color32 blood = Rgb(130, 20, 28), fresh = Rgb(185, 35, 40), drip = Rgba(130, 20, 28, 200);
            for (int i = 0; i < 3; i++) { c.Line(40 + i * 4, 72, 46 + i * 4, 62, blood); c.Line(41 + i * 4, 72, 47 + i * 4, 62, fresh); }
            c.Rect(44, 58, 1, 4, drip);
            c.Line(78, 104, 86, 98, blood); c.Line(78, 103, 86, 97, fresh); c.Rect(82, 94, 1, 4, drip);
            // Morsure au cou (côté droit)
            for (int i = 0; i < 5; i++) { c.Rect(66 + i * 3, 42, 2, 2, blood); c.Rect(66 + i * 3, 36, 2, 2, blood); }
            c.Ellipse(72, 39, 5, 2, Rgba(130, 20, 28, 150));
            c.Rect(70, 30, 1, 6, drip);
            // Tache sur le vêtement
            c.Ellipse(36, 20, 8, 5, Rgba(110, 15, 20, 200));
            c.Ellipse(40, 22, 4, 3, Rgba(150, 25, 30, 200));
        }

        /// <summary>Page d'accueil : fond (la boutique la nuit, dans la brume) et logo (enseigne).</summary>
        public static void RedrawMenuArt()
        {
            Save("UI/menu_background.png", 640, 360, 2, MenuBackground);
            Save("UI/menu_logo.png", 256, 96, 2, MenuLogo);
        }

        private static void MenuBackground(Pix c)
        {
            // Ciel de nuit en dégradé
            for (int y = 0; y < 180; y++)
            {
                float t = y / 180f;
                c.Rect(0, y, 320, 1, Rgb((int)Mathf.Lerp(40, 14, t), (int)Mathf.Lerp(30, 12, t), (int)Mathf.Lerp(55, 30, t)));
            }
            int[] stars = { 20, 160, 54, 170, 90, 150, 140, 172, 200, 158, 236, 168, 270, 150, 300, 165, 12, 140, 180, 176, 250, 176, 110, 165 };
            for (int i = 0; i < stars.Length; i += 2) c.Set(stars[i], stars[i + 1], Rgb(220, 215, 200));
            // Lune
            c.Ellipse(262, 148, 14, 14, Rgb(235, 230, 205));
            c.Ellipse(268, 152, 12, 12, Rgb(19, 15, 35));
            // Immeubles voisins en silhouette
            Color32 dark = Rgb(26, 20, 34);
            c.Rect(0, 30, 70, 80, dark); c.Rect(10, 110, 20, 14, dark); c.Rect(250, 30, 70, 92, dark); c.Rect(280, 122, 16, 10, dark);
            c.Rect(14, 70, 6, 8, Rgb(80, 70, 40)); c.Rect(40, 86, 6, 8, Rgb(80, 70, 40)); c.Rect(266, 96, 6, 8, Rgb(80, 70, 40));
            // La boutique
            Color32 facade = Rgb(70, 50, 60), roof = Rgb(45, 30, 40), wood = Rgb(90, 60, 40);
            c.Rect(80, 30, 160, 96, facade);
            for (int y = 34; y < 126; y += 6) c.Rect(80, y, 160, 1, Shade(facade, 0.85f));
            for (int i = 0; i < 18; i++) c.Rect(74 + i, 126 + i, 172 - i * 2, 1, roof);       // toit
            c.Rect(150, 134, 20, 10, Rgb(255, 200, 110));                                     // lucarne allumée
            c.Rect(159, 134, 2, 10, roof); c.Rect(150, 139, 20, 1, roof);
            // Vitrine éclairée avec objets en ombre chinoise
            c.Rect(92, 40, 64, 52, wood);
            c.Rect(95, 43, 58, 46, Rgb(255, 205, 120));
            c.Rect(95, 43, 58, 12, Rgb(235, 170, 90));
            c.Rect(102, 55, 8, 12, Ink); c.Ellipse(124, 60, 6, 5, Ink); c.Rect(136, 55, 10, 6, Ink); c.Rect(140, 61, 2, 8, Ink);
            c.Ellipse(118, 76, 4, 5, Ink); c.Rect(116, 70, 5, 3, Ink);                       // silhouette qui regarde dehors…
            c.Set(117, 77, Rgb(255, 220, 40)); c.Set(120, 77, Rgb(255, 220, 40));            // …aux yeux jaunes
            // Porte
            c.Rect(176, 30, 40, 62, wood);
            c.Rect(180, 30, 32, 58, Rgb(60, 38, 28));
            c.Rect(186, 62, 20, 20, Rgb(200, 150, 90));
            c.Rect(205, 56, 3, 3, Gold);
            // Lanterne
            c.Rect(225, 96, 2, 10, Ink); c.Rect(222, 86, 8, 10, Rgb(255, 210, 120)); c.Rect(221, 85, 10, 1, Ink); c.Rect(221, 96, 10, 1, Ink);
            c.Ellipse(226, 91, 16, 14, Rgba(255, 200, 110, 40));
            // Trottoir et pavés
            c.Rect(0, 0, 320, 30, Rgb(45, 40, 48));
            for (int y = 2; y < 30; y += 7) for (int x = (y / 7) % 2 * 6; x < 320; x += 12) c.Rect(x, y, 10, 5, Rgb(55, 50, 58));
            c.Ellipse(124, 22, 40, 8, Rgba(255, 200, 110, 45));                              // lumière de la vitrine au sol
            // Brume
            for (int i = 0; i < 6; i++) c.Ellipse(30 + i * 55, 18 + (i % 2) * 6, 48, 9, Rgba(150, 140, 170, 38));
            c.Rect(0, 0, 320, 8, Rgba(150, 140, 170, 50));
        }

        /// <summary>Police pixel 5×7 pour le logo (uniquement les lettres nécessaires).</summary>
        private static readonly System.Collections.Generic.Dictionary<char, string[]> LogoFont = new System.Collections.Generic.Dictionary<char, string[]>
        {
            { 'T', new[] { "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.." } },
            { 'H', new[] { "#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#" } },
            { 'E', new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#####" } },
            { 'C', new[] { ".####", "#....", "#....", "#....", "#....", "#....", ".####" } },
            { 'U', new[] { "#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." } },
            { 'R', new[] { "####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#" } },
            { 'S', new[] { ".####", "#....", "#....", ".###.", "....#", "....#", "####." } },
            { 'D', new[] { "####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####." } },
            { 'O', new[] { ".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." } },
            { 'M', new[] { "#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#" } },
        };

        /// <summary>Écrit un texte centré (lettres ×scale), coin haut à la ligne topY. Renvoie les pixels des lettres.</summary>
        private static void LogoText(Pix c, string text, int topY, int scale, Color32 color, Color32 shadow)
        {
            int width = text.Length * 6 * scale - scale;
            int x0 = (c.W - width) / 2;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int k = 0; k < text.Length; k++)
                {
                    if (!LogoFont.TryGetValue(text[k], out string[] glyph)) continue;
                    for (int row = 0; row < 7; row++)
                        for (int col = 0; col < 5; col++)
                        {
                            if (glyph[row][col] != '#') continue;
                            int px = x0 + (k * 6 + col) * scale + (pass == 0 ? 1 : 0), py = topY - (row + 1) * scale + (pass == 0 ? -1 : 0);
                            c.Rect(px, py, scale, scale, pass == 0 ? shadow : color);
                        }
                }
            }
        }

        private static void MenuLogo(Pix c)
        {
            Color32 wood = Rgb(85, 55, 38), plank = Rgb(100, 66, 45);
            // Chaînes
            for (int y = 40; y < 48; y += 2) { c.Rect(14, y, 2, 1, Rgb(150, 150, 160)); c.Rect(112, y, 2, 1, Rgb(150, 150, 160)); }
            // Enseigne en bois
            c.Rect(4, 2, 120, 38, wood);
            for (int y = 2; y < 40; y += 6) c.Rect(4, y, 120, 5, plank);
            c.Rect(4, 2, 120, 1, Shade(wood, 0.6f));
            c.Rect(6, 4, 116, 34, Rgba(0, 0, 0, 0));
            c.Rect(6, 4, 116, 34, Rgb(45, 28, 30));
            c.Rect(8, 6, 112, 30, Rgb(30, 18, 22));
            c.Set(7, 5, Gold); c.Set(120, 5, Gold); c.Set(7, 36, Gold); c.Set(120, 36, Gold);
            // Texte
            LogoText(c, "THE CURSED", 34, 1, Rgb(225, 205, 160), Ink);
            LogoText(c, "COMMERCE", 25, 2, Rgb(200, 30, 40), Ink);
            // Coulures de sang sous « COMMERCE »
            int[] drips = { 22, 37, 51, 70, 86, 101 };
            for (int i = 0; i < drips.Length; i++) { int len = 2 + (i * 5) % 6; c.Rect(drips[i], 11 - len, 1, len, Rgb(170, 20, 30)); c.Set(drips[i], 10 - len, Rgb(200, 30, 40)); }
            c.Outline(Ink);
        }

        /// <summary>Interface : icônes du HUD (12×12), cible des QTE, cœur et projectile du combat de boss.</summary>
        public static void RedrawInterface()
        {
            Save("UI/icon_day.png", 12, 12, 1, IconDay);
            Save("UI/icon_clock.png", 12, 12, 1, IconClock);
            Save("UI/icon_money.png", 12, 12, 1, IconMoney);
            Save("UI/icon_trust.png", 12, 12, 1, IconTrust);
            Save("UI/icon_reputation.png", 12, 12, 1, IconReputation);
            Save("UI/icon_health.png", 12, 12, 1, c => HeartShape(c, 12, Rgb(220, 50, 60)));
            Save("UI/icon_ammo.png", 12, 12, 1, IconAmmo);
            Save("UI/qte_target.png", 32, 32, 1, QteTarget);
            Save("UI/boss_heart.png", 16, 16, 1, c => HeartShape(c, 16, Rgb(230, 40, 60)));
            Save("UI/boss_projectile.png", 16, 16, 1, Orb);
        }

        private static void IconDay(Pix c)
        {
            c.Rect(1, 1, 10, 8, White);
            c.Rect(1, 7, 10, 3, Rgb(200, 50, 50));
            c.Rect(3, 9, 1, 2, Rgb(90, 90, 100)); c.Rect(8, 9, 1, 2, Rgb(90, 90, 100));
            for (int y = 2; y <= 5; y += 3) for (int x = 2; x <= 8; x += 2) c.Set(x, y, Rgb(120, 120, 130));
            c.Set(6, 2, Rgb(200, 50, 50));
            c.Outline(Ink);
        }

        private static void IconClock(Pix c)
        {
            c.Ellipse(6, 6, 5.5f, 5.5f, Rgb(200, 200, 210));
            c.Ellipse(6, 6, 4.5f, 4.5f, White);
            c.Rect(6, 6, 1, 4, Ink); c.Rect(6, 6, 3, 1, Ink);
            c.Set(6, 1, Rgb(150, 150, 160)); c.Set(10, 6, Rgb(150, 150, 160)); c.Set(1, 6, Rgb(150, 150, 160));
            c.Outline(Ink);
        }

        private static void IconMoney(Pix c)
        {
            c.Ellipse(6, 6, 5.5f, 5.5f, Shade(Gold, 0.75f));
            c.Ellipse(5.5f, 6.5f, 5f, 5f, Gold);
            c.Ellipse(6, 6, 3.5f, 3.5f, Shade(Gold, 1.12f));
            Color32 mark = Shade(Gold, 0.6f);                     // « € » gravé
            c.Rect(5, 4, 1, 5, mark); c.Rect(6, 8, 2, 1, mark); c.Rect(6, 3, 2, 1, mark); c.Rect(4, 5, 3, 1, mark); c.Rect(4, 7, 3, 1, mark);
            c.Set(3, 8, White);
            c.Outline(Ink);
        }

        private static void IconTrust(Pix c)
        {
            Color32 blue = Rgb(80, 150, 230);
            c.Rect(1, 5, 10, 6, blue);
            for (int i = 0; i < 5; i++) c.Rect(1 + i, 5 - i, 10 - i * 2, 1, blue);
            c.Rect(6, 1, 5, 10, Shade(blue, 0.85f));
            for (int i = 0; i < 5; i++) c.Rect(6, 5 - i, 5 - i, 1, Shade(blue, 0.85f));
            c.Set(3, 6, White); c.Set(4, 5, White); c.Set(5, 4, White); c.Set(6, 5, White); c.Set(7, 6, White); c.Set(8, 7, White); c.Set(9, 8, White);
            c.Outline(Ink);
        }

        private static void IconReputation(Pix c)
        {
            Color32 star = Rgb(250, 210, 70);
            string[] rows =
            {
                "............", // y = 0 (bas)
                "..##....##..",
                "..###..###..",
                "...######...",
                "...######...",
                "..########..",
                ".##########.",
                ".##########.",
                "....####....",
                "....####....",
                ".....##.....",
                "............", // y = 11 (haut)
            };
            for (int y = 0; y < 12; y++)
                for (int x = 0; x < 12; x++)
                    if (rows[y][x] == '#') c.Set(x, y, x >= 6 ? Shade(star, 0.85f) : star);
            c.Set(4, 6, White);
            c.Outline(Ink);
        }

        /// <summary>Cœur (PV du HUD, cœur du combat de boss) avec reflet et contour.</summary>
        private static void HeartShape(Pix c, int size, Color32 red)
        {
            float s = size / 16f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float fx = (x + 0.5f) / s, fy = (y + 0.5f) / s;
                    bool lobes = (fx - 5f) * (fx - 5f) + (fy - 10f) * (fy - 10f) <= 13f || (fx - 11f) * (fx - 11f) + (fy - 10f) * (fy - 10f) <= 13f;
                    bool point = fy <= 10.5f && fy >= 2f && Mathf.Abs(fx - 8f) <= (fy - 1.5f) * 0.78f;
                    if (lobes || point) c.Set(x, y, fx > 9f && fy < 10f ? Shade(red, 0.78f) : red);
                }
            int hx = Mathf.RoundToInt(4 * s), hy = Mathf.RoundToInt(10 * s);
            c.Set(hx, hy, White); c.Set(hx, hy + 1, Shade(White, 0.9f)); if (size >= 16) c.Set(hx + 1, hy + 1, White);
            c.Outline(Ink);
        }

        private static void IconAmmo(Pix c)
        {
            Color32 brass = Rgb(210, 165, 70), copper = Rgb(190, 100, 60);
            c.Rect(4, 0, 4, 7, brass); c.Rect(6, 0, 2, 7, Shade(brass, 0.8f));
            c.Rect(3, 0, 6, 1, Shade(brass, 0.7f));
            c.Rect(4, 7, 4, 2, copper); c.Rect(5, 9, 2, 2, copper); c.Set(5, 11, copper);
            c.Set(5, 2, Shade(brass, 1.2f)); c.Set(5, 3, Shade(brass, 1.2f)); c.Set(5, 8, Shade(copper, 1.3f));
            c.Outline(Ink);
        }

        private static void QteTarget(Pix c)
        {
            Color32 red = Rgb(215, 40, 45), white = White;
            for (int y = 0; y < 32; y++)
                for (int x = 0; x < 32; x++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - 16) * (x + 0.5f - 16) + (y + 0.5f - 16) * (y + 0.5f - 16));
                    if (d > 14.5f) continue;
                    int band = (int)(d / 3f);
                    Color32 col = band % 2 == 0 ? red : white;
                    if (x + y > 34) col = Shade(col, 0.85f); // ombrage bas-droite
                    c.Set(x, y, col);
                }
            c.Ellipse(16, 16, 2, 2, Rgb(255, 220, 80));
            // Repères de visée
            c.Rect(15, 0, 2, 4, Ink); c.Rect(15, 28, 2, 4, Ink); c.Rect(0, 15, 4, 2, Ink); c.Rect(28, 15, 4, 2, Ink);
            c.Rect(11, 21, 3, 2, Rgba(255, 255, 255, 170));
            c.Outline(Ink);
        }

        /// <summary>Projectile : boule lumineuse blanche (teintée par la couleur du boss), halo transparent.</summary>
        private static void Orb(Pix c)
        {
            c.Ellipse(8, 8, 8, 8, Rgba(255, 255, 255, 60));
            c.Ellipse(8, 8, 6.5f, 6.5f, Rgba(255, 255, 255, 130));
            c.Ellipse(8, 8, 5, 5, Rgb(215, 215, 215));
            c.Ellipse(7.5f, 8.5f, 3.5f, 3.5f, Rgb(250, 250, 250));
            c.Rect(6, 9, 2, 2, Rgb(255, 255, 255));
        }

        /// <summary>Décor de la boutique : sols (et sols des saisons), mur, tapis, arrière-boutique, mobilier, vue vendeur.</summary>
        public static void RedrawShopDecor()
        {
            Save("Tiles/floor.png", 16, 16, 1, c => Planks(c, Rgb(150, 110, 75), false));
            Save("Tiles/floor_autumn.png", 16, 16, 1, c => Planks(c, Rgb(160, 100, 60), false));
            Save("Tiles/floor_late_autumn.png", 16, 16, 1, c => Planks(c, Rgb(120, 90, 75), false));
            Save("Tiles/floor_winter.png", 16, 16, 1, c => Flagstones(c, Rgb(140, 140, 152)));
            Save("Tiles/floor_spring.png", 16, 16, 1, c => Planks(c, Rgb(140, 115, 80), true));
            Save("Tiles/floor_summer.png", 16, 16, 1, c => Planks(c, Rgb(190, 150, 95), false));
            Save("Tiles/wall.png", 16, 16, 1, Bricks);
            Save("Tiles/backroom_floor.png", 16, 16, 1, Concrete);
            Save("Tiles/carpet.png", 16, 16, 1, Carpet);
            Save("Props/counter.png", 32, 224, 1, Counter);
            Save("Props/shelf_island.png", 96, 48, 1, ShelfIsland);
            Save("Props/door.png", 16, 48, 1, EntranceDoor);
            Save("Props/backroom_door.png", 32, 48, 1, BackroomDoor);
            Save("Views/counter_view_background.png", 640, 360, 2, CounterBackground);
            Save("Views/counter_view_desk.png", 640, 96, 2, CounterDesk);
        }

        // ---------------------------------------------------------------- Tuiles 16×16 (raccord sans couture)

        /// <summary>Parquet : 4 lames de 4 px, joints décalés, veinage. moss = touffes vertes (printemps).</summary>
        private static void Planks(Pix c, Color32 wood, bool moss)
        {
            Color32 light = Shade(wood, 1.08f), dark = Shade(wood, 0.82f), seam = Shade(wood, 0.6f);
            int[] joints = { 3, 11, 7, 14 };
            for (int row = 0; row < 4; row++)
            {
                int y = row * 4;
                c.Rect(0, y, 16, 4, row % 2 == 0 ? wood : light);
                c.Rect(0, y, 16, 1, seam);                                  // joint entre lames
                c.Rect(joints[row], y, 1, 4, seam);                         // bout de lame
                c.Rect((joints[row] + 5) % 16, y + 2, 3, 1, dark);          // veine
                c.Set((joints[row] + 11) % 16, y + 1, dark);                // nœud
            }
            if (!moss) return;
            Color32 green = Rgb(90, 130, 60);
            c.Set(5, 4, green); c.Set(6, 4, green); c.Set(5, 5, Shade(green, 1.2f));
            c.Set(12, 12, green); c.Set(13, 12, green);
        }

        private static void Flagstones(Pix c, Color32 stone)
        {
            Color32 joint = Shade(stone, 0.65f), light = Shade(stone, 1.1f), dark = Shade(stone, 0.88f);
            c.Rect(0, 0, 16, 16, stone);
            c.Rect(0, 8, 8, 8, light); c.Rect(8, 0, 8, 8, dark);
            c.Rect(0, 0, 16, 1, joint); c.Rect(0, 8, 16, 1, joint);
            c.Rect(0, 0, 1, 16, joint); c.Rect(8, 0, 1, 16, joint);
            c.Set(4, 3, Rgb(235, 240, 250)); c.Set(12, 12, Rgb(235, 240, 250)); c.Set(13, 12, Rgb(235, 240, 250)); // givre
            c.Set(3, 12, dark); c.Set(11, 5, light);
        }

        private static void Bricks(Pix c)
        {
            Color32 brick = Rgb(72, 60, 84), light = Rgb(84, 70, 96), mortar = Rgb(48, 40, 56);
            c.Rect(0, 0, 16, 16, mortar);
            for (int row = 0; row < 4; row++)
            {
                int y = row * 4 + 1, offset = row % 2 == 0 ? 0 : 4;
                for (int x = -8 + offset; x < 16; x += 8)
                {
                    c.Rect(x + 1, y, 7, 3, (row + x / 8) % 2 == 0 ? brick : light);
                    c.Set(x + 2, y + 2, Shade(brick, 1.25f));
                }
            }
        }

        /// <summary>
        /// Nouvelles créatures et histoire : indices de visage (vampire, parasité, Double, hurleur, fantôme), vraies formes
        /// sur les photos du Polaroid, yeux rouges de l'interrupteur, bustes du Colporteur et de l'huissier, lettre scellée.
        /// </summary>
        public static void RedrawCreatureArt()
        {
            // Indices de visage (128 → 256, alignés sur les bustes)
            Save("Tells/tell_pale.png", 256, 256, 2, c =>
            {
                c.Ellipse(64, 80, 28, 36, Rgba(235, 235, 245, 120));
                c.Rect(46, 82, 10, 6, Clear); c.Rect(72, 82, 10, 6, Clear);
                c.Rect(30, 102, 70, 20, Clear);
                c.Rect(58, 54, 2, 4, White); c.Rect(68, 54, 2, 4, White); // canines
            });
            Save("Tells/tell_veins.png", 256, 256, 2, c =>
            {
                Color32 vein = Rgba(70, 30, 80, 190);
                c.Line(40, 72, 36, 60, vein); c.Line(36, 60, 40, 50, vein); c.Line(38, 66, 44, 62, vein);
                c.Line(60, 44, 58, 34, vein); c.Line(58, 38, 54, 32, vein); c.Line(70, 44, 72, 34, vein);
                c.Line(88, 100, 92, 90, vein); c.Line(90, 96, 86, 92, vein);
            });
            Save("Tells/tell_mismatch.png", 256, 256, 2, c =>
            {
                // Le Double : un œil d'une autre couleur, la bouche légèrement de travers.
                c.Rect(76, 82, 4, 6, Rgb(90, 140, 70));
                c.Rect(55, 58, 18, 2, Clear); c.Line(55, 58, 73, 61, Rgb(150, 80, 70));
            });
            Save("Tells/tell_jaw.png", 256, 256, 2, c =>
            {
                // Le Hurleur : une bouche un peu trop grande, trop sombre.
                c.Ellipse(64, 58, 12, 4, Rgb(40, 15, 20));
                c.Rect(54, 59, 20, 1, Rgb(230, 220, 200));
            });
            Save("Tells/tell_breath.png", 256, 256, 2, c =>
            {
                // Haleine glacée (fantôme) : une buée devant la bouche.
                c.Ellipse(80, 56, 8, 4, Rgba(220, 235, 255, 120)); c.Ellipse(90, 60, 5, 3, Rgba(220, 235, 255, 90));
            });

            // Vraies formes sur les photos
            Save("Views/Photo/photo_mimic.png", 256, 256, 2, c =>
            {
                c.Ellipse(64, 80, 30, 38, Rgba(20, 10, 25, 200));
                for (int i = 0; i < 6; i++) c.Line(64, 50, 20 + i * 18, 4 + (i % 2) * 10, Rgba(20, 10, 25, 220));
                c.Ellipse(50, 86, 6, 3, Rgb(255, 220, 40)); c.Ellipse(78, 86, 6, 3, Rgb(255, 220, 40));
                c.Ellipse(64, 58, 16, 7, Rgb(60, 0, 10));
                for (int x = 50; x < 79; x += 4) { c.Rect(x, 60, 2, 3, White); c.Rect(x + 1, 52, 2, 3, White); }
            });
            Save("Views/Photo/photo_zombie.png", 256, 256, 2, c =>
            {
                c.Ellipse(64, 80, 28, 36, Rgba(80, 140, 60, 170));
                c.Ellipse(50, 86, 5, 3, Rgb(220, 230, 200)); c.Ellipse(78, 86, 5, 3, Rgb(220, 230, 200));
                c.Ellipse(70, 64, 8, 5, Rgba(110, 20, 20, 220)); c.Ellipse(46, 100, 6, 4, Rgba(60, 90, 40, 220));
            });
            Save("Views/Photo/photo_parasite.png", 256, 256, 2, c =>
            {
                Color32 worm = Rgba(170, 60, 90, 230);
                for (int i = 0; i < 7; i++) c.Line(40 + i * 8, 40 + (i % 3) * 20, 46 + i * 7, 60 + (i % 2) * 30, worm);
                c.Ellipse(64, 70, 26, 30, Rgba(120, 40, 80, 70));
            });
            Save("Views/Photo/photo_double.png", 256, 256, 2, c =>
            {
                // Pas de visage : une surface lisse à la place.
                c.Ellipse(64, 80, 27, 35, Rgb(225, 200, 180));
                c.Line(40, 70, 88, 72, Rgba(150, 120, 110, 120));
            });
            Save("Views/Photo/photo_screamer.png", 256, 256, 2, c =>
            {
                c.Ellipse(64, 66, 20, 26, Rgb(25, 5, 10));
                c.Ellipse(64, 66, 14, 20, Rgb(90, 10, 20));
                c.Ellipse(50, 98, 5, 6, Rgb(10, 5, 10)); c.Ellipse(78, 98, 5, 6, Rgb(10, 5, 10));
            });
            Save("Views/Photo/photo_peddler.png", 256, 256, 2, c =>
            {
                c.Ellipse(64, 80, 30, 38, Rgba(10, 5, 15, 220));
                for (int i = 0; i < 5; i++) c.Ellipse(44 + i * 10, 84 + (i % 2) * 8, 2.5f, 2.5f, Rgb(250, 200, 80));
            });

            // Yeux rouges dans le noir (interrupteur)
            Save("UI/red_eyes.png", 12, 4, 1, c => { c.Rect(2, 1, 2, 2, Rgb(255, 40, 40)); c.Rect(8, 1, 2, 2, Rgb(255, 40, 40)); c.Set(2, 2, Rgb(255, 180, 180)); c.Set(8, 2, Rgb(255, 180, 180)); });

            // Bustes : le Colporteur (capuche, yeux luisants) et Maître Ferrand (l'huissier)
            Save("Portraits/bust_peddler.png", 256, 256, 2, c =>
            {
                Color32 cloak = Rgb(55, 45, 60);
                c.Ellipse(64, 30, 56, 28, cloak); c.Rect(8, 0, 112, 30, cloak);
                c.Ellipse(64, 84, 36, 44, cloak);
                c.Ellipse(64, 78, 24, 30, Rgb(15, 10, 20));
                c.Ellipse(54, 84, 3, 2, Rgb(250, 200, 80)); c.Ellipse(74, 84, 3, 2, Rgb(250, 200, 80));
                for (int i = 0; i < 4; i++) c.Rect(30 + i * 20, 10, 10, 14, i % 2 == 0 ? Rgb(200, 180, 140) : Rgb(140, 60, 60)); // lettres et colifichets
                c.Outline(Ink);
            });
            Save("Portraits/bust_bailiff.png", 256, 256, 2, c =>
            {
                Bust(c, Rgb(205, 200, 195), Rgb(35, 35, 40), Rgb(40, 40, 45), HairBald, false, variant: 4);
                c.Rect(26, 110, 76, 6, Rgb(30, 30, 35)); c.Ellipse(64, 118, 22, 9, Rgb(30, 30, 35)); // chapeau melon
                c.Ring(77, 85, 8, 7, 1.5f, Gold);
                c.Rect(52, 58, 24, 2, Ink); // bouche mince
                c.Outline(Ink);
            });

            // Lettre scellée (objet du Colporteur)
            Save("Items/item_letter.png", 32, 32, 1, c =>
            {
                c.Rect(3, 7, 26, 18, Rgb(235, 225, 195));
                c.Line(3, 24, 16, 14, Rgb(190, 175, 140)); c.Line(28, 24, 16, 14, Rgb(190, 175, 140));
                c.Ellipse(16, 14, 4, 4, Rgb(170, 20, 30)); c.Ellipse(16, 14, 2, 2, Rgb(210, 50, 50));
                c.Outline(Ink);
            });
        }

        /// <summary>Mobilier et détails de la boutique (Art/Props, pivot en bas) : rayons muraux, horloge, plantes…</summary>
        public static void RedrawShopDetails()
        {
            Save("Props/wall_shelf.png", 64, 40, 1, WallShelf);
            Save("Props/grandfather_clock.png", 16, 48, 1, GrandfatherClock);
            Save("Props/plant.png", 16, 32, 1, Plant);
            Save("Props/display_case.png", 48, 32, 1, DisplayCase);
            Save("Props/display_table.png", 48, 32, 1, DisplayTable);
            Save("Props/bookcase.png", 32, 56, 1, Bookcase);
            Save("Props/crate.png", 24, 24, 1, Crate);
            Save("Props/barrel.png", 16, 24, 1, Barrel);
            Save("Props/umbrella_stand.png", 12, 24, 1, UmbrellaStand);
            Save("Props/rug.png", 160, 48, 1, Rug);
            Save("Props/wall_painting.png", 24, 20, 1, WallPainting);
            Save("Props/wall_poster.png", 16, 20, 1, WallPoster);
        }

        private static void Goods(Pix c, int x0, int x1, int y, int seed)
        {
            Color32[] colors = { Rgb(200, 200, 210), Rgb(190, 80, 70), Rgb(90, 140, 200), Rgb(220, 190, 80), Rgb(120, 170, 100), Rgb(160, 110, 170), Rgb(200, 140, 90) };
            int k = seed;
            for (int x = x0; x < x1 - 3; )
            {
                Color32 g = colors[k++ % colors.Length];
                int w = 3 + k % 3, h = 4 + (k * 7) % 5;
                if (k % 4 == 0) { c.Ellipse(x + w / 2f, y + h / 2f, w / 2f + 0.5f, h / 2f, g); }
                else { c.Rect(x, y, w, h, g); c.Rect(x, y + h - 1, w, 1, Shade(g, 1.2f)); }
                x += w + 1;
            }
        }

        private static void WallShelf(Pix c)
        {
            Color32 wood = Rgb(110, 78, 52), dark = Rgb(70, 48, 32);
            c.Rect(2, 0, 60, 40, dark);
            c.Rect(0, 0, 3, 40, wood); c.Rect(61, 0, 3, 40, wood);
            for (int y = 2; y < 40; y += 13) { c.Rect(0, y, 64, 2, wood); Goods(c, 4, 60, y + 2, y); }
            c.Outline(Ink);
        }

        private static void GrandfatherClock(Pix c)
        {
            Color32 wood = Rgb(90, 55, 35);
            c.Rect(2, 0, 12, 48, wood);
            c.Rect(1, 40, 14, 8, Shade(wood, 1.15f));
            c.Ellipse(8, 41, 5, 5, Rgb(230, 220, 190));
            c.Line(8, 41, 8, 44, Ink); c.Line(8, 41, 10, 40, Ink);
            c.Rect(5, 8, 6, 24, Rgb(40, 30, 25));
            c.Rect(7, 16, 2, 14, Gold); c.Ellipse(8, 15, 2, 2, Gold);
            c.Rect(2, 0, 12, 3, Shade(wood, 0.7f));
            c.Outline(Ink);
        }

        private static void Plant(Pix c)
        {
            c.Rect(4, 0, 8, 9, Rgb(170, 90, 60));
            c.Rect(3, 8, 10, 2, Rgb(190, 105, 70));
            Color32 leaf = Rgb(70, 140, 70), light = Rgb(110, 180, 90);
            c.Ellipse(8, 16, 6, 5, leaf); c.Ellipse(4, 21, 3, 5, leaf); c.Ellipse(12, 22, 3, 5, leaf); c.Ellipse(8, 26, 3, 5, leaf);
            c.Ellipse(6, 17, 2, 2, light); c.Ellipse(11, 22, 1.5f, 2, light); c.Ellipse(8, 27, 1.5f, 2, light);
            c.Outline(Ink);
        }

        private static void DisplayCase(Pix c)
        {
            Color32 wood = Rgb(100, 68, 45), glass = Rgb(170, 210, 225);
            c.Rect(0, 0, 48, 14, wood);
            c.Rect(2, 2, 44, 10, Shade(wood, 0.85f));
            c.Rect(1, 14, 46, 16, glass);
            c.Rect(4, 16, 6, 6, Gold); c.Ellipse(20, 19, 3, 3, Rgb(90, 170, 230)); c.Rect(30, 16, 8, 4, Rgb(200, 200, 210)); c.Ellipse(42, 18, 2, 2, Rgb(200, 60, 70));
            c.Line(4, 28, 12, 20, Rgba(255, 255, 255, 170)); c.Line(26, 28, 32, 22, Rgba(255, 255, 255, 120));
            c.Rect(0, 29, 48, 3, wood);
            c.Outline(Ink);
        }

        private static void DisplayTable(Pix c)
        {
            Color32 wood = Rgb(130, 90, 60);
            c.Rect(2, 0, 3, 18, Shade(wood, 0.7f)); c.Rect(43, 0, 3, 18, Shade(wood, 0.7f));
            c.Rect(0, 16, 48, 4, wood);
            c.Rect(0, 20, 48, 10, Shade(wood, 1.2f));
            Goods(c, 4, 46, 22, 3);
            c.Outline(Ink);
        }

        private static void Bookcase(Pix c)
        {
            Color32 wood = Rgb(95, 62, 40);
            c.Rect(0, 0, 32, 56, wood);
            c.Rect(2, 2, 28, 52, Shade(wood, 0.6f));
            for (int y = 2; y < 54; y += 13)
            {
                c.Rect(0, y, 32, 2, wood);
                Color32[] books = { Rgb(150, 40, 40), Rgb(40, 80, 140), Rgb(60, 120, 60), Rgb(170, 140, 60), Rgb(110, 60, 120) };
                for (int x = 3, k = y; x < 29; x += 3, k++) c.Rect(x, y + 2, 2, 7 + k % 3, books[k % books.Length]);
            }
            c.Outline(Ink);
        }

        private static void Crate(Pix c)
        {
            Color32 wood = Rgb(150, 110, 65);
            c.Rect(0, 0, 24, 24, wood);
            for (int y = 0; y < 24; y += 6) c.Rect(0, y, 24, 1, Shade(wood, 0.7f));
            c.Line(1, 1, 22, 22, Shade(wood, 0.75f)); c.Line(2, 1, 22, 21, Shade(wood, 0.75f));
            c.Rect(0, 22, 24, 2, Shade(wood, 1.2f));
            c.Outline(Ink);
        }

        private static void Barrel(Pix c)
        {
            Color32 wood = Rgb(120, 80, 50);
            c.Ellipse(8, 12, 8, 12, wood);
            c.Rect(0, 5, 16, 2, Rgb(90, 90, 95)); c.Rect(0, 17, 16, 2, Rgb(90, 90, 95));
            c.Ellipse(8, 22, 6, 2, Shade(wood, 1.2f));
            c.Rect(5, 2, 1, 20, Shade(wood, 0.8f)); c.Rect(10, 2, 1, 20, Shade(wood, 0.8f));
            c.Outline(Ink);
        }

        private static void UmbrellaStand(Pix c)
        {
            c.Rect(2, 0, 8, 12, Rgb(60, 60, 75));
            c.Line(4, 12, 3, 23, Rgb(40, 40, 50)); c.Ellipse(3, 22, 2, 1.5f, Rgb(150, 40, 50));
            c.Line(8, 12, 9, 21, Rgb(40, 40, 50)); c.Ellipse(9, 21, 2, 1.5f, Rgb(40, 60, 120));
            c.Outline(Ink);
        }

        private static void Rug(Pix c)
        {
            Color32 red = Rgb(110, 40, 45), border = Rgb(170, 130, 60), dark = Rgb(80, 28, 34);
            c.Rect(0, 0, 160, 48, border);
            c.Rect(3, 3, 154, 42, red);
            for (int x = 10; x < 150; x += 20)
                for (int i = 0; i < 8; i++) { c.Set(x + i, 24 + i, dark); c.Set(x + i, 24 - i, dark); c.Set(x + 16 - i, 24 + i, dark); c.Set(x + 16 - i, 24 - i, dark); }
            for (int x = 1; x < 160; x += 3) { c.Set(x, 0, Shade(border, 0.8f)); c.Set(x, 47, Shade(border, 0.8f)); }
        }

        private static void WallPainting(Pix c)
        {
            c.Rect(0, 0, 24, 20, Gold);
            c.Rect(2, 2, 20, 16, Rgb(60, 80, 90));
            c.Rect(2, 2, 20, 6, Rgb(70, 100, 60));
            c.Ellipse(16, 13, 3, 3, Rgb(230, 220, 170));
            c.Outline(Ink);
        }

        private static void WallPoster(Pix c)
        {
            c.Rect(0, 0, 16, 20, Rgb(230, 220, 190));
            c.Rect(2, 12, 12, 6, Rgb(150, 40, 40));
            for (int y = 3; y < 11; y += 2) c.Rect(2, y, 12, 1, Rgb(120, 110, 100));
            c.Outline(Ink);
        }

        /// <summary>Outils de fouille (loupe, halo UV), cadenas des outils verrouillés, ombre du mimic.</summary>
        public static void RedrawSearchArt()
        {
            Save("UI/lens_magnifier.png", 64, 64, 1, c =>
            {
                c.Ring(32, 32, 30, 30, 3f, Rgb(120, 85, 50));
                c.Ring(32, 32, 27, 27, 1f, Rgb(220, 200, 150));
                c.Ellipse(32, 32, 26, 26, Rgba(200, 230, 255, 35));
                c.Line(18, 46, 24, 50, Rgba(255, 255, 255, 140)); c.Line(16, 42, 20, 46, Rgba(255, 255, 255, 110));
            });
            Save("UI/lens_uv.png", 64, 64, 1, c =>
            {
                for (int r = 31; r > 0; r -= 2) c.Ellipse(32, 32, r, r, Rgba(150, 80, 255, Mathf.RoundToInt(Mathf.Lerp(90, 10, r / 31f))));
                c.Ring(32, 32, 31, 31, 1f, Rgba(190, 140, 255, 160));
            });
            Save("UI/icon_lock.png", 12, 12, 1, c =>
            {
                c.Ring(6, 8, 3, 3.5f, 1.2f, Rgb(170, 170, 180));
                c.Rect(2, 1, 8, 6, Gold);
                c.Rect(5, 3, 2, 2, Ink);
                c.Outline(Ink);
            });
            Save("Views/mimic_shadow.png", 256, 256, 2, c =>
            {
                // Ombre projetée sur le mur derrière le client : trop grande, avec des bras griffus.
                Color32 shade = Rgba(10, 5, 15, 255);
                c.Ellipse(64, 70, 30, 40, shade);
                c.Ellipse(64, 118, 12, 10, shade);
                for (int i = 0; i < 3; i++)
                {
                    c.Line(36, 70 - i, 6, 100 - i * 6, shade); c.Line(37, 70 - i, 7, 100 - i * 6, shade);
                    c.Line(92, 70 - i, 122, 100 - i * 6, shade); c.Line(91, 70 - i, 121, 100 - i * 6, shade);
                }
                c.Line(58, 124, 50, 127, shade); c.Line(70, 124, 78, 127, shade);
                c.Ellipse(58, 104, 2, 1.5f, Rgba(230, 200, 40, 255)); c.Ellipse(70, 104, 2, 1.5f, Rgba(230, 200, 40, 255));
            });
        }

        // ================================================================ Visuels de finition

        /// <summary>
        /// Revolver de la vue vendeur, réactions du vendeur, silhouettes des boss en boutique, curseur,
        /// et grandes images d'examen des 13 objets (Art/Items/Examine, 128×128, alignées sur les indices ×4).
        /// </summary>
        public static void RedrawPolishArt()
        {
            Directory.CreateDirectory(Path.GetFullPath(Root + "Views/Revolver"));
            Save("Views/Revolver/revolver_idle_0.png", 128, 64, 2, c => Revolver(c, 0, 0, false, 0));
            Save("Views/Revolver/revolver_idle_1.png", 128, 64, 2, c => Revolver(c, 0, 1, false, 0));
            Save("Views/Revolver/revolver_fire_0.png", 128, 64, 2, c => Revolver(c, 0, 0, false, 2));
            Save("Views/Revolver/revolver_fire_1.png", 128, 64, 2, c => Revolver(c, -2, 3, false, 1));
            Save("Views/Revolver/revolver_fire_2.png", 128, 64, 2, c => Revolver(c, -1, 1, false, 3));
            Save("Views/Revolver/revolver_reload.png", 128, 64, 2, c => Revolver(c, -2, -1, true, 0));

            PersonPainter seller = (c, l, r, a) => Person(c, Rgb(70, 90, 160), Rgb(60, 50, 45), Skin, Rgb(80, 50, 30), 0, true, false, l, r, a);
            Save("Characters/Anim/seller_hurt_0.png", 32, 64, 1, c => Squash(c, p => seller(p, 0, 0, 0), 0.95f, -3));
            Save("Characters/Anim/seller_hurt_1.png", 32, 64, 1, c => Bob(c, p => seller(p, 0, 0, 0), 2));
            Save("Characters/Anim/seller_shoot_0.png", 32, 64, 1, c => { seller(c, 0, 0, 0); SellerGunArm(c, false); });
            Save("Characters/Anim/seller_shoot_1.png", 32, 64, 1, c => { seller(c, 0, 0, 0); SellerGunArm(c, true); });

            Save("Characters/boss_collector_shop.png", 32, 64, 1, c => BossShop(c, 0));
            Save("Characters/boss_mist_lady_shop.png", 32, 64, 1, c => BossShop(c, 1));
            Save("Characters/boss_frost_merchant_shop.png", 32, 64, 1, c => BossShop(c, 2));
            Save("Characters/boss_snow_thing_shop.png", 32, 64, 1, c => BossShop(c, 3));
            Save("Characters/boss_bloom_shop.png", 32, 64, 1, c => BossShop(c, 4));
            Save("Characters/boss_landlord_shop.png", 32, 64, 1, c => BossShop(c, 5));

            Directory.CreateDirectory(Path.GetFullPath("Assets/Cursor"));
            SaveRaw("Assets/Cursor/cursor.png", 32, 32, CursorArrow);

            Directory.CreateDirectory(Path.GetFullPath(Root + "Items/Examine"));
            var icons = new System.Collections.Generic.Dictionary<string, Action<Pix>>
            {
                { "watch", Watch }, { "radio", Radio }, { "camera", CameraIcon }, { "gameboy", Handheld }, { "ring", Ring },
                { "mirror", Mirror }, { "bag", Bag }, { "musicbox", MusicBox }, { "headphones", Headphones }, { "piano", Piano },
                { "keyboard", Keyboard }, { "mouse", MouseIcon }, { "computer", Computer },
            };
            foreach (var pair in icons)
            {
                Action<Pix> icon = pair.Value;
                Save("Items/Examine/examine_" + pair.Key + ".png", 128, 128, 1, c => ExamineFromIcon(c, icon));
            }
        }

        /// <summary>Revolver vu de profil (64×32), canon vers la droite. flash : 0 aucun, 1 fumée, 2 flamme, 3 fumée légère.</summary>
        private static void Revolver(Pix c, int dx, int dy, bool cylinderOut, int flash)
        {
            Color32 metal = Rgb(78, 80, 92), light = Rgb(140, 145, 160), dark = Rgb(45, 46, 55), wood = Rgb(120, 70, 40);
            int ox = 8 + dx, oy = 4 + dy;
            for (int y = 0; y < 13; y++) c.Rect(ox + 1 + (12 - y) / 3, oy + y, 8, 1, y % 4 == 0 ? Shade(wood, 0.8f) : wood); // crosse
            c.Rect(ox + 3, oy + 4, 1, 6, Shade(wood, 1.25f));
            c.Rect(ox + 8, oy + 11, 12, 11, metal);                       // carcasse
            c.Rect(ox + 8, oy + 21, 12, 1, light);
            c.Ring(ox + 14, oy + 9, 4, 3.5f, 1.2f, dark);                 // pontet
            c.Rect(ox + 14, oy + 8, 1, 3, dark);                          // détente
            c.Rect(ox + 5, oy + 20, 4, 4, dark);                          // chien
            c.Rect(ox + 20, oy + 15, 30, 5, metal);                       // canon
            c.Rect(ox + 20, oy + 19, 30, 1, light);
            c.Rect(ox + 20, oy + 15, 30, 1, dark);
            c.Rect(ox + 48, oy + 20, 2, 2, dark);                         // guidon
            int cy = cylinderOut ? oy + 4 : oy + 13;
            c.Rect(ox + 10, cy, 10, 8, Shade(metal, 1.1f));               // barillet
            for (int x = ox + 11; x < ox + 20; x += 3) c.Rect(x, cy + 1, 1, 6, dark);
            if (cylinderOut) for (int x = ox + 11; x < ox + 20; x += 3) c.Ellipse(x + 1, cy + 4, 1.2f, 1.2f, Ink);
            c.Outline(Ink);
            int mx = ox + 51, my = oy + 17;
            if (flash == 2)
            {
                c.Ellipse(mx + 5, my, 6, 4, Rgb(255, 200, 60));
                c.Ellipse(mx + 4, my, 3.5f, 2.5f, Rgb(255, 250, 220));
                c.Line(mx, my, mx + 12, my + 5, Rgb(255, 220, 90)); c.Line(mx, my, mx + 12, my - 5, Rgb(255, 220, 90));
            }
            else if (flash == 1 || flash == 3)
            {
                Color32 smoke = Rgba(200, 200, 205, flash == 1 ? 180 : 100);
                c.Ellipse(mx + 3, my + 3, 3, 3, smoke); c.Ellipse(mx + 7, my + 6, 2.5f, 2.5f, smoke);
            }
        }

        /// <summary>Bras du vendeur tendu vers le comptoir (à gauche), revolver au poing ; flash = coup de feu.</summary>
        private static void SellerGunArm(Pix c, bool flash)
        {
            Color32 sleeve = Rgb(70, 90, 160);
            c.Rect(1, 34, 9, 3, sleeve);
            c.Rect(0, 33, 3, 4, Skin);
            c.Rect(0, 37, 4, 2, Rgb(70, 72, 82));
            if (flash) { c.Set(0, 39, Rgb(255, 230, 120)); c.Set(1, 40, Rgb(255, 200, 60)); }
        }

        /// <summary>Silhouette d'un boss déguisé en boutique : un client… presque normal.</summary>
        private static void BossShop(Pix c, int boss)
        {
            switch (boss)
            {
                case 0: // Collecteur : manteau long, haut-de-forme, monocle
                    Person(c, Rgb(45, 40, 50), Rgb(40, 36, 44), Rgb(175, 170, 165), Rgb(40, 36, 44), 0, false, false);
                    c.Rect(8, 6, 17, 14, Rgb(45, 40, 50));
                    c.Rect(9, 56, 14, 2, Rgb(30, 26, 34)); c.Rect(11, 57, 10, 7, Rgb(30, 26, 34)); c.Rect(11, 58, 10, 1, Rgb(130, 30, 40));
                    c.Set(19, 49, Gold); c.Set(19, 48, Gold);
                    break;
                case 1: // Dame des Brumes : voile gris translucide, brume aux pieds
                    Person(c, Rgb(90, 95, 115), Rgb(80, 85, 105), Rgb(215, 220, 228), Rgb(150, 150, 170), 0, false, false);
                    c.Ellipse(16, 50, 9, 10, Rgba(170, 170, 190, 150));
                    c.Ellipse(16, 2, 14, 3, Rgba(200, 200, 215, 170));
                    break;
                case 2: // Marchand de Givre : peau bleutée, barbe de givre
                    Person(c, Rgb(60, 90, 150), Rgb(50, 70, 120), Rgb(175, 210, 240), Rgb(235, 245, 255), 0, false, false);
                    c.Rect(12, 41, 9, 4, Rgb(240, 250, 255));
                    c.Set(9, 39, Rgb(200, 235, 255)); c.Set(23, 39, Rgb(200, 235, 255));
                    break;
                case 3: // Chose sous la Neige : bien trop large sous son manteau
                    Person(c, Rgb(110, 100, 90), Rgb(70, 65, 60), Rgb(220, 215, 210), Rgb(230, 230, 235), 0, false, false);
                    c.Rect(3, 16, 26, 25, Rgb(110, 100, 90));
                    c.Rect(3, 38, 26, 4, Rgb(235, 235, 240));
                    c.Set(13, 50, Rgb(200, 30, 40)); c.Set(19, 50, Rgb(200, 30, 40));
                    break;
                case 4: // Floraison : teint verdâtre, fleurs dans les cheveux
                    Person(c, Rgb(70, 110, 50), Rgb(60, 80, 45), Rgb(170, 200, 140), Rgb(90, 130, 60), 0, false, false);
                    c.Rect(10, 57, 3, 3, Rgb(250, 120, 180)); c.Rect(19, 58, 3, 3, Rgb(250, 120, 180)); c.Set(11, 58, Gold); c.Set(20, 59, Gold);
                    break;
                default: // Propriétaire : costume noir, cravate rouge, petites cornes, yeux rouges
                    Person(c, Rgb(30, 30, 38), Rgb(28, 28, 34), Rgb(220, 180, 150), Rgb(40, 35, 35), 0, false, false);
                    c.Rect(15, 22, 3, 16, Rgb(170, 20, 30));
                    c.Set(10, 58, Ink); c.Set(10, 59, Ink); c.Set(22, 58, Ink); c.Set(22, 59, Ink);
                    c.Rect(12, 49, 2, 2, Rgb(220, 30, 30)); c.Rect(18, 49, 2, 2, Rgb(220, 30, 30));
                    break;
            }
            c.Outline(Ink);
        }

        /// <summary>Curseur : flèche crème au contour sombre (pointe en haut à gauche).</summary>
        private static void CursorArrow(Pix c)
        {
            Color32 fill = Rgb(245, 235, 210), shade = Rgb(205, 185, 150);
            // Triangle de la pointe (rangée i = i+1 pixels de large), puis la queue en biais.
            for (int i = 0; i < 12; i++) c.Rect(1, 30 - i, i < 11 ? i + 1 : 5, 1, i > 7 ? shade : fill);
            for (int i = 0; i < 7; i++) c.Rect(5 + i / 2, 18 - i, 3, 1, i > 3 ? shade : fill);
            c.Outline(Ink);
        }

        /// <summary>Image d'examen 128×128 : l'icône agrandie ×4, avec un relief (bords éclairés / ombrés) et du grain.</summary>
        private static void ExamineFromIcon(Pix c, Action<Pix> icon)
        {
            var small = new Pix(32, 32);
            icon(small);
            var random = new System.Random(12345);
            for (int y = 0; y < 128; y++)
                for (int x = 0; x < 128; x++)
                {
                    Color32 p = small.Get(x / 4, y / 4);
                    if (p.a == 0) continue;
                    bool isInk = p.r == Ink.r && p.g == Ink.g && p.b == Ink.b;
                    float f = 1f;
                    if (!isInk)
                    {
                        int lx = x % 4, ly = y % 4;
                        bool edgeTop = small.Get(x / 4, y / 4 + 1).a == 0 || IsInk(small.Get(x / 4, y / 4 + 1));
                        bool edgeLeft = small.Get(x / 4 - 1, y / 4).a == 0 || IsInk(small.Get(x / 4 - 1, y / 4));
                        bool edgeBottom = small.Get(x / 4, y / 4 - 1).a == 0 || IsInk(small.Get(x / 4, y / 4 - 1));
                        bool edgeRight = small.Get(x / 4 + 1, y / 4).a == 0 || IsInk(small.Get(x / 4 + 1, y / 4));
                        if ((edgeTop && ly == 3) || (edgeLeft && lx == 0)) f = 1.18f;
                        if ((edgeBottom && ly == 0) || (edgeRight && lx == 3)) f = 0.8f;
                        f *= 1f + (float)(random.NextDouble() - 0.5) * 0.08f;
                    }
                    c.Set(x, y, Shade(p, f));
                }
            // Reflet diagonal discret
            for (int i = 0; i < 128; i++)
                for (int w = 0; w < 3; w++)
                {
                    int x = 20 + i, y = 108 - i + w;
                    if (x >= 128 || y < 0) continue;
                    Color32 p = c.Get(x, y);
                    if (p.a > 0 && !IsInk(p)) c.Set(x, y, Shade(p, 1.12f));
                }
        }

        private static bool IsInk(Color32 p) => p.r == Ink.r && p.g == Ink.g && p.b == Ink.b;

        /// <summary>Écrit une image hors du dossier d'art (ex. curseur, qui ne doit pas être un sprite).</summary>
        private static void SaveRaw(string assetPath, int width, int height, Action<Pix> paint)
        {
            var pix = new Pix(width, height);
            paint(pix);
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pix.P);
            texture.Apply();
            File.WriteAllBytes(Path.GetFullPath(assetPath), texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        }

        /// <summary>Bustes des 4 clients réguliers (différents des bustes tirés au hasard).</summary>
        public static void RedrawRegularBusts()
        {
            Save("Portraits/bust_regular_lenoir.png", 256, 256, 2, c => Bust(c, Rgb(235, 205, 185), Rgb(110, 60, 120), Rgb(205, 205, 215), HairBun, true, earrings: true, variant: 10));
            Save("Portraits/bust_regular_theo.png", 256, 256, 2, c => Bust(c, Rgb(215, 170, 130), Rgb(60, 120, 70), Rgb(90, 200, 120), HairSpiky, false, variant: 7));
            Save("Portraits/bust_regular_garnier.png", 256, 256, 2, c => Bust(c, Rgb(220, 180, 150), Rgb(70, 55, 45), Rgb(235, 235, 235), HairBald, true, beard: true, variant: 4));
            Save("Portraits/bust_regular_lucie.png", 256, 256, 2, c => Bust(c, Rgb(245, 210, 185), Rgb(40, 70, 110), Rgb(200, 80, 40), HairLong, false, variant: 1));
        }

        /// <summary>Images des nouvelles mécaniques : symbole de la caméra, indices d'objet mimic.</summary>
        public static void RedrawMechanicsArt()
        {
            Save("UI/camera_mark.png", 16, 16, 1, c =>
            {
                c.Ellipse(8, 8, 7, 4.5f, White);
                c.Ellipse(8, 8, 3, 3, Rgb(200, 30, 40));
                c.Ellipse(8, 8, 1.2f, 1.2f, Ink);
                c.Set(7, 10, White);
                c.Outline(Ink);
            });
            Save("Clues/clue_mimic_eye.png", 32, 32, 1, c =>
            {
                // Un œil qui s'ouvre au milieu de l'objet.
                c.Ellipse(16, 15, 6, 3.5f, Rgb(250, 240, 200));
                c.Ellipse(16, 15, 2.5f, 2.5f, Rgb(230, 190, 30));
                c.Rect(16, 13, 1, 5, Ink);
                c.Line(9, 15, 12, 18, Rgb(150, 30, 40)); c.Line(23, 15, 20, 18, Rgb(150, 30, 40));
                c.Outline(Rgb(90, 20, 30));
            });
            Save("Clues/clue_mimic_teeth.png", 32, 32, 1, c =>
            {
                // Sous la lampe UV : une rangée de dents qui luisent le long d'une fente.
                Color32 glow = Rgb(150, 255, 210);
                c.Rect(5, 10, 22, 1, Rgba(120, 255, 200, 120));
                for (int x = 6; x < 26; x += 3) { c.Rect(x, 11, 2, 3, glow); c.Rect(x + 1, 7, 2, 3, glow); }
            });
        }

        /// <summary>Projectiles propres à chaque boss (16×16, en couleurs : la teinte du boss doit rester blanche).</summary>
        public static void RedrawBossProjectiles()
        {
            Save("UI/proj_coin.png", 16, 16, 1, c => { c.Ellipse(8, 8, 6, 6, Shade(Gold, 0.75f)); c.Ellipse(7.5f, 8.5f, 5.5f, 5.5f, Gold); c.Rect(7, 5, 2, 6, Shade(Gold, 0.6f)); c.Set(5, 11, White); c.Outline(Ink); });
            Save("UI/proj_mist.png", 16, 16, 1, c => { c.Ellipse(8, 8, 7, 5, Rgba(170, 165, 200, 120)); c.Ellipse(7, 9, 5, 4, Rgba(200, 195, 225, 190)); c.Ellipse(6, 9, 2.5f, 2, Rgb(235, 230, 250)); });
            Save("UI/proj_icicle.png", 16, 16, 1, c => { for (int y = 1; y < 15; y++) { int w = Math.Max(1, (15 - y) / 3); c.Rect(8 - w / 2, y, w, 1, Rgb(170, 215, 245)); } c.Rect(7, 8, 1, 6, White); c.Outline(Rgb(40, 70, 120)); });
            Save("UI/proj_snowball.png", 16, 16, 1, c => { c.Ellipse(8, 8, 6, 6, Rgb(225, 230, 240)); c.Ellipse(7, 9, 4, 4, Rgb(250, 252, 255)); c.Set(10, 5, Rgb(190, 200, 215)); c.Outline(Rgb(90, 100, 130)); });
            Save("UI/proj_petal.png", 16, 16, 1, c => { c.Ellipse(8, 8, 4, 6, Rgb(245, 120, 175)); c.Ellipse(7, 9, 2, 4, Rgb(255, 180, 210)); c.Rect(8, 2, 1, 3, Rgb(90, 140, 60)); c.Outline(Rgb(120, 40, 80)); });
            Save("UI/proj_contract.png", 16, 16, 1, c => { c.Rect(3, 2, 10, 12, Rgb(240, 232, 210)); for (int y = 5; y < 13; y += 2) c.Rect(5, y, 6, 1, Rgb(150, 140, 130)); c.Ellipse(10, 4, 2, 2, Rgb(190, 20, 30)); c.Outline(Ink); });
        }

        /// <summary>Murs des 6 mois (tuiles 16×16) : briques teintées + décoration de saison.</summary>
        public static void RedrawSeasonWalls()
        {
            Save("Tiles/wall_autumn.png", 16, 16, 1, c => SeasonBricks(c, Rgb(96, 58, 52), Rgb(110, 68, 58), Rgb(55, 36, 36), 0));
            Save("Tiles/wall_late_autumn.png", 16, 16, 1, c => SeasonBricks(c, Rgb(70, 60, 62), Rgb(80, 69, 70), Rgb(42, 36, 40), 1));
            Save("Tiles/wall_early_winter.png", 16, 16, 1, c => SeasonBricks(c, Rgb(70, 68, 92), Rgb(80, 78, 104), Rgb(46, 44, 62), 2));
            Save("Tiles/wall_deep_winter.png", 16, 16, 1, c => SeasonBricks(c, Rgb(66, 70, 96), Rgb(76, 80, 108), Rgb(44, 46, 64), 3));
            Save("Tiles/wall_spring.png", 16, 16, 1, c => SeasonBricks(c, Rgb(74, 62, 82), Rgb(86, 72, 94), Rgb(48, 40, 54), 4));
            Save("Tiles/wall_summer.png", 16, 16, 1, c => SeasonBricks(c, Rgb(120, 90, 72), Rgb(134, 102, 82), Rgb(80, 60, 50), 5));
        }

        /// <summary>
        /// Briques + saison : 0 feuilles mortes de lierre, 1 traînées d'humidité, 2 givre, 3 neige et glaçons,
        /// 4 mousse et lierre vert, 5 briques décolorées par le soleil.
        /// </summary>
        private static void SeasonBricks(Pix c, Color32 brick, Color32 light, Color32 mortar, int season)
        {
            c.Rect(0, 0, 16, 16, mortar);
            for (int row = 0; row < 4; row++)
            {
                int y = row * 4 + 1, offset = row % 2 == 0 ? 0 : 4;
                for (int x = -8 + offset; x < 16; x += 8)
                {
                    Color32 b = (row + x / 8) % 2 == 0 ? brick : light;
                    if (season == 5 && (row + x) % 3 == 0) b = Shade(b, 1.15f);
                    c.Rect(x + 1, y, 7, 3, b);
                    c.Set(x + 2, y + 2, Shade(b, 1.2f));
                }
            }
            switch (season)
            {
                case 0: // lierre aux feuilles rousses
                    Color32 stem = Rgb(70, 50, 30), leafA = Rgb(200, 100, 40), leafB = Rgb(230, 150, 50);
                    c.Line(3, 15, 5, 8, stem); c.Line(5, 8, 4, 2, stem);
                    c.Set(2, 12, leafA); c.Set(6, 11, leafB); c.Set(6, 10, leafA); c.Set(3, 6, leafB); c.Set(5, 4, leafA); c.Set(3, 3, leafA);
                    c.Set(12, 0, leafB); c.Set(13, 0, leafA);
                    break;
                case 1: // humidité
                    Color32 damp = Rgba(20, 30, 40, 90);
                    c.Rect(10, 0, 1, 12, damp); c.Rect(11, 3, 1, 7, damp); c.Rect(4, 6, 1, 6, damp);
                    c.Set(10, 0, Rgb(90, 110, 120));
                    break;
                case 2: // givre sur le haut des briques
                    Color32 frost = Rgb(200, 215, 235);
                    for (int row = 0; row < 4; row++) for (int x = (row % 2) * 3; x < 16; x += 5) c.Set(x, row * 4 + 3, frost);
                    c.Set(7, 8, White); c.Set(13, 14, White);
                    break;
                case 3: // neige sur les joints et glaçons
                    Color32 snow = Rgb(235, 240, 250), ice = Rgb(180, 210, 240);
                    for (int row = 0; row < 4; row++) c.Rect(0, row * 4, 16, 1, snow);
                    c.Rect(3, 14, 1, 2, ice); c.Rect(9, 13, 1, 3, ice); c.Rect(14, 10, 1, 2, ice); c.Rect(6, 6, 1, 2, ice);
                    break;
                case 4: // mousse et lierre vert
                    Color32 moss = Rgb(80, 130, 60), leaf = Rgb(110, 170, 70);
                    c.Rect(0, 0, 16, 1, moss); c.Rect(3, 4, 3, 1, moss); c.Rect(10, 8, 2, 1, moss);
                    c.Line(12, 15, 13, 9, Rgb(60, 90, 40));
                    c.Set(11, 13, leaf); c.Set(14, 12, leaf); c.Set(12, 10, leaf); c.Set(14, 9, leaf);
                    c.Set(2, 1, Rgb(240, 220, 120)); // petite fleur
                    break;
                default: // soleil : fissures sèches
                    c.Line(5, 9, 7, 7, Shade(brick, 0.7f)); c.Set(12, 2, Shade(brick, 0.7f));
                    break;
            }
        }

        private static void Concrete(Pix c)
        {
            Color32 baseColor = Rgb(60, 52, 48);
            c.Rect(0, 0, 16, 16, baseColor);
            int[] specks = { 2, 3, 7, 1, 12, 5, 4, 10, 9, 13, 14, 8, 1, 14, 11, 11 };
            for (int i = 0; i < specks.Length; i += 2) c.Set(specks[i], specks[i + 1], Shade(baseColor, i % 4 == 0 ? 1.25f : 0.8f));
            c.Line(3, 6, 6, 8, Shade(baseColor, 0.7f)); c.Line(6, 8, 7, 11, Shade(baseColor, 0.7f));
        }

        private static void Carpet(Pix c)
        {
            Color32 red = Rgb(150, 30, 35), dark = Rgb(115, 20, 28), gold = Rgb(200, 150, 60);
            c.Rect(0, 0, 16, 16, red);
            for (int i = 0; i < 8; i++)
            {
                c.Set(8 + i, i, dark); c.Set(8 - i, i, dark);
                c.Set(i, 8 + i, dark); c.Set(15 - i, 8 + i, dark);
            }
            c.Rect(7, 7, 2, 2, gold);
            c.Set(0, 0, gold); c.Set(15, 0, gold); c.Set(0, 15, gold); c.Set(15, 15, gold);
        }

        // ---------------------------------------------------------------- Mobilier

        /// <summary>Comptoir vu de dessus (3/4) : plateau en bois clair, caisse enregistreuse, sonnette, carnet.</summary>
        private static void Counter(Pix c)
        {
            Color32 frame = Rgb(100, 68, 45), top = Rgb(165, 125, 85), face = Rgb(120, 85, 55);
            c.Rect(0, 0, 32, 224, frame);
            c.Rect(0, 0, 32, 14, face);                                    // face avant (bas)
            for (int x = 3; x < 32; x += 7) c.Rect(x, 2, 1, 10, Shade(face, 0.75f));
            c.Rect(3, 16, 26, 205, top);                                   // plateau
            for (int x = 3; x < 29; x += 6) c.Rect(x, 16, 1, 205, Shade(top, 0.88f));
            for (int y = 30; y < 220; y += 23) c.Set(9 + (y % 3) * 6, y, Shade(top, 0.8f));
            c.Rect(3, 219, 26, 2, Shade(top, 1.12f));
            // Caisse enregistreuse
            c.Rect(6, 140, 20, 24, Rgb(70, 70, 80));
            c.Rect(8, 154, 16, 8, Rgb(40, 60, 50));
            c.Rect(10, 156, 8, 2, Rgb(120, 230, 140));
            for (int y = 143; y < 152; y += 3) for (int x = 9; x < 24; x += 4) c.Rect(x, y, 2, 2, Rgb(200, 200, 205));
            c.Rect(6, 136, 20, 4, Rgb(150, 150, 160));
            // Sonnette
            c.Ellipse(16, 106, 4, 3, Gold); c.Set(16, 110, Gold); c.Rect(12, 103, 9, 1, Shade(Gold, 0.7f));
            // Carnet et crayon
            c.Rect(8, 60, 14, 18, White); for (int y = 63; y < 76; y += 3) c.Rect(10, y, 10, 1, Rgb(150, 160, 190));
            c.Line(20, 58, 26, 70, Rgb(220, 180, 50));
            c.Outline(Ink);
        }

        /// <summary>Îlot d'étagères : dessus avec quelques objets, face avant à deux rayons garnis.</summary>
        private static void ShelfIsland(Pix c)
        {
            Color32 wood = Rgb(110, 78, 52), top = Rgb(150, 112, 78), shelf = Rgb(80, 56, 38);
            c.Rect(0, 0, 96, 31, wood);
            c.Rect(0, 31, 96, 17, top);
            c.Rect(0, 31, 96, 1, Shade(top, 1.15f));
            for (int x = 0; x < 96; x += 12) c.Rect(x, 32, 1, 16, Shade(top, 0.9f));
            // Objets posés sur le dessus
            c.Rect(8, 36, 10, 7, Rgb(170, 130, 90)); c.Rect(8, 42, 10, 1, Shade(Rgb(170, 130, 90), 1.2f));   // carton
            c.Ellipse(34, 40, 4, 3, Rgb(90, 140, 190));                                                     // globe
            c.Rect(50, 36, 6, 9, Rgb(200, 60, 60)); c.Rect(57, 36, 6, 7, Rgb(60, 120, 80));                   // livres
            c.Ellipse(78, 40, 5, 3, Gold);                                                                  // plateau doré
            // Face avant : deux rayons
            c.Rect(2, 2, 92, 27, shelf);
            c.Rect(2, 15, 92, 2, wood);
            Color32[] goods = { Rgb(200, 200, 210), Rgb(190, 80, 70), Rgb(90, 140, 200), Rgb(220, 190, 80), Rgb(120, 170, 100), Rgb(160, 110, 170) };
            int k = 0;
            for (int x = 5; x < 92; x += 8)
            {
                Color32 g = goods[k++ % goods.Length];
                int h1 = 6 + (x % 3) * 2, h2 = 5 + (x % 4);
                c.Rect(x, 17, 6, h1, g); c.Rect(x, 17 + h1 - 1, 6, 1, Shade(g, 1.2f));
                c.Rect(x + 1, 3, 5, h2, Shade(goods[(k + 2) % goods.Length], 0.95f));
            }
            c.Rect(0, 0, 3, 31, Shade(wood, 0.8f)); c.Rect(93, 0, 3, 31, Shade(wood, 0.8f));
            c.Outline(Ink);
        }

        private static void EntranceDoor(Pix c)
        {
            Color32 frame = Rgb(70, 45, 30), door = Rgb(120, 75, 45);
            c.Rect(0, 0, 16, 48, frame);
            c.Rect(2, 0, 12, 46, door);
            c.Rect(4, 26, 8, 14, Rgb(150, 190, 210));                       // vitre
            c.Rect(7, 26, 1, 14, Rgb(90, 70, 50)); c.Rect(4, 33, 8, 1, Rgb(90, 70, 50));
            c.Rect(5, 37, 2, 2, White);
            c.Rect(4, 6, 8, 14, Shade(door, 0.85f));                         // panneau
            c.Rect(11, 22, 2, 3, Gold);                                     // poignée
            c.Rect(5, 42, 6, 3, Rgb(230, 220, 170)); c.Rect(6, 43, 4, 1, Rgb(60, 120, 60)); // pancarte « ouvert »
        }

        private static void BackroomDoor(Pix c)
        {
            Color32 frame = Rgb(55, 40, 32), door = Rgb(85, 55, 40);
            c.Rect(0, 0, 32, 48, frame);
            c.Rect(3, 0, 26, 45, door);
            for (int x = 3; x < 29; x += 5) c.Rect(x, 0, 1, 45, Shade(door, 0.8f));
            c.Rect(3, 12, 26, 2, Rgb(90, 90, 95)); c.Rect(3, 34, 26, 2, Rgb(90, 90, 95)); // renforts métalliques
            c.Rect(9, 22, 14, 7, Rgb(200, 190, 160));                        // plaque « privé »
            c.Rect(11, 25, 10, 1, Rgb(150, 30, 30));
            c.Rect(24, 18, 3, 3, Rgb(150, 150, 155));                        // serrure
            c.Set(25, 19, Ink);
            c.Outline(Ink);
        }

        // ---------------------------------------------------------------- Vue vendeur (dessinées en 320×180 et 320×48)

        private static void CounterBackground(Pix c)
        {
            Color32 paper = Rgb(62, 50, 70), stripe = Rgb(55, 44, 62), wain = Rgb(80, 55, 40);
            c.Rect(0, 0, 320, 180, paper);
            for (int x = 0; x < 320; x += 12)
            {
                c.Rect(x, 0, 3, 180, stripe);
                for (int y = 70; y < 180; y += 18) c.Set(x + 7, y + (x / 12 % 2) * 9, Rgb(78, 64, 86)); // motif
            }
            // Lambris
            c.Rect(0, 0, 320, 64, wain);
            c.Rect(0, 62, 320, 3, Shade(wain, 1.3f));
            for (int x = 6; x < 320; x += 40) { c.Rect(x, 8, 32, 46, Shade(wain, 0.85f)); c.Rect(x + 2, 10, 28, 42, Shade(wain, 0.95f)); }
            // Étagères du fond (à gauche, derrière les commandes, et à droite)
            Color32 board = Rgb(110, 78, 52);
            int[] shelfY = { 92, 124, 156 };
            Color32[] goods = { Rgb(150, 140, 160), Rgb(140, 70, 65), Rgb(80, 110, 150), Rgb(170, 150, 80), Rgb(100, 130, 90) };
            foreach (int y in shelfY)
            {
                foreach (int x0 in new[] { 8, 230 })
                {
                    c.Rect(x0, y, 82, 3, board);
                    c.Rect(x0, y - 2, 82, 2, Shade(board, 0.6f));
                    for (int x = x0 + 3; x < x0 + 78; x += 9)
                    {
                        Color32 g = goods[(x + y) % goods.Length];
                        int h = 8 + (x * 7 + y) % 9;
                        if ((x + y) % 4 == 0) { c.Ellipse(x + 3, y + 3 + h / 3f, 3.5f, h / 3f, g); c.Rect(x + 2, y + 3 + h * 2 / 3, 3, 3, Shade(g, 0.7f)); }
                        else { c.Rect(x, y + 3, 7, h, g); c.Rect(x, y + 2 + h, 7, 1, Shade(g, 1.25f)); c.Rect(x + 5, y + 3, 2, h, Shade(g, 0.8f)); }
                    }
                }
            }
            // Horloge au mur
            c.Ellipse(160, 150, 13, 13, Rgb(120, 85, 55));
            c.Ellipse(160, 150, 10, 10, Rgb(225, 215, 190));
            c.Line(160, 150, 160, 157, Ink); c.Line(160, 150, 165, 147, Ink);
            c.Rect(158, 128, 4, 10, Rgb(120, 85, 55)); c.Ellipse(160, 126, 3, 3, Gold);
            // Cadre (portrait inquiétant)
            c.Rect(120, 96, 24, 30, Gold); c.Rect(122, 98, 20, 26, Rgb(40, 35, 45));
            c.Ellipse(132, 112, 6, 8, Rgb(90, 80, 85)); c.Rect(129, 113, 2, 2, Rgb(220, 200, 60)); c.Rect(134, 113, 2, 2, Rgb(220, 200, 60));
            // Lampe suspendue
            c.Rect(196, 150, 1, 30, Ink);
            c.Ellipse(196, 148, 9, 5, Rgb(60, 80, 60));
            c.Rect(187, 143, 19, 4, Rgb(60, 80, 60));
            c.Ellipse(196, 140, 4, 3, Rgb(255, 230, 150));
        }

        private static void CounterDesk(Pix c)
        {
            Color32 wood = Rgb(120, 85, 55), top = Rgb(165, 125, 85);
            c.Rect(0, 0, 320, 48, wood);
            c.Rect(0, 38, 320, 10, top);
            c.Rect(0, 47, 320, 1, Shade(top, 1.2f));
            c.Rect(0, 37, 320, 1, Shade(wood, 0.6f));
            for (int x = 0; x < 320; x += 24) c.Rect(x, 38, 1, 9, Shade(top, 0.88f));
            // Panneaux de la façade
            for (int x = 6; x < 320; x += 52)
            {
                c.Rect(x, 6, 44, 26, Shade(wood, 0.8f));
                c.Rect(x + 2, 8, 40, 22, Shade(wood, 0.95f));
                c.Rect(x + 2, 29, 40, 1, Shade(wood, 1.15f));
            }
            c.Rect(0, 0, 320, 3, Shade(wood, 0.6f));
        }

        /// <summary>Ombres, calques d'indices (sueur, peau verte) et indices sur les objets (abîmé, faux logo, marque UV).</summary>
        public static void RedrawOverlays()
        {
            Save("Characters/shadow.png", 24, 8, 1, c => ShadowSprite(c, false));
            Save("Characters/shadow_odd.png", 32, 16, 1, c => ShadowSprite(c, true));
            Save("Tells/tell_sweat.png", 256, 256, 2, TellSweat);
            Save("Tells/tell_green_skin.png", 256, 256, 2, TellGreenSkin);
            Save("Clues/clue_damage.png", 32, 32, 1, ClueDamage);
            Save("Clues/clue_fake_logo.png", 32, 32, 1, ClueFakeLogo);
            Save("Clues/clue_uv_mark.png", 32, 32, 1, ClueUvMark);
        }

        private static Color32 Rgba(int r, int g, int b, int a) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

        // ---------------------------------------------------------------- Ombres

        private static void ShadowSprite(Pix c, bool odd)
        {
            Color32 soft = Rgba(0, 0, 0, 55), mid = Rgba(0, 0, 0, 85), core = Rgba(0, 0, 0, 115);
            float cx = c.W / 2f, cy = odd ? 5f : c.H / 2f, rx = odd ? 11f : c.W / 2f, ry = odd ? 4f : c.H / 2f;
            c.Ellipse(cx, cy, rx, ry, soft);
            c.Ellipse(cx, cy, rx * 0.8f, ry * 0.75f, mid);
            c.Ellipse(cx, cy, rx * 0.55f, ry * 0.5f, core);
            if (!odd) return;
            // Ce qui projette cette ombre n'a pas une forme humaine : cornes, bras trop longs, griffes, tentacules.
            c.Line(11, 7, 7, 15, mid); c.Line(12, 7, 8, 15, mid);
            c.Line(21, 7, 25, 15, mid); c.Line(20, 7, 24, 15, mid);
            c.Rect(0, 3, 6, 2, mid); c.Set(0, 5, mid); c.Set(0, 1, mid); c.Set(1, 2, mid);
            c.Rect(26, 3, 6, 2, mid); c.Set(31, 5, mid); c.Set(31, 1, mid); c.Set(30, 2, mid);
            for (int i = 0; i < 4; i++) c.Rect(9 + i * 4, 0, 2, 2, mid);
        }

        // ---------------------------------------------------------------- Calques d'indices (128, agrandis ×2)

        /// <summary>Goutte de sueur (ronde en bas, pointue en haut), avec contour et reflet.</summary>
        private static void Drop(Pix c, int x, int y, int r)
        {
            Color32 water = Rgb(130, 195, 250), edge = Rgb(50, 110, 190);
            c.Ellipse(x, y, r + 1, r + 1, edge);
            for (int i = 0; i <= r + 2; i++) c.Rect(x - (r + 2 - i) / 2, y + r + i, Math.Max(1, r + 2 - i), 1, edge);
            c.Ellipse(x, y, r, r, water);
            for (int i = 0; i < r + 1; i++) c.Rect(x - (r - i) / 2, y + r + i - 1, Math.Max(1, r - i), 1, water);
            c.Set(x - r / 2, y, White);
            c.Set(x - r / 2, y + 1, White);
        }

        private static void TellSweat(Pix c)
        {
            Color32 shine = Rgba(255, 255, 255, 110);
            c.Rect(52, 96, 8, 1, shine); c.Rect(68, 97, 7, 1, shine); c.Rect(58, 93, 5, 1, shine);
            Drop(c, 47, 93, 3);
            Drop(c, 82, 92, 3);
            Drop(c, 65, 99, 2);
            Drop(c, 39, 76, 3);
            Drop(c, 88, 70, 2);
            Color32 trail = Rgba(140, 200, 255, 150);
            c.Rect(39, 64, 1, 8, trail); c.Rect(88, 60, 1, 7, trail); c.Rect(84, 86, 1, 6, trail);
        }

        private static void TellGreenSkin(Pix c)
        {
            Color32 tint = Rgba(80, 150, 60, 105), patch = Rgba(60, 110, 40, 140), vein = Rgba(40, 80, 50, 170);
            c.Ellipse(64, 80, 28, 36, tint);
            c.Ellipse(35, 80, 4, 7, tint);
            c.Ellipse(93, 80, 4, 7, tint);
            c.Rect(55, 34, 18, 12, tint);
            c.Ellipse(80, 66, 7, 5, patch);
            c.Ellipse(46, 104, 6, 4, patch);
            c.Ellipse(72, 98, 4, 3, patch);
            c.Ellipse(60, 40, 5, 3, patch);
            c.Line(44, 80, 40, 72, vein); c.Line(40, 72, 41, 66, vein);
            c.Line(84, 80, 88, 74, vein); c.Line(88, 74, 87, 68, vein); c.Line(88, 74, 91, 71, vein);
            c.Line(82, 104, 86, 96, vein); c.Line(86, 96, 89, 94, vein);
            c.Rect(46, 79, 10, 2, patch); c.Rect(72, 79, 10, 2, patch); // cernes
            c.Rect(46, 82, 10, 6, Clear); c.Rect(72, 82, 10, 6, Clear);  // yeux laissés intacts
            c.Rect(30, 102, 70, 20, Clear);                              // pas de voile sur les cheveux
        }

        // ---------------------------------------------------------------- Indices sur les objets (32×32, posés sur l'icône)

        private static void ClueDamage(Pix c)
        {
            Color32 crack = Rgb(25, 18, 18), light = Rgba(255, 255, 255, 140), chip = Rgb(120, 110, 100);
            c.Line(6, 26, 11, 20, crack); c.Line(11, 20, 10, 15, crack); c.Line(10, 15, 15, 10, crack); c.Line(15, 10, 14, 5, crack);
            c.Line(11, 20, 17, 19, crack); c.Line(17, 19, 20, 22, crack);
            c.Line(10, 15, 6, 12, crack);
            c.Line(7, 26, 12, 20, light); c.Line(11, 15, 16, 10, light);
            c.Rect(24, 25, 4, 3, chip); c.Rect(25, 24, 2, 1, chip); c.Set(23, 27, crack); c.Set(28, 24, crack);
            c.Line(20, 8, 27, 11, Rgba(240, 240, 240, 170)); c.Line(21, 6, 27, 9, Rgba(240, 240, 240, 120));
        }

        private static void ClueFakeLogo(Pix c)
        {
            // Étiquette de marque collée de travers, logo mal imprimé (lettres décalées, encre qui bave).
            Color32 label = Rgb(245, 235, 200), ink = Rgb(200, 30, 40), blur = Rgba(200, 30, 40, 110);
            for (int i = 0; i < 9; i++) c.Rect(17 + i / 3, 19 + i, 12, 1, label);
            c.Rect(19, 22, 2, 5, ink); c.Rect(19, 26, 4, 1, ink); c.Rect(19, 24, 3, 1, ink);
            c.Rect(24, 23, 2, 5, ink); c.Rect(24, 27, 4, 1, ink); c.Rect(24, 23, 4, 1, ink);
            c.Rect(21, 21, 3, 7, blur); c.Rect(26, 22, 3, 6, blur);
            c.Outline(Rgba(60, 40, 30, 200));
        }

        private static void ClueUvMark(Pix c)
        {
            // Symbole qui luit sous la lampe UV : un œil dans un cercle, avec un halo.
            Color32 glow = Rgb(150, 255, 210), halo = Rgba(120, 255, 200, 70), halo2 = Rgba(120, 255, 200, 35);
            c.Ellipse(16, 16, 13, 13, halo2);
            c.Ellipse(16, 16, 11, 11, halo);
            c.Ring(16, 16, 10, 10, 1.3f, glow);
            for (int x = 9; x <= 23; x++)
            {
                int h = (int)(4 * Math.Sin((x - 8) / 16.0 * Math.PI));
                c.Set(x, 16 + h, glow);
                c.Set(x, 16 - h, glow);
            }
            c.Ellipse(16, 16, 2.2f, 2.2f, glow);
            for (int i = 0; i < 8; i++)
            {
                double a = i * Math.PI / 4;
                c.Set(16 + (int)Math.Round(Math.Cos(a) * 13), 16 + (int)Math.Round(Math.Sin(a) * 13), glow);
            }
        }

        // ================================================================ Toile

        private static readonly Color32 Clear = new Color32(0, 0, 0, 0);
        private static readonly Color32 Ink = Rgb(28, 22, 32);
        private static readonly Color32 Skin = Rgb(232, 190, 150);
        private static readonly Color32 White = Rgb(245, 242, 235);
        private static readonly Color32 Gold = Rgb(230, 185, 60);

        private static Color32 Rgb(int r, int g, int b) => new Color32((byte)r, (byte)g, (byte)b, 255);

        private static Color32 Shade(Color32 c, float f) =>
            new Color32((byte)Mathf.Clamp(c.r * f, 0, 255), (byte)Mathf.Clamp(c.g * f, 0, 255), (byte)Mathf.Clamp(c.b * f, 0, 255), c.a);

        private sealed class Pix
        {
            public readonly int W, H;
            public readonly Color32[] P;

            public Pix(int w, int h)
            {
                W = w;
                H = h;
                P = new Color32[w * h];
            }

            public Color32 Get(int x, int y) => x < 0 || y < 0 || x >= W || y >= H ? Clear : P[y * W + x];

            public void Set(int x, int y, Color32 c)
            {
                if (x < 0 || y < 0 || x >= W || y >= H) return;
                Color32 under = P[y * W + x];
                // Couleur semi-transparente sur un pixel opaque : on la fond dedans (brume, halos).
                if (c.a > 0 && c.a < 255 && under.a == 255)
                {
                    c = Color32.Lerp(under, new Color32(c.r, c.g, c.b, 255), c.a / 255f);
                }
                P[y * W + x] = c;
            }

            public void Rect(int x, int y, int w, int h, Color32 c)
            {
                for (int j = y; j < y + h; j++)
                    for (int i = x; i < x + w; i++) Set(i, j, c);
            }

            public static bool InEllipse(float x, float y, float cx, float cy, float rx, float ry)
            {
                float dx = (x + 0.5f - cx) / rx, dy = (y + 0.5f - cy) / ry;
                return dx * dx + dy * dy <= 1f;
            }

            public void Ellipse(float cx, float cy, float rx, float ry, Color32 c)
            {
                for (int j = Mathf.FloorToInt(cy - ry); j <= Mathf.CeilToInt(cy + ry); j++)
                    for (int i = Mathf.FloorToInt(cx - rx); i <= Mathf.CeilToInt(cx + rx); i++)
                        if (InEllipse(i, j, cx, cy, rx, ry)) Set(i, j, c);
            }

            /// <summary>Anneau entre deux ellipses.</summary>
            public void Ring(float cx, float cy, float rx, float ry, float thickness, Color32 c)
            {
                for (int j = Mathf.FloorToInt(cy - ry); j <= Mathf.CeilToInt(cy + ry); j++)
                    for (int i = Mathf.FloorToInt(cx - rx); i <= Mathf.CeilToInt(cx + rx); i++)
                        if (InEllipse(i, j, cx, cy, rx, ry) && !InEllipse(i, j, cx, cy, rx - thickness, ry - thickness)) Set(i, j, c);
            }

            /// <summary>Ombre propre : assombrit le côté droit et le bas d'une forme d'une couleur donnée.</summary>
            public void ShadeEllipse(float cx, float cy, float rx, float ry, Color32 baseColor, float offset)
            {
                Color32 dark = Shade(baseColor, 0.78f);
                for (int j = 0; j < H; j++)
                    for (int i = 0; i < W; i++)
                    {
                        Color32 p = Get(i, j);
                        if (!p.Equals(baseColor) || !InEllipse(i, j, cx, cy, rx, ry)) continue;
                        if (!InEllipse(i, j, cx - offset, cy + offset * 0.6f, rx, ry)) Set(i, j, dark);
                    }
            }

            public void Line(int x0, int y0, int x1, int y1, Color32 c)
            {
                int dx = Math.Abs(x1 - x0), dy = -Math.Abs(y1 - y0), sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1, err = dx + dy;
                while (true)
                {
                    Set(x0, y0, c);
                    if (x0 == x1 && y0 == y1) break;
                    int e2 = 2 * err;
                    if (e2 >= dy) { err += dy; x0 += sx; }
                    if (e2 <= dx) { err += dx; y0 += sy; }
                }
            }

            /// <summary>Contour d'un pixel autour de tout ce qui est dessiné.</summary>
            public void Outline(Color32 c)
            {
                var copy = (Color32[])P.Clone();
                for (int j = 0; j < H; j++)
                    for (int i = 0; i < W; i++)
                    {
                        if (copy[j * W + i].a != 0) continue;
                        bool near = false;
                        for (int k = 0; k < 4 && !near; k++)
                        {
                            int x = i + (k == 0 ? 1 : k == 1 ? -1 : 0), y = j + (k == 2 ? 1 : k == 3 ? -1 : 0);
                            near = x >= 0 && y >= 0 && x < W && y < H && copy[y * W + x].a != 0;
                        }
                        if (near) P[j * W + i] = c;
                    }
            }
        }

        private static void Save(string relative, int width, int height, int scale, Action<Pix> paint)
        {
            var small = new Pix(width / scale, height / scale);
            paint(small);
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = small.P[(y / scale) * small.W + x / scale];
            texture.SetPixels32(pixels);
            texture.Apply();
            string assetPath = Root + relative;
            File.WriteAllBytes(Path.GetFullPath(assetPath), texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        }

        // ================================================================ Objets (32×32)

        private static void Watch(Pix c)
        {
            Color32 strap = Rgb(110, 70, 40);
            c.Rect(12, 1, 8, 9, strap);
            c.Rect(12, 22, 8, 9, strap);
            c.Rect(13, 3, 6, 1, Shade(strap, 0.7f));
            c.Rect(13, 27, 6, 1, Shade(strap, 0.7f));
            c.Ellipse(16, 16, 9, 9, Gold);
            c.ShadeEllipse(16, 16, 9, 9, Gold, 2);
            c.Ellipse(16, 16, 7, 7, White);
            c.Line(16, 16, 16, 21, Ink);
            c.Line(16, 16, 19, 14, Rgb(180, 40, 40));
            c.Set(16, 22, Ink); c.Set(22, 16, Ink); c.Set(16, 10, Ink); c.Set(10, 16, Ink);
            c.Rect(25, 15, 2, 3, Gold);
            c.Outline(Ink);
        }

        private static void Radio(Pix c)
        {
            Color32 body = Rgb(190, 110, 60);
            c.Line(22, 22, 28, 30, Rgb(160, 160, 170));
            c.Rect(3, 6, 26, 17, body);
            c.Rect(3, 6, 26, 3, Shade(body, 0.75f));
            c.Ellipse(11, 15, 6, 6, Rgb(70, 50, 40));
            for (int y = 10; y <= 20; y += 2)
                for (int x = 6; x <= 16; x += 2)
                    if (Pix.InEllipse(x, y, 11, 15, 5, 5)) c.Set(x, y, Rgb(140, 100, 70));
            c.Rect(19, 16, 8, 4, Rgb(230, 220, 170));
            c.Line(22, 16, 22, 19, Rgb(200, 40, 40));
            c.Ellipse(21, 11, 2, 2, Rgb(80, 70, 60));
            c.Ellipse(26, 11, 2, 2, Rgb(80, 70, 60));
            c.Rect(5, 4, 3, 2, Ink); c.Rect(24, 4, 3, 2, Ink);
            c.Outline(Ink);
        }

        private static void CameraIcon(Pix c)
        {
            Color32 body = Rgb(60, 60, 70);
            c.Rect(3, 7, 26, 16, body);
            c.Rect(3, 18, 26, 5, Rgb(150, 110, 70));
            c.Rect(6, 23, 7, 3, body);
            c.Rect(22, 23, 4, 2, Rgb(200, 60, 50));
            c.Ellipse(16, 14, 7, 7, Rgb(150, 150, 160));
            c.Ellipse(16, 14, 5, 5, Rgb(40, 50, 80));
            c.Ellipse(16, 14, 3, 3, Rgb(70, 110, 170));
            c.Rect(14, 15, 2, 2, White);
            c.Rect(23, 9, 4, 3, Rgb(230, 230, 200));
            c.Outline(Ink);
        }

        private static void Handheld(Pix c)
        {
            Color32 body = Rgb(195, 195, 190);
            c.Rect(8, 1, 16, 30, body);
            c.Rect(22, 1, 2, 30, Shade(body, 0.8f));
            c.Rect(10, 16, 12, 12, Rgb(90, 90, 100));
            c.Rect(11, 17, 10, 10, Rgb(140, 170, 80));
            c.Rect(12, 23, 4, 2, Rgb(90, 120, 50));
            c.Rect(11, 9, 6, 2, Ink); c.Rect(13, 7, 2, 6, Ink);
            c.Ellipse(19, 11, 1.6f, 1.6f, Rgb(170, 30, 70));
            c.Ellipse(21.5f, 13, 1.6f, 1.6f, Rgb(170, 30, 70));
            c.Rect(12, 4, 2, 1, Rgb(120, 120, 120)); c.Rect(16, 4, 2, 1, Rgb(120, 120, 120));
            c.Outline(Ink);
        }

        private static void Ring(Pix c)
        {
            c.Ring(16, 12, 10, 8, 3, Gold);
            c.ShadeEllipse(16, 12, 10, 8, Gold, 2);
            for (int y = 20; y <= 28; y++)
            {
                int half = y <= 24 ? y - 19 : 29 - y;
                c.Rect(16 - half, y, half * 2, 1, Rgb(90, 170, 230));
            }
            c.Rect(14, 25, 2, 2, White);
            c.Outline(Ink);
        }

        private static void Mirror(Pix c)
        {
            c.Rect(14, 1, 4, 10, Rgb(150, 100, 50));
            c.Ellipse(16, 19, 10, 12, Gold);
            c.ShadeEllipse(16, 19, 10, 12, Gold, 2);
            c.Ellipse(16, 19, 7.5f, 9.5f, Rgb(170, 210, 230));
            c.Line(12, 22, 15, 26, White);
            c.Line(12, 19, 17, 26, White);
            c.Outline(Ink);
        }

        private static void Bag(Pix c)
        {
            Color32 leather = Rgb(150, 70, 60);
            c.Ring(16, 20, 8, 8, 2, Shade(leather, 0.7f));
            for (int y = 2; y <= 20; y++)
            {
                int inset = (20 - y) / 6;
                c.Rect(4 + inset, y, 24 - inset * 2, 1, leather);
            }
            c.Rect(4, 14, 24, 7, Shade(leather, 0.85f));
            c.Rect(14, 12, 4, 4, Gold);
            c.Rect(22, 3, 4, 17, Shade(leather, 0.8f));
            c.Outline(Ink);
        }

        private static void MusicBox(Pix c)
        {
            Color32 wood = Rgb(140, 85, 50);
            c.Rect(4, 3, 24, 13, wood);
            c.Rect(4, 3, 24, 2, Shade(wood, 0.7f));
            c.Rect(4, 15, 24, 2, Gold);
            for (int i = 0; i < 12; i++) c.Rect(6 + i, 17 + i, 2, 2,Rgb(170, 105, 65)); // couvercle ouvert
            c.Rect(14, 17, 2, 6, Rgb(240, 200, 210));
            c.Ellipse(15, 24, 2, 2, Rgb(240, 200, 210));
            c.Rect(13, 21, 5, 1, Rgb(240, 160, 190));
            c.Rect(28, 8, 2, 2, Gold); c.Rect(30, 8, 1, 5, Gold);
            c.Rect(11, 8, 10, 3, Shade(wood, 0.8f));
            c.Outline(Ink);
        }

        private static void Headphones(Pix c)
        {
            Color32 band = Rgb(60, 60, 75);
            c.Ring(16, 14, 12, 14, 3, band);
            c.Rect(0, 0, 32, 13, Clear);
            c.Rect(2, 4, 7, 12, Rgb(200, 50, 60));
            c.Rect(23, 4, 7, 12, Rgb(200, 50, 60));
            c.Rect(7, 5, 2, 10, Rgb(80, 80, 90));
            c.Rect(23, 5, 2, 10, Rgb(80, 80, 90));
            c.Rect(3, 13, 4, 2, Rgb(240, 120, 120));
            c.Outline(Ink);
        }

        private static void Piano(Pix c)
        {
            Color32 wood = Rgb(70, 40, 35);
            c.Rect(3, 2, 26, 26, wood);
            c.Rect(3, 24, 26, 4, Shade(wood, 1.3f));
            c.Rect(3, 10, 26, 6, White);
            for (int x = 6; x < 29; x += 3) c.Rect(x, 10, 1, 6, Rgb(180, 175, 170));
            for (int x = 5; x < 28; x += 3) if (x % 9 != 2) c.Rect(x, 13, 2, 3, Ink);
            c.Rect(4, 2, 3, 7, Shade(wood, 0.7f)); c.Rect(25, 2, 3, 7, Shade(wood, 0.7f));
            c.Rect(13, 19, 6, 3, Gold);
            c.Outline(Ink);
        }

        private static void Keyboard(Pix c)
        {
            Color32 body = Rgb(70, 75, 85);
            c.Rect(1, 9, 30, 14, body);
            c.Rect(1, 9, 30, 2, Shade(body, 0.7f));
            for (int row = 0; row < 3; row++)
                for (int x = 3 + row; x < 29; x += 3)
                    c.Rect(x, 12 + row * 3, 2, 2, Rgb(200, 200, 205));
            c.Rect(9, 12, 13, 2, Rgb(200, 200, 205));
            c.Line(16, 23, 16, 30, Rgb(40, 40, 45));
            c.Outline(Ink);
        }

        private static void MouseIcon(Pix c)
        {
            Color32 body = Rgb(215, 215, 220);
            c.Line(16, 25, 20, 31, Rgb(40, 40, 45));
            c.Ellipse(16, 14, 8, 11, body);
            c.ShadeEllipse(16, 14, 8, 11, body, 2);
            c.Line(16, 15, 16, 24, Rgb(120, 120, 130));
            c.Line(8, 15, 24, 15, Rgb(120, 120, 130));
            c.Rect(15, 18, 2, 4, Rgb(80, 80, 90));
            c.Outline(Ink);
        }

        private static void Computer(Pix c)
        {
            Color32 case_ = Rgb(215, 205, 175);
            c.Rect(10, 2, 12, 3, Shade(case_, 0.8f));
            c.Rect(14, 5, 4, 3, case_);
            c.Rect(2, 8, 28, 22, case_);
            c.Rect(4, 11, 24, 17, Rgb(30, 40, 70));
            c.Rect(5, 12, 22, 15, Rgb(40, 80, 150));
            c.Rect(7, 23, 10, 1, Rgb(150, 220, 160)); c.Rect(7, 20, 14, 1, Rgb(150, 220, 160)); c.Rect(7, 17, 6, 1, Rgb(150, 220, 160));
            c.Rect(26, 9, 2, 1, Rgb(80, 200, 80));
            c.Outline(Ink);
        }

        // ================================================================ Personnages (32×64)

        /// <summary>Personnage en pied : jambes, buste, bras, tête, cheveux. lookOffset décale les yeux (regard).</summary>
        private static void Person(Pix c, Color32 shirt, Color32 pants, Color32 skin, Color32 hair, int lookOffset, bool apron, bool zombie,
            int leftLift = 0, int rightLift = 0, int armSwing = 0)
        {
            Color32 shoes = Rgb(40, 32, 30);
            c.Rect(11, leftLift, 5, 3, shoes); c.Rect(17, rightLift, 5, 3, shoes);
            c.Rect(11, 3 + leftLift, 5, 16 - leftLift, pants); c.Rect(17, 3 + rightLift, 5, 16 - rightLift, pants);
            c.Rect(19, 3 + rightLift, 3, 16 - rightLift, Shade(pants, 0.8f));
            c.Rect(9, 18, 15, 22, shirt);
            c.Rect(20, 18, 4, 22, Shade(shirt, 0.82f));
            if (zombie)
            {
                // bras tendus en avant (vers le comptoir, à gauche)
                c.Rect(2, 33, 8, 4, shirt); c.Rect(0, 33, 3, 4, skin);
                c.Rect(24, 31, 3, 7, shirt);
                c.Rect(12, 22, 3, 3, Shade(shirt, 0.6f)); c.Rect(18, 27, 3, 2, Shade(shirt, 0.6f));
                c.Rect(10, 18, 2, 2, Clear); c.Rect(21, 18, 2, 3, Clear);
            }
            else
            {
                c.Rect(6, 21 + armSwing, 3, 18, shirt); c.Rect(24, 21 - armSwing, 3, 18, Shade(shirt, 0.8f));
                c.Rect(6, 18 + armSwing, 3, 3, skin); c.Rect(24, 18 - armSwing, 3, 3, Shade(skin, 0.85f));
            }
            if (apron)
            {
                c.Rect(11, 17, 11, 17, Rgb(230, 225, 210));
                c.Rect(12, 25, 9, 3, Rgb(200, 195, 180));
            }
            c.Rect(14, 39, 5, 3, Shade(skin, 0.85f));
            c.Ellipse(16, 49, 7, 8, skin);
            c.ShadeEllipse(16, 49, 7, 8, skin, 1.5f);
            c.Ellipse(16, 55, 7.5f, 3.5f, hair);
            c.Rect(9, 49, 2, 6, hair);
            if (!zombie) c.Rect(22, 50, 2, 5, hair);
            Color32 eyes = zombie ? Rgb(220, 40, 40) : Ink;
            c.Rect(12 + lookOffset, 49, 2, 2, eyes);
            c.Rect(18 + lookOffset, 49, 2, 2, eyes);
            c.Rect(14 + lookOffset / 2, 45, 4, 1, zombie ? Rgb(90, 30, 30) : Shade(skin, 0.6f));
            c.Outline(Ink);
        }

        // ================================================================ Animations (32×64)

        private delegate void PersonPainter(Pix c, int leftLift, int rightLift, int armSwing);

        /// <summary>
        /// Images d'animation des personnages dans Art/Characters/Anim/ : attente (2), marche (4), mort (4).
        /// Renvoie rien : les jeux d'animations (assets) sont remplis par Claude via MCP.
        /// </summary>
        public static void RedrawCharacterAnimations()
        {
            Directory.CreateDirectory(Path.GetFullPath(Root + "Characters/Anim"));
            PersonPainter customer = (c, l, r, a) => Person(c, Rgb(150, 110, 80), Rgb(60, 70, 100), Skin, Rgb(60, 40, 25), 0, false, false, l, r, a);
            PersonPainter seller = (c, l, r, a) => Person(c, Rgb(70, 90, 160), Rgb(60, 50, 45), Skin, Rgb(80, 50, 30), 0, true, false, l, r, a);
            PersonPainter zombie = (c, l, r, a) => Person(c, Rgb(90, 80, 70), Rgb(50, 55, 50), Rgb(125, 165, 95), Rgb(40, 45, 35), 0, false, true, l, r, a);
            Frames("customer", customer, true);
            Frames("zombie", zombie, true);
            Frames("seller", seller, false);
        }

        private static void Frames(string prefix, PersonPainter paint, bool withWalkAndDeath, string folder = "Characters/Anim/")
        {
            string dir = folder + prefix + "_";
            Save(dir + "idle_0.png", 32, 64, 1, c => paint(c, 0, 0, 0));
            Save(dir + "idle_1.png", 32, 64, 1, c => Bob(c, p => paint(p, 0, 0, 0), 1));
            if (!withWalkAndDeath) return;
            Save(dir + "walk_0.png", 32, 64, 1, c => paint(c, 2, 0, 1));
            Save(dir + "walk_1.png", 32, 64, 1, c => Bob(c, p => paint(p, 0, 0, 0), 1));
            Save(dir + "walk_2.png", 32, 64, 1, c => paint(c, 0, 2, -1));
            Save(dir + "walk_3.png", 32, 64, 1, c => Bob(c, p => paint(p, 0, 0, 0), 1));
            // Mort : le personnage s'effondre sur lui-même (la toile fait 32 px de large : pas de place pour l'allonger).
            Save(dir + "death_0.png", 32, 64, 1, c => { Squash(c, p => paint(p, 0, 0, 0), 1f, 2); Blood(c, 3); });
            Save(dir + "death_1.png", 32, 64, 1, c => { Squash(c, p => paint(p, 0, 0, 0), 0.72f, 3); Blood(c, 6); });
            Save(dir + "death_2.png", 32, 64, 1, c => { Blood(c, 9); Squash(c, p => paint(p, 0, 0, 0), 0.45f, 5); });
            Save(dir + "death_3.png", 32, 64, 1, c => { Blood(c, 12); Squash(c, p => paint(p, 0, 0, 0), 0.25f, 6); });
        }

        /// <summary>Respiration : le haut du corps (au-dessus des jambes) descend d'un ou deux pixels.</summary>
        private static void Bob(Pix c, Action<Pix> paint, int down)
        {
            var src = new Pix(c.W, c.H);
            paint(src);
            for (int y = 0; y < c.H; y++)
                for (int x = 0; x < c.W; x++)
                {
                    int from = y < 18 ? y : y + down;
                    Color32 p = src.Get(x, from);
                    if (p.a > 0) c.Set(x, y, p);
                }
        }

        /// <summary>Effondrement : le personnage est écrasé vers le sol et penche sur le côté.</summary>
        private static void Squash(Pix c, Action<Pix> paint, float heightFactor, int lean)
        {
            var src = new Pix(c.W, c.H);
            paint(src);
            for (int y = 0; y < c.H; y++)
                for (int x = 0; x < c.W; x++)
                {
                    int sy = Mathf.FloorToInt(y / heightFactor);
                    if (sy >= c.H) continue;
                    int sx = x + Mathf.RoundToInt(lean * (float)y / (c.H * heightFactor));
                    Color32 p = src.Get(sx, sy);
                    if (p.a > 0) c.Set(x, y, p);
                }
        }

        private static void Blood(Pix c, int size)
        {
            c.Ellipse(16, 1.5f, size, Mathf.Max(1.5f, size / 4f), Rgb(120, 15, 22));
            c.Ellipse(15, 2, size * 0.6f, Mathf.Max(1f, size / 6f), Rgb(160, 25, 32));
        }

        // ================================================================ Boutique de nuit (fond, cadres, icônes)

        /// <summary>
        /// Écran de nuit : fond 640×360 (papier peint sombre, étagère garnie en haut, comptoir en bas, piliers sculptés,
        /// équerres de laiton et objets de boutique dans les coins), cadres 9-slice et icônes 32×32 des achats.
        /// Tout est dans Art/UI/Shop/.
        /// </summary>
        /// <summary>
        /// Registre de la boutique : livre ouvert (528×320, deux pages crème sur une couverture de cuir), onglet
        /// (9-slice, teinté par le code) et feuille posée sur le comptoir (cliquable en vue boutique).
        /// </summary>
        public static void RedrawLedgerArt()
        {
            Directory.CreateDirectory(Path.GetFullPath(Root + "UI/Ledger"));
            Save("UI/Ledger/book.png", 528, 320, 1, LedgerBookArt);
            Save("UI/Ledger/tab.png", 24, 16, 1, c =>
            {
                c.Rect(1, 0, 22, 15, Rgb(20, 16, 18));
                c.Rect(2, 0, 20, 14, Rgb(225, 225, 225));
                c.Rect(2, 13, 20, 1, Rgb(255, 255, 255));
                c.Rect(2, 0, 1, 14, Rgb(240, 240, 240));
                c.Rect(21, 0, 1, 14, Rgb(170, 170, 170));
                c.Set(1, 14, Clear); c.Set(22, 14, Clear); c.Set(2, 13, Rgb(20, 16, 18)); c.Set(21, 13, Rgb(20, 16, 18));
            });
            Save("Props/ledger_sheet.png", 20, 22, 1, c =>
            {
                c.Rect(2, 2, 14, 18, White);
                for (int y = 5; y < 18; y += 3) c.Rect(4, y, 10, 1, Rgb(150, 160, 190));
                c.Rect(2, 2, 14, 1, Shade(White, 0.85f));
                c.Line(14, 0, 19, 11, Rgb(220, 180, 50));
                c.Set(14, 0, Rgb(60, 50, 40));
                c.Outline(Ink);
            });
        }

        private static void LedgerBookArt(Pix c)
        {
            int w = c.W, h = c.H;
            Color32 leather = Rgb(86, 34, 30), leatherDark = Rgb(56, 22, 22), stitch = Rgb(190, 140, 80);
            Color32 paper = Rgb(236, 224, 196), paperEdge = Rgb(205, 190, 158);
            // Couverture
            c.Rect(0, 8, w, h - 8, leatherDark);
            c.Rect(2, 10, w - 4, h - 12, leather);
            for (int x = 8; x < w - 8; x += 6) { c.Rect(x, 13, 3, 1, stitch); c.Rect(x, h - 5, 3, 1, stitch); }
            for (int y = 16; y < h - 6; y += 6) { c.Rect(5, y, 1, 3, stitch); c.Rect(w - 6, y, 1, 3, stitch); }
            foreach (var p in new[] { (0, 8), (w - 12, 8), (0, h - 12), (w - 12, h - 12) })
            {
                c.Rect(p.Item1, p.Item2, 12, 12, Rgb(176, 136, 62));
                c.Rect(p.Item1 + 2, p.Item2 + 2, 8, 8, Rgb(214, 172, 86));
                c.Set(p.Item1 + 5, p.Item2 + 5, Rgb(120, 90, 40));
            }
            // Tranche des pages (sous les pages)
            for (int i = 0; i < 4; i++)
            {
                c.Rect(18 - i, 16 + i, w / 2 - 18 + i, 1, i % 2 == 0 ? paperEdge : Shade(paperEdge, 0.85f));
                c.Rect(w / 2, 16 + i, w / 2 - 18 + i, 1, i % 2 == 0 ? paperEdge : Shade(paperEdge, 0.85f));
            }
            // Pages : crème, plus sombres vers la reliure et un peu vers le bord extérieur
            int top = h - 14, bottom = 20, mid = w / 2;
            for (int x = 16; x < w - 16; x++)
            {
                float fromSpine = Mathf.Abs(x + 0.5f - mid) / (mid - 16);
                float shade = 1f - 0.16f * Mathf.Pow(1f - fromSpine, 6f) - 0.05f * Mathf.Pow(fromSpine, 8f);
                Color32 col = Shade(paper, shade);
                for (int y = bottom; y < top; y++) c.Set(x, y, col);
            }
            // Taches et usure discrètes
            var rnd = new System.Random(7);
            for (int i = 0; i < 60; i++)
            {
                int x = rnd.Next(20, w - 20), y = rnd.Next(bottom + 2, top - 2);
                if (Mathf.Abs(x - mid) < 6) continue;
                c.Set(x, y, Shade(c.Get(x, y), 0.94f));
            }
            // Reliure
            c.Rect(mid - 1, bottom - 2, 2, top - bottom + 4, Rgb(120, 96, 70));
            c.Rect(mid, bottom - 2, 1, top - bottom + 4, Rgb(90, 70, 52));
            // Bords des pages
            c.Rect(16, top, w - 32, 1, Shade(paper, 1.04f));
            c.Rect(16, bottom - 1, w - 32, 1, Shade(paperEdge, 0.8f));
            c.Rect(15, bottom, 1, top - bottom, Shade(paperEdge, 0.8f));
            c.Rect(w - 16, bottom, 1, top - bottom, Shade(paperEdge, 0.8f));
            // Marque-page qui dépasse en bas
            Color32 ribbon = Rgb(150, 30, 40);
            c.Rect(mid + 26, 0, 6, bottom, ribbon);
            c.Rect(mid + 27, 0, 1, bottom, Shade(ribbon, 1.25f));
            c.Set(mid + 26, 0, Clear); c.Set(mid + 31, 0, Clear); c.Set(mid + 28, 0, Clear); c.Set(mid + 29, 0, Clear);
            c.Rect(mid + 26, bottom - 1, 6, 1, Shade(ribbon, 0.7f));
        }

        public static void RedrawNightShopArt()
        {
            Directory.CreateDirectory(Path.GetFullPath(Root + "UI/Shop"));
            Save("UI/Shop/night_background.png", 640, 360, 1, NightBackground);

            Color32 wood = Rgb(78, 52, 36), woodDark = Rgb(48, 32, 24), brass = Rgb(196, 152, 70);
            // Grand cadre (9-slice, bord 10) : bois sombre, filet de laiton, rivets aux coins.
            Save("UI/Shop/panel.png", 48, 48, 1, c =>
            {
                c.Rect(0, 0, 48, 48, woodDark);
                c.Rect(2, 2, 44, 44, wood);
                c.Rect(5, 5, 38, 38, Rgb(30, 22, 28));
                c.Rect(4, 4, 40, 1, brass); c.Rect(4, 43, 40, 1, brass); c.Rect(4, 4, 1, 40, brass); c.Rect(43, 4, 1, 40, brass);
                foreach (var p in new[] { (2, 2), (43, 2), (2, 43), (43, 43) }) { c.Rect(p.Item1, p.Item2, 3, 3, brass); c.Set(p.Item1 + 1, p.Item2 + 1, Rgb(250, 220, 140)); }
                c.Rect(0, 47, 48, 1, Ink); c.Rect(0, 0, 48, 1, Ink); c.Rect(0, 0, 1, 48, Ink); c.Rect(47, 0, 1, 48, Ink);
            });
            // Carte (9-slice, bord 6) : étiquette de prix vieillie.
            Save("UI/Shop/card.png", 24, 24, 1, c =>
            {
                c.Rect(0, 0, 24, 24, Rgb(20, 15, 18));
                c.Rect(1, 1, 22, 22, Rgb(62, 46, 40));
                c.Rect(2, 2, 20, 20, Rgb(46, 34, 32));
                c.Rect(2, 21, 20, 1, Rgb(90, 68, 54));
                c.Set(2, 2, brass); c.Set(21, 2, brass); c.Set(2, 21, brass); c.Set(21, 21, brass);
            });
            // Bouton et onglet (gris clair, teintés par le code) — 9-slice, bord 4.
            Save("UI/Shop/button.png", 16, 16, 1, c =>
            {
                c.Rect(0, 0, 16, 16, Rgb(20, 18, 20));
                c.Rect(1, 1, 14, 14, Rgb(225, 225, 225));
                c.Rect(1, 14, 14, 1, Rgb(255, 255, 255));
                c.Rect(1, 1, 14, 2, Rgb(170, 170, 170));
            });
            Save("UI/Shop/tab.png", 16, 16, 1, c =>
            {
                c.Rect(0, 0, 16, 16, Rgb(20, 18, 20));
                c.Rect(1, 0, 14, 15, Rgb(230, 230, 230));
                c.Rect(1, 14, 14, 1, Rgb(255, 255, 255));
            });

            // Icônes des services
            Save("UI/Shop/icon_ammo.png", 32, 32, 1, c =>
            {
                c.Rect(4, 4, 24, 14, Rgb(120, 80, 45)); c.Rect(4, 15, 24, 3, Rgb(150, 105, 60));
                c.Rect(9, 8, 14, 5, Rgb(220, 205, 160));
                for (int i = 0; i < 4; i++)
                {
                    int x = 7 + i * 5;
                    c.Rect(x, 18, 3, 8, Rgb(200, 150, 60)); c.Rect(x, 26, 3, 3, Rgb(170, 110, 70)); c.Set(x + 1, 28, Rgb(220, 160, 110));
                }
                c.Outline(Ink);
            });
            Save("UI/Shop/icon_heal.png", 32, 32, 1, c =>
            {
                c.Rect(4, 5, 24, 18, White); c.Rect(4, 5, 24, 3, Rgb(200, 195, 185));
                c.Rect(11, 23, 10, 3, Rgb(120, 110, 100)); c.Rect(13, 23, 6, 2, Rgb(30, 25, 25));
                c.Rect(14, 8, 4, 12, Rgb(200, 40, 45)); c.Rect(10, 12, 12, 4, Rgb(200, 40, 45));
                c.Outline(Ink);
            });
            Save("UI/Shop/icon_weapon.png", 32, 32, 1, c =>
            {
                Color32 steel = Rgb(150, 155, 165), dark = Rgb(80, 85, 95);
                c.Rect(4, 19, 20, 4, steel); c.Rect(4, 22, 20, 1, Rgb(200, 205, 215));
                c.Ellipse(20, 17, 5, 4, dark); c.Ellipse(20, 17, 2, 2, steel);
                c.Rect(21, 6, 6, 11, Rgb(110, 70, 40)); c.Rect(22, 7, 2, 9, Rgb(140, 95, 55));
                c.Rect(16, 11, 3, 4, dark);
                c.Rect(2, 26, 7, 2, Gold); c.Rect(4, 24, 3, 6, Gold); // « + » doré
                c.Outline(Ink);
            });
            Save("UI/Shop/icon_film.png", 32, 32, 1, c =>
            {
                c.Ellipse(11, 16, 8, 10, Rgb(60, 60, 70)); c.Ellipse(11, 16, 3, 3, Rgb(180, 180, 190));
                c.Rect(16, 9, 13, 14, Rgb(210, 160, 70));
                for (int y = 10; y < 23; y += 3) { c.Rect(17, y, 2, 1, Ink); c.Rect(26, y, 2, 1, Ink); }
                c.Outline(Ink);
            });
            Save("UI/Shop/icon_repair.png", 32, 32, 1, c =>
            {
                Color32 steel = Rgb(170, 175, 185);
                c.Line(6, 6, 22, 22, steel); c.Line(7, 6, 23, 22, steel); c.Line(6, 7, 22, 23, steel);
                c.Ellipse(24, 24, 5, 5, steel); c.Rect(24, 24, 6, 3, Clear); c.Rect(23, 26, 3, 6, Clear);
                c.Ellipse(6, 6, 3, 3, Rgb(120, 70, 40));
                c.Outline(Ink);
            });
            Save("UI/Shop/icon_rival.png", 32, 32, 1, c =>
            {
                c.Ellipse(16, 16, 13, 13, Rgb(170, 200, 230)); c.Ellipse(16, 16, 10, 10, Rgb(110, 150, 200));
                Color32 snow = Rgb(240, 248, 255);
                c.Rect(15, 8, 2, 16, snow); c.Rect(8, 15, 16, 2, snow);
                c.Line(10, 10, 22, 22, snow); c.Line(10, 22, 22, 10, snow);
                c.Outline(Ink);
            });

            // Icônes des améliorations
            Save("UI/Shop/upg_detector.png", 32, 32, 1, c =>
            {
                c.Ellipse(14, 16, 7, 8, Gold); c.Rect(7, 9, 15, 4, Gold); c.Ellipse(14, 8, 2, 2, Rgb(150, 110, 40));
                c.Rect(13, 24, 2, 3, Rgb(150, 110, 40));
                c.Ring(14, 16, 12, 12, 1.2f, Rgb(120, 220, 140)); c.Rect(0, 0, 14, 32, Clear);
                c.Ellipse(14, 16, 7, 8, Gold); c.Rect(7, 9, 15, 4, Gold);
                c.Outline(Ink);
            });
            Save("UI/Shop/upg_camera.png", 32, 32, 1, c =>
            {
                c.Rect(5, 15, 18, 9, Rgb(200, 200, 205)); c.Rect(5, 15, 18, 2, Rgb(150, 150, 160));
                c.Rect(1, 17, 4, 5, Rgb(60, 60, 70)); c.Ellipse(3, 19.5f, 1, 1, Rgb(230, 40, 40));
                c.Rect(18, 8, 3, 7, Rgb(90, 90, 100)); c.Rect(14, 5, 14, 3, Rgb(90, 90, 100));
                c.Outline(Ink);
            });
            Save("UI/Shop/upg_expert.png", 32, 32, 1, c =>
            {
                c.Rect(3, 4, 20, 13, Rgb(150, 50, 45)); c.Rect(3, 14, 20, 3, Rgb(180, 70, 60)); c.Rect(9, 17, 8, 3, Rgb(90, 30, 30));
                c.Ellipse(21, 21, 6, 6, Rgb(200, 220, 230)); c.Ring(21, 21, 6, 6, 1.5f, Gold);
                c.Line(25, 16, 29, 11, Rgb(110, 70, 40)); c.Line(26, 16, 30, 11, Rgb(110, 70, 40));
                c.Outline(Ink);
            });
            Save("UI/Shop/upg_armored.png", 32, 32, 1, c =>
            {
                c.Rect(6, 10, 20, 16, Rgb(130, 140, 150)); c.Ellipse(16, 10, 10, 7, Rgb(130, 140, 150));
                c.Rect(6, 22, 20, 4, Rgb(170, 180, 190));
                c.Rect(15, 5, 2, 20, Rgb(95, 100, 110)); c.Rect(8, 16, 16, 2, Rgb(95, 100, 110));
                foreach (var p in new[] { (9, 23), (22, 23), (9, 12), (22, 12) }) c.Set(p.Item1, p.Item2, White);
                c.Outline(Ink);
            });
            Save("UI/Shop/upg_switch.png", 32, 32, 1, c =>
            {
                c.Rect(8, 4, 16, 24, Rgb(225, 215, 190)); c.Rect(8, 26, 16, 2, White);
                c.Rect(13, 9, 6, 14, Rgb(150, 140, 120)); c.Rect(14, 16, 4, 6, Rgb(245, 240, 225));
                c.Set(10, 6, Rgb(120, 110, 100)); c.Set(21, 25, Rgb(120, 110, 100));
                c.Rect(1, 28, 3, 2, Rgb(230, 40, 40)); c.Rect(28, 28, 3, 2, Rgb(230, 40, 40));
                c.Outline(Ink);
            });
            Save("UI/Shop/upg_polaroid.png", 32, 32, 1, c =>
            {
                c.Rect(3, 7, 26, 18, Rgb(235, 232, 225)); c.Rect(3, 7, 26, 5, Rgb(60, 60, 65));
                c.Ellipse(16, 18, 6, 6, Rgb(50, 50, 60)); c.Ellipse(16, 18, 3.5f, 3.5f, Rgb(90, 140, 200)); c.Set(15, 19, White);
                c.Rect(23, 21, 4, 2, Rgb(230, 70, 60)); c.Rect(5, 21, 3, 2, Rgb(80, 180, 90));
                c.Outline(Ink);
            });
            Save("UI/Shop/upg_thermometer.png", 32, 32, 1, c =>
            {
                c.Rect(13, 9, 6, 19, White); c.Ellipse(16, 7, 5, 5, White);
                c.Rect(15, 9, 2, 12, Rgb(200, 40, 50)); c.Ellipse(16, 7, 3.5f, 3.5f, Rgb(200, 40, 50));
                for (int y = 12; y < 27; y += 3) c.Rect(19, y, 3, 1, Rgb(90, 90, 100));
                c.Rect(4, 25, 5, 1, Rgb(150, 200, 240)); c.Rect(6, 23, 1, 5, Rgb(150, 200, 240));
                c.Outline(Ink);
            });
            Save("UI/Shop/upg_magnifier.png", 32, 32, 1, c =>
            {
                c.Ellipse(13, 19, 9, 9, Rgb(190, 215, 230)); c.Ring(13, 19, 9, 9, 2f, Gold);
                c.Rect(9, 21, 3, 2, White);
                c.Line(19, 12, 28, 3, Rgb(110, 70, 40)); c.Line(20, 12, 29, 3, Rgb(110, 70, 40)); c.Line(20, 13, 29, 4, Rgb(110, 70, 40));
                c.Outline(Ink);
            });
            Save("UI/Shop/upg_uv.png", 32, 32, 1, c =>
            {
                c.Rect(3, 12, 15, 8, Rgb(60, 60, 70)); c.Rect(18, 10, 5, 12, Rgb(90, 90, 100));
                c.Rect(23, 9, 3, 14, Rgb(170, 110, 255));
                for (int i = 0; i < 3; i++) c.Line(27, 16, 31, 8 + i * 8, Rgb(190, 140, 255));
                c.Rect(6, 15, 4, 2, Rgb(140, 140, 150));
                c.Outline(Ink);
            });
        }

        /// <summary>Fond de l'écran de nuit : la boutique fermée, vue comme un cadre autour des fenêtres.</summary>
        private static void NightBackground(Pix c)
        {
            int w = c.W, h = c.H;
            Color32 paper = Rgb(30, 22, 32), paperLine = Rgb(36, 27, 39), damask = Rgb(42, 31, 44);
            c.Rect(0, 0, w, h, paper);
            for (int x = 0; x < w; x += 12) c.Rect(x, 0, 2, h, paperLine);
            for (int y = 30; y < h - 30; y += 24)
                for (int x = 22 + (y / 24 % 2) * 12; x < w - 20; x += 24)
                {
                    c.Set(x, y + 3, damask); c.Set(x - 1, y + 2, damask); c.Set(x + 1, y + 2, damask);
                    c.Set(x - 2, y + 1, damask); c.Set(x + 2, y + 1, damask); c.Set(x, y, damask); c.Set(x, y + 1, damask);
                }

            Color32 wood = Rgb(84, 56, 38), woodLight = Rgb(112, 76, 50), woodDark = Rgb(52, 34, 26);
            Color32 brass = Rgb(196, 152, 70), brassLight = Rgb(240, 205, 120);

            // Étagère du haut, garnie d'objets
            c.Rect(0, h - 22, w, 22, woodDark);
            c.Rect(0, h - 22, w, 5, wood); c.Rect(0, h - 18, w, 1, woodLight);
            var rng = new System.Random(7);
            for (int x = 36; x < w - 36; )
            {
                int kind = rng.Next(5);
                int baseY = h - 17;
                switch (kind)
                {
                    case 0: // fiole
                    {
                        Color32 glass = new[] { Rgb(80, 150, 110), Rgb(150, 60, 70), Rgb(90, 100, 170) }[rng.Next(3)];
                        c.Rect(x, baseY, 6, 7, glass); c.Rect(x + 2, baseY + 7, 2, 3, glass); c.Rect(x + 1, baseY + 10, 4, 1, Rgb(120, 90, 60));
                        c.Set(x + 1, baseY + 5, Rgb(230, 240, 230)); x += 10; break;
                    }
                    case 1: // livres
                        for (int i = 0; i < 3; i++)
                        {
                            Color32 cover = new[] { Rgb(120, 40, 40), Rgb(50, 80, 60), Rgb(60, 60, 110), Rgb(140, 110, 50) }[rng.Next(4)];
                            int bh = 9 + rng.Next(4);
                            c.Rect(x + i * 4, baseY, 3, bh, cover); c.Set(x + i * 4 + 1, baseY + bh - 3, brass);
                        }
                        x += 16; break;
                    case 2: // bocal
                        c.Rect(x, baseY, 9, 8, Rgb(150, 170, 160)); c.Rect(x + 1, baseY + 1, 7, 5, Rgb(170, 110, 70));
                        c.Rect(x, baseY + 8, 9, 2, Rgb(90, 70, 50)); x += 13; break;
                    case 3: // bougie
                        c.Rect(x + 1, baseY, 4, 7, Rgb(225, 215, 190)); c.Rect(x + 2, baseY + 7, 1, 2, Ink);
                        c.Rect(x + 2, baseY + 9, 1, 2, Rgb(255, 200, 80)); c.Set(x + 2, baseY + 11, Rgb(255, 240, 180));
                        x += 9; break;
                    default: // petite boîte
                        c.Rect(x, baseY, 10, 6, Rgb(110, 75, 50)); c.Rect(x, baseY + 5, 10, 1, woodLight); c.Set(x + 5, baseY + 3, brass);
                        x += 14; break;
                }
            }

            // Comptoir du bas : plateau, pièces, sonnette, registre
            c.Rect(0, 0, w, 24, woodDark);
            c.Rect(0, 18, w, 6, wood); c.Rect(0, 23, w, 1, woodLight);
            for (int x = 20; x < w; x += 40) c.Rect(x, 0, 1, 18, Rgb(40, 26, 20));
            for (int i = 0; i < 6; i++) { c.Ellipse(120 + i * 4, 25 + (i % 2), 3, 1.5f, brass); c.Set(120 + i * 4, 26, brassLight); }
            c.Ellipse(500, 26, 6, 4, brass); c.Rect(494, 24, 13, 2, Rgb(70, 60, 50)); c.Rect(499, 30, 2, 2, brassLight);
            c.Rect(300, 24, 26, 4, Rgb(110, 40, 40)); c.Rect(301, 27, 24, 2, Rgb(230, 220, 190)); c.Rect(312, 24, 2, 5, Rgb(80, 30, 30));

            // Piliers sculptés à gauche et à droite
            foreach (int px in new[] { 0, w - 14 })
            {
                c.Rect(px, 24, 14, h - 46, wood);
                c.Rect(px + 2, 24, 2, h - 46, woodLight); c.Rect(px + 10, 24, 2, h - 46, woodDark);
                for (int y = 40; y < h - 30; y += 36) { c.Rect(px + 3, y, 8, 3, woodDark); c.Rect(px + 5, y + 1, 4, 1, brass); }
            }

            // Équerres de laiton aux quatre coins
            void Bracket(int x, int y, int dx, int dy)
            {
                for (int i = 0; i < 30; i++) { c.Set(x + dx * i, y, brass); c.Set(x + dx * i, y + dy, brass); c.Set(x, y + dy * i, brass); c.Set(x + dx, y + dy * i, brass); }
                for (int i = 0; i < 12; i++) c.Set(x + dx * (3 + i), y + dy * (3 + i), brass);
                c.Ellipse(x + dx * 16, y + dy * 16, 2, 2, brassLight);
                c.Set(x + dx * 29, y, brassLight); c.Set(x, y + dy * 29, brassLight);
            }
            Bracket(16, h - 26, 1, -1);
            Bracket(w - 17, h - 26, -1, -1);
            Bracket(16, 27, 1, 1);
            Bracket(w - 17, 27, -1, 1);

            // Objets des coins : clé suspendue (haut gauche), lanterne (haut droite), sac d'argent (bas gauche), sablier (bas droite)
            c.Rect(40, h - 40, 1, 18, Rgb(120, 110, 100));
            c.Ring(40, h - 44, 4, 4, 1.4f, brass); c.Rect(40, h - 62, 2, 14, brass); c.Rect(42, h - 60, 3, 2, brass); c.Rect(42, h - 56, 2, 2, brass);

            c.Rect(w - 42, h - 30, 1, 8, Rgb(120, 110, 100));
            c.Rect(w - 49, h - 46, 14, 16, Rgb(60, 50, 40)); c.Rect(w - 47, h - 44, 10, 12, Rgb(255, 190, 80));
            c.Ellipse(w - 42, h - 38, 3, 4, Rgb(255, 235, 170)); c.Rect(w - 50, h - 47, 16, 2, Rgb(40, 34, 30));
            c.Ellipse(w - 42, h - 38, 18, 18, new Color32(255, 190, 80, 24));

            c.Ellipse(44, 34, 9, 8, Rgb(150, 120, 80)); c.Rect(40, 41, 8, 3, Rgb(120, 95, 60)); c.Rect(39, 43, 10, 1, Rgb(90, 70, 45));
            c.Rect(42, 31, 4, 1, brass); c.Rect(43, 29, 2, 5, brass);

            c.Rect(w - 50, 26, 14, 2, wood); c.Rect(w - 50, 46, 14, 2, wood);
            c.Rect(w - 49, 28, 1, 18, woodLight); c.Rect(w - 38, 28, 1, 18, woodLight);
            for (int i = 0; i < 8; i++) { c.Rect(w - 47 + i / 2, 37 + i, 10 - i, 1, Rgb(200, 220, 230)); c.Rect(w - 47 + i / 2, 36 - i, 10 - i, 1, Rgb(200, 220, 230)); }
            c.Rect(w - 45, 29, 6, 3, Rgb(220, 190, 120)); c.Rect(w - 43, 41, 2, 2, Rgb(220, 190, 120));

            // Vignette douce vers les bords
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - w / 2f) / (w / 2f), dy = (y - h / 2f) / (h / 2f);
                    float d = Mathf.Clamp01((dx * dx + dy * dy - 0.5f) * 0.5f);
                    if (d <= 0f) continue;
                    Color32 p = c.Get(x, y);
                    c.Set(x, y, new Color32((byte)(p.r * (1 - d)), (byte)(p.g * (1 - d)), (byte)(p.b * (1 - d)), 255));
                }
        }

        // ================================================================ Corps assortis aux bustes (32×64)

        /// <summary>Allure d'un personnage de boutique assorti à un buste.</summary>
        private class LookSpec
        {
            public string name;
            public Color32 skin, shirt, pants, hair, cap;
            public int hairStyle;
            public bool glasses, beard, earrings, hood, bowler;
        }

        private static LookSpec Look(string name, Color32 skin, Color32 shirt, Color32 hair, int hairStyle, bool glasses,
            Color32 pants, bool beard = false, bool earrings = false, Color32 cap = default)
        {
            return new LookSpec { name = name, skin = skin, shirt = shirt, hair = hair, hairStyle = hairStyle, glasses = glasses,
                pants = pants, beard = beard, earrings = earrings, cap = cap };
        }

        /// <summary>
        /// Dessine les corps 32×64 assortis aux bustes (mêmes peau, cheveux, coiffure, vêtements, lunettes, barbe) dans
        /// Art/Characters/Looks/ : attente (2), marche (4), mort (4) et regard fixe. Renvoie les noms, dans l'ordre des bustes.
        /// </summary>
        public static string[] RedrawLooks()
        {
            Directory.CreateDirectory(Path.GetFullPath(Root + "Characters/Looks"));
            var specs = new List<LookSpec>
            {
                Look("customer_01", Skin, Rgb(170, 130, 90), Rgb(90, 60, 35), HairShort, false, Rgb(60, 70, 100)),
                Look("customer_02", Rgb(240, 200, 170), Rgb(70, 120, 90), Rgb(170, 60, 40), HairLong, false, Rgb(70, 55, 45)),
                Look("customer_03", Rgb(210, 165, 125), Rgb(70, 90, 140), Rgb(200, 200, 200), HairBald, true, Rgb(55, 55, 60)),
                Look("customer_04", Rgb(140, 95, 65), Rgb(200, 170, 60), Rgb(30, 25, 25), HairCurly, false, Rgb(50, 60, 90)),
                Look("customer_05", Rgb(245, 215, 190), Rgb(150, 60, 110), Rgb(235, 210, 120), HairBun, false, Rgb(60, 50, 70), earrings: true),
                Look("customer_06", Rgb(225, 180, 140), Rgb(110, 110, 115), Rgb(50, 40, 35), HairCap, false, Rgb(70, 75, 60), beard: true, cap: Rgb(180, 50, 50)),
                Look("customer_07", Rgb(195, 150, 110), Rgb(40, 40, 50), Rgb(60, 140, 200), HairSpiky, false, Rgb(35, 35, 45)),
                Look("customer_08", Rgb(105, 70, 50), Rgb(230, 225, 210), Rgb(20, 20, 20), HairBun, true, Rgb(90, 80, 70), earrings: true),
                Look("customer_09", Rgb(235, 195, 160), Rgb(120, 80, 50), Rgb(150, 150, 150), HairShort, false, Rgb(60, 55, 50), beard: true),
                Look("customer_10", Rgb(225, 190, 155), Rgb(60, 130, 140), Rgb(110, 60, 30), HairLong, true, Rgb(50, 50, 65)),
                Look("regular_lenoir", Rgb(235, 205, 185), Rgb(110, 60, 120), Rgb(205, 205, 215), HairBun, true, Rgb(45, 35, 50), earrings: true),
                Look("regular_theo", Rgb(215, 170, 130), Rgb(60, 120, 70), Rgb(90, 200, 120), HairSpiky, false, Rgb(70, 60, 50)),
                Look("regular_garnier", Rgb(220, 180, 150), Rgb(70, 55, 45), Rgb(235, 235, 235), HairBald, true, Rgb(50, 45, 40), beard: true),
                Look("regular_lucie", Rgb(245, 210, 185), Rgb(40, 70, 110), Rgb(200, 80, 40), HairLong, false, Rgb(40, 40, 50)),
            };
            LookSpec bailiff = Look("bailiff", Rgb(205, 200, 195), Rgb(35, 35, 40), Rgb(40, 40, 45), HairBald, false, Rgb(30, 30, 35));
            bailiff.bowler = true;
            specs.Add(bailiff);
            LookSpec peddler = Look("peddler", Rgb(15, 10, 20), Rgb(55, 45, 60), Rgb(55, 45, 60), HairBald, false, Rgb(45, 38, 50));
            peddler.hood = true;
            specs.Add(peddler);

            var names = new List<string>();
            foreach (LookSpec spec in specs)
            {
                LookSpec s = spec;
                Frames(s.name, (c, l, r, a) => LookPerson(c, s, 0, l, r, a), true, "Characters/Looks/");
                Save("Characters/Looks/" + s.name + "_stare.png", 32, 64, 1, c => LookPerson(c, s, -2, 0, 0, 0));
                Directory.CreateDirectory(Path.GetFullPath(Root + "Portraits/Blink"));
                Save("Portraits/Blink/" + s.name + "_blink.png", 256, 256, 2, c => BlinkLids(c, s));
                names.Add(s.name);
            }
            return names.ToArray();
        }

        /// <summary>Paupières fermées (calque 256×256 posé sur le buste) : couleur de peau et trait de cils.</summary>
        private static void BlinkLids(Pix c, LookSpec s)
        {
            if (s.hood)
            {
                c.Ellipse(54, 84, 3.5f, 2.5f, Rgb(15, 10, 20)); c.Ellipse(74, 84, 3.5f, 2.5f, Rgb(15, 10, 20));
                return;
            }
            Color32 lid = Shade(s.skin, 0.93f), lash = Shade(s.skin, 0.5f);
            c.Rect(46, 82, 10, 6, lid); c.Rect(72, 82, 10, 6, lid);
            c.Rect(46, 84, 10, 1, lash); c.Rect(72, 84, 10, 1, lash);
            c.Rect(47, 83, 8, 1, Shade(s.skin, 0.8f)); c.Rect(73, 83, 8, 1, Shade(s.skin, 0.8f));
        }

        /// <summary>Personnage 32×64 dessiné d'après une allure de buste (regard décalé de <paramref name="look"/> px).</summary>
        private static void LookPerson(Pix c, LookSpec s, int look, int leftLift, int rightLift, int armSwing)
        {
            Color32 shoes = Rgb(40, 32, 30);
            c.Rect(11, leftLift, 5, 3, shoes); c.Rect(17, rightLift, 5, 3, shoes);
            c.Rect(11, 3 + leftLift, 5, 16 - leftLift, s.pants); c.Rect(17, 3 + rightLift, 5, 16 - rightLift, s.pants);
            c.Rect(19, 3 + rightLift, 3, 16 - rightLift, Shade(s.pants, 0.8f));
            if (s.hood)
            {
                // grande cape à capuche qui descend jusqu'aux genoux
                c.Rect(8, 10, 17, 30, s.shirt);
                c.Rect(20, 10, 5, 30, Shade(s.shirt, 0.8f));
            }
            c.Rect(9, 18, 15, 22, s.shirt);
            c.Rect(20, 18, 4, 22, Shade(s.shirt, 0.82f));
            c.Rect(13, 37, 7, 2, Shade(s.shirt, 0.7f)); // col
            c.Rect(6, 21 + armSwing, 3, 18, s.shirt); c.Rect(24, 21 - armSwing, 3, 18, Shade(s.shirt, 0.8f));
            Color32 hands = s.hood ? Rgb(150, 140, 150) : s.skin;
            c.Rect(6, 18 + armSwing, 3, 3, hands); c.Rect(24, 18 - armSwing, 3, 3, Shade(hands, 0.85f));

            // Cheveux derrière la tête
            if (s.hairStyle == HairCurly) c.Ellipse(16, 52, 9.5f, 8.5f, s.hair);
            if (s.hairStyle == HairLong) { c.Rect(8, 39, 17, 14, s.hair); c.Rect(20, 39, 5, 14, Shade(s.hair, 0.85f)); }

            c.Rect(14, 39, 5, 3, Shade(s.skin, 0.85f));
            if (s.hood)
            {
                c.Ellipse(16, 50, 9, 10, s.shirt);
                c.Ellipse(16, 49, 6, 7, s.skin);
                c.Rect(12 + look, 49, 2, 1, Rgb(250, 200, 80));
                c.Rect(18 + look, 49, 2, 1, Rgb(250, 200, 80));
                c.Outline(Ink);
                return;
            }
            c.Ellipse(16, 49, 7, 8, s.skin);
            c.ShadeEllipse(16, 49, 7, 8, s.skin, 1.5f);

            switch (s.hairStyle)
            {
                case HairBald:
                    c.Rect(9, 48, 2, 4, s.hair); c.Rect(22, 48, 2, 4, s.hair);
                    break;
                case HairCap:
                    c.Ellipse(16, 55.5f, 8, 3.5f, s.cap); c.Rect(8, 53, 17, 3, s.cap);
                    c.Rect(3 + look, 53, 7, 2, Shade(s.cap, 0.75f)); // visière tournée vers le comptoir
                    c.Rect(9, 49, 2, 4, s.hair);
                    break;
                case HairSpiky:
                    c.Ellipse(16, 55, 7.5f, 3.5f, s.hair);
                    for (int x = 10; x <= 21; x += 3) c.Rect(x, 57, 2, 3, s.hair);
                    break;
                case HairBun:
                    c.Ellipse(16, 55, 7.5f, 3.5f, s.hair);
                    c.Ellipse(16, 60, 3.5f, 2.5f, s.hair);
                    c.Rect(9, 49, 2, 5, s.hair); c.Rect(22, 50, 2, 4, s.hair);
                    break;
                case HairCurly:
                    c.Ellipse(16, 55.5f, 8, 4, s.hair);
                    break;
                default: // court et long : calotte et favoris
                    c.Ellipse(16, 55, 7.5f, 3.5f, s.hair);
                    c.Rect(9, 49, 2, 6, s.hair); c.Rect(22, 50, 2, 5, s.hair);
                    break;
            }
            if (s.bowler)
            {
                c.Rect(7, 54, 19, 2, Rgb(30, 30, 35));
                c.Ellipse(16, 57.5f, 6, 3.5f, Rgb(30, 30, 35));
            }

            if (s.beard) { c.Ellipse(16, 43.5f, 6, 3, s.hair); c.Rect(10, 44, 2, 4, s.hair); c.Rect(21, 44, 2, 4, s.hair); }
            c.Rect(12 + look, 49, 2, 2, Ink);
            c.Rect(18 + look, 49, 2, 2, Ink);
            if (s.glasses)
            {
                Color32 frame = Rgb(40, 35, 35);
                c.Rect(11 + look, 51, 4, 1, frame); c.Rect(17 + look, 51, 4, 1, frame); c.Rect(15 + look, 50, 2, 1, frame);
                c.Rect(11 + look, 48, 4, 1, frame); c.Rect(17 + look, 48, 4, 1, frame);
            }
            if (s.earrings) { c.Set(9, 46, Gold); c.Set(23, 46, Gold); }
            c.Rect(14 + look / 2, 45, 4, 1, s.beard ? Shade(s.hair, 0.6f) : Shade(s.skin, 0.6f));
            c.Outline(Ink);
        }

        // ================================================================ Bustes (128×128, agrandis ×2)

        private const int HairShort = 0, HairLong = 1, HairBald = 2, HairCurly = 3, HairBun = 4, HairCap = 5, HairSpiky = 6;

        /// <summary>
        /// Buste de client. Le visage (x 36–92, y 44–116) et les yeux (x 46–56 et 72–82, y 82–88) restent aux positions
        /// des calques d'indices (Tells).
        /// </summary>
        private static void Bust(Pix c, Color32 skin, Color32 clothes, Color32 hair, int hairStyle, bool glasses,
            bool beard = false, bool earrings = false, Color32 capColor = default, int variant = 0)
        {
            if (hairStyle == HairCurly) c.Ellipse(64, 92, 40, 36, hair);
            if (hairStyle == HairLong)
            {
                c.Ellipse(64, 82, 35, 40, hair);
                c.Rect(29, 30, 70, 52, hair);
            }
            BustBody(c, skin, clothes);
            Face(c, skin, Rgb(60, 45, 40));
            switch (hairStyle)
            {
                case HairShort:
                    c.Ellipse(64, 108, 30, 13, hair);
                    c.Rect(35, 92, 6, 16, hair); c.Rect(87, 92, 6, 16, hair);
                    c.Ellipse(52, 104, 14, 6, Shade(hair, 1.25f));
                    break;
                case HairLong:
                    c.Ellipse(64, 110, 30, 12, hair);
                    c.Ellipse(70, 106, 16, 6, Shade(hair, 1.25f));
                    break;
                case HairCurly:
                    for (int i = 0; i < 9; i++) c.Ellipse(36 + i * 7, 110 + (i % 2) * 5, 7, 7, hair);
                    for (int i = 0; i < 5; i++) c.Ellipse(44 + i * 10, 118 + (i % 2) * 3, 2, 2, Shade(hair, 1.6f));
                    break;
                case HairBun:
                    c.Ellipse(64, 108, 30, 12, hair);
                    c.Ellipse(64, 122, 11, 7, hair);
                    c.Rect(35, 90, 5, 16, hair); c.Rect(88, 90, 5, 16, hair);
                    c.Ellipse(58, 110, 12, 4, Shade(hair, 1.25f));
                    break;
                case HairCap:
                    c.Rect(35, 92, 6, 12, hair); c.Rect(87, 92, 6, 12, hair);
                    c.Ellipse(64, 106, 30, 14, capColor);
                    c.Rect(34, 100, 60, 6, capColor);
                    c.Rect(26, 100, 26, 4, Shade(capColor, 0.75f));
                    c.Rect(60, 112, 8, 6, White);
                    break;
                case HairSpiky:
                    c.Ellipse(64, 106, 29, 10, hair);
                    for (int i = 0; i < 7; i++)
                        for (int h = 0; h < 14; h++) c.Rect(38 + i * 8 + h / 4, 108 + h, 7 - h / 2, 1, hair);
                    break;
                default:
                    c.Rect(34, 84, 5, 14, hair); c.Rect(89, 84, 5, 14, hair);
                    c.Ellipse(70, 110, 10, 4, Shade(skin, 1.1f));
                    break;
            }
            if (beard)
            {
                Color32 b = hairStyle == HairCap ? hair : Shade(hair, 0.9f);
                c.Ellipse(64, 56, 24, 14, b);
                c.Rect(38, 56, 6, 22, b); c.Rect(84, 56, 6, 22, b);
                c.Rect(55, 59, 18, 2, Rgb(150, 80, 70));
            }
            if (earrings)
            {
                c.Ellipse(35, 70, 2.5f, 2.5f, Gold);
                c.Ellipse(93, 70, 2.5f, 2.5f, Gold);
            }
            BustDetails(c, skin, clothes, hair, hairStyle, beard, variant);
            if (glasses)
            {
                c.Ring(51, 85, 8, 6, 1.4f, Ink);
                c.Ring(77, 85, 8, 6, 1.4f, Ink);
                c.Rect(59, 86, 10, 1, Ink);
            }
            c.Outline(Ink);
        }

        /// <summary>
        /// Détails qui rendent chaque client unique : vêtement (boutons, écharpe, cordons, collier, cravate, motif),
        /// visage (taches de rousseur, rides, joues, grain de beauté, barbe naissante, cicatrice), bouche, reflets des
        /// cheveux. Les yeux (x 46–56 / 72–82, y 82–88) ne sont jamais touchés : les calques d'indices s'y posent.
        /// </summary>
        private static void BustDetails(Pix c, Color32 skin, Color32 clothes, Color32 hair, int hairStyle, bool beard, int variant)
        {
            Color32 dark = Shade(clothes, 0.7f), light = Shade(clothes, 1.25f);
            switch (variant % 5)
            {
                case 0: // gilet boutonné
                    c.Rect(63, 2, 2, 26, dark);
                    for (int y = 6; y < 28; y += 7) c.Ellipse(68, y, 1.6f, 1.6f, Gold);
                    break;
                case 1: // écharpe
                    Color32 scarf = variant > 5 ? Rgb(200, 180, 60) : Rgb(170, 50, 60);
                    c.Ellipse(64, 38, 26, 7, scarf);
                    c.Rect(70, 8, 9, 30, scarf);
                    for (int y = 10; y < 36; y += 5) c.Rect(70, y, 9, 1, Shade(scarf, 0.75f));
                    break;
                case 2: // sweat à capuche
                    c.Ellipse(64, 36, 34, 9, dark);
                    c.Rect(57, 14, 1, 16, White); c.Rect(71, 14, 1, 16, White);
                    c.Rect(40, 4, 48, 3, light);
                    break;
                case 3: // collier
                    for (int i = 0; i < 9; i++) c.Set(56 + i * 2, 33 - Math.Abs(i - 4), Gold);
                    c.Ellipse(64, 28, 2.5f, 3, Rgb(90, 170, 230));
                    break;
                default: // chemise et cravate
                    c.Rect(60, 4, 8, 26, Rgb(150, 40, 50));
                    c.Rect(58, 28, 12, 4, White);
                    for (int x = 16; x < 112; x += 9) c.Rect(x, 6, 1, 18, dark);
                    break;
            }
            // Visage
            Color32 skinDark = Shade(skin, 0.82f);
            switch (variant % 6)
            {
                case 1: // taches de rousseur
                    int[] f = { 44, 74, 48, 71, 52, 75, 76, 74, 80, 71, 84, 75, 46, 70, 82, 70 };
                    for (int i = 0; i < f.Length; i += 2) c.Set(f[i], f[i + 1], Shade(skin, 0.7f));
                    break;
                case 2: // rides
                    c.Rect(50, 98, 28, 1, skinDark); c.Rect(52, 101, 24, 1, skinDark);
                    c.Rect(43, 80, 2, 1, skinDark); c.Rect(84, 80, 2, 1, skinDark);
                    c.Line(52, 66, 55, 62, skinDark); c.Line(76, 66, 73, 62, skinDark);
                    break;
                case 3: // barbe naissante
                    if (!beard) for (int y = 46; y < 58; y += 2) for (int x = 46 + (y % 4); x < 82; x += 4) c.Set(x, y, Shade(hair, 0.9f));
                    break;
                case 4: // joues roses
                    c.Ellipse(46, 72, 5, 3, Rgba(230, 110, 110, 110));
                    c.Ellipse(82, 72, 5, 3, Rgba(230, 110, 110, 110));
                    break;
                case 5: // grain de beauté et petite cicatrice
                    c.Rect(80, 64, 2, 2, Rgb(90, 55, 40));
                    c.Line(42, 96, 46, 90, Shade(skin, 0.7f));
                    break;
            }
            // Bouche : sourire, neutre ou moue
            if (!beard)
            {
                switch (variant % 3)
                {
                    case 0: c.Set(54, 61, Rgb(150, 80, 70)); c.Set(73, 61, Rgb(150, 80, 70)); break;
                    case 2: c.Set(54, 58, Rgb(150, 80, 70)); c.Set(73, 58, Rgb(150, 80, 70)); break;
                }
            }
            // Nez plus marqué et reflets dans les cheveux
            c.Rect(60, 70, 2, 2, skinDark);
            if (hairStyle == HairShort || hairStyle == HairLong || hairStyle == HairBun)
            {
                Color32 shine = Shade(hair, 1.45f);
                c.Line(48, 112, 56, 116, shine); c.Line(60, 114, 66, 117, shine);
            }
        }

        private static void BustBody(Pix c, Color32 skin, Color32 clothes)
        {
            c.Ellipse(64, 30, 54, 26, clothes);
            c.Rect(10, 0, 108, 30, clothes);
            c.ShadeEllipse(64, 30, 54, 26, clothes, 6);
            c.Rect(84, 0, 34, 30, Shade(clothes, 0.78f));
            c.Rect(55, 34, 18, 16, skin);
            c.Rect(66, 34, 7, 16, Shade(skin, 0.8f));
            for (int y = 28; y < 46; y++) c.Rect(64 - (46 - y) / 2 - 2, y, (46 - y) + 4, 1, Shade(clothes, 0.7f)); // col
            c.Rect(55, 34, 18, 12, skin);
        }

        private static void Face(Pix c, Color32 skin, Color32 brows)
        {
            c.Ellipse(35, 80, 4, 7, skin);
            c.Ellipse(93, 80, 4, 7, Shade(skin, 0.8f));
            c.Ellipse(64, 80, 28, 36, skin);
            c.ShadeEllipse(64, 80, 28, 36, skin, 5);
            c.Rect(46, 82, 10, 6, White);
            c.Rect(72, 82, 10, 6, White);
            c.Rect(50, 82, 4, 6, Rgb(70, 50, 40));
            c.Rect(76, 82, 4, 6, Rgb(70, 50, 40));
            c.Rect(45, 91, 12, 2, brows);
            c.Rect(71, 91, 12, 2, brows);
            c.Rect(62, 70, 4, 9, Shade(skin, 0.8f));
            c.Rect(55, 59, 18, 2, Rgb(150, 80, 70));
            c.Rect(57, 57, 14, 2, Shade(skin, 0.85f));
        }

        // ================================================================ Boss de la campagne en 12 mois (2026-11-22)

        /// <summary>
        /// Dessine les images des 6 boss ajoutés pour la campagne en 12 mois (portrait 256×256, silhouette en boutique
        /// 32×64, projectile 16×16). N'écrase JAMAIS un fichier existant : sans danger pour les dessins de l'auteur.
        /// </summary>
        public static void DrawNewBossArtIfMissing()
        {
            SaveIfMissing("Portraits/boss_clockmaker.png", 256, 256, 2, Clockmaker);
            SaveIfMissing("Portraits/boss_mirror_bride.png", 256, 256, 2, MirrorBride);
            SaveIfMissing("Portraits/boss_rat_king.png", 256, 256, 2, RatKing);
            SaveIfMissing("Portraits/boss_bailiff.png", 256, 256, 2, Bailiff);
            SaveIfMissing("Portraits/boss_showman.png", 256, 256, 2, Showman);
            SaveIfMissing("Portraits/boss_future_you.png", 256, 256, 2, FutureYou);

            SaveIfMissing("Characters/boss_clockmaker_shop.png", 32, 64, 1, c => NewBossShop(c, 0));
            SaveIfMissing("Characters/boss_mirror_bride_shop.png", 32, 64, 1, c => NewBossShop(c, 1));
            SaveIfMissing("Characters/boss_rat_king_shop.png", 32, 64, 1, c => NewBossShop(c, 2));
            SaveIfMissing("Characters/boss_bailiff_shop.png", 32, 64, 1, c => NewBossShop(c, 3));
            SaveIfMissing("Characters/boss_showman_shop.png", 32, 64, 1, c => NewBossShop(c, 4));
            SaveIfMissing("Characters/boss_future_you_shop.png", 32, 64, 1, c => NewBossShop(c, 5));

            SaveIfMissing("UI/proj_gear.png", 16, 16, 1, c => { c.Ellipse(8, 8, 6, 6, Rgb(190, 160, 90)); for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4f; c.Rect(8 + Mathf.RoundToInt(Mathf.Cos(a) * 6.5f) - 1, 8 + Mathf.RoundToInt(Mathf.Sin(a) * 6.5f) - 1, 2, 2, Rgb(170, 140, 70)); } c.Ellipse(8, 8, 2, 2, Ink); c.Outline(Ink); });
            SaveIfMissing("UI/proj_shard.png", 16, 16, 1, c => { for (int y = 2; y < 15; y++) { int w = Mathf.Max(1, (y - 1) / 3); c.Rect(6, y, w, 1, Rgb(200, 220, 235)); } c.Line(7, 4, 8, 12, White); c.Outline(Rgb(60, 70, 90)); });
            SaveIfMissing("UI/proj_rat.png", 16, 16, 1, c => { c.Ellipse(8, 8, 5, 3, Rgb(110, 100, 95)); c.Ellipse(12, 9, 2, 2, Rgb(130, 120, 115)); c.Set(13, 10, Rgb(220, 40, 40)); c.Line(3, 8, 1, 5, Rgb(200, 150, 150)); c.Outline(Ink); });
            SaveIfMissing("UI/proj_seal.png", 16, 16, 1, c => { c.Ellipse(8, 8, 6, 6, Rgb(170, 25, 35)); c.Ellipse(8, 8, 3.5f, 3.5f, Rgb(200, 45, 55)); c.Rect(7, 6, 2, 5, Rgb(120, 15, 25)); c.Outline(Ink); });
            SaveIfMissing("UI/proj_ticket.png", 16, 16, 1, c => { c.Rect(2, 5, 12, 7, Rgb(240, 200, 90)); c.Rect(4, 7, 8, 3, Rgb(200, 50, 50)); c.Set(2, 8, Clear); c.Set(13, 8, Clear); c.Outline(Ink); });
            SaveIfMissing("UI/proj_key.png", 16, 16, 1, c => { c.Ring(5, 10, 3, 3, 1.2f, Gold); c.Rect(7, 9, 7, 2, Gold); c.Rect(11, 6, 2, 3, Gold); c.Rect(13, 7, 1, 2, Gold); c.Outline(Ink); });
            AssetDatabase.SaveAssets();
        }

        private static void SaveIfMissing(string relative, int width, int height, int scale, Action<Pix> paint)
        {
            if (File.Exists(Path.GetFullPath(Root + relative))) return;
            Save(relative, width, height, scale, paint);
        }

        /// <summary>L'Horloger : tablier de cuir, loupe vissée à l'œil, cadrans à la place des pupilles, engrenages.</summary>
        private static void Clockmaker(Pix c)
        {
            Color32 skin = Rgb(205, 190, 170), apron = Rgb(110, 75, 45), brass = Rgb(200, 165, 80);
            BossFace(c, skin, Rgb(60, 55, 70), White);
            c.Rect(34, 4, 60, 34, apron); c.Rect(34, 34, 60, 3, Shade(apron, 0.7f));
            c.Ring(51, 85, 4, 4, 1f, Ink); c.Line(51, 85, 51, 88, Ink);
            c.Ring(77, 85, 9, 9, 2f, brass); c.Ellipse(77, 85, 6, 6, Rgb(200, 225, 235)); c.Line(77, 85, 80, 88, Ink); c.Line(77, 85, 77, 90, Ink);
            c.Rect(54, 58, 20, 2, Ink);
            c.Rect(36, 108, 56, 6, Rgb(60, 55, 70));
            for (int i = 0; i < 3; i++) { int x = 18 + i * 46, y = 110 - (i % 2) * 70; c.Ring(x, y, 9, 9, 3f, brass); c.Ellipse(x, y, 3, 3, brass); }
            for (int i = 0; i < 12; i++) c.Rect(60 + (i % 4) * 3, 14 + (i / 4) * 5, 2, 2, Shade(brass, 0.8f));
            c.Outline(Ink);
        }

        /// <summary>Celle du Miroir : mariée au voile blanc, dans un cadre de miroir fêlé, yeux d'argent.</summary>
        private static void MirrorBride(Pix c)
        {
            Color32 frame = Rgb(190, 160, 90), glass = Rgb(150, 170, 190), skin = Rgb(225, 228, 235), veil = Rgb(240, 240, 245);
            c.Ellipse(64, 70, 58, 62, frame);
            c.Ellipse(64, 70, 52, 56, glass);
            c.Ellipse(64, 84, 36, 42, veil);
            BossFace(c, skin, Rgb(235, 235, 240), Rgb(190, 200, 210));
            c.Rect(56, 58, 16, 2, Rgb(150, 120, 140));
            c.Line(20, 110, 50, 70, White); c.Line(50, 70, 44, 40, White); c.Line(50, 70, 70, 58, White);
            c.Line(100, 30, 84, 52, White); c.Line(84, 52, 108, 64, White);
            for (int i = 0; i < 5; i++) c.Ellipse(44 + i * 10, 18, 3, 3, Rgb(250, 250, 255));
            c.Outline(Ink);
        }

        /// <summary>Le Roi des Rats : une masse de rats aux queues nouées, une couronne rouillée, des dizaines d'yeux.</summary>
        private static void RatKing(Pix c)
        {
            Color32 fur = Rgb(105, 95, 90), dark = Rgb(75, 68, 66), crown = Rgb(170, 140, 60);
            c.Ellipse(64, 56, 54, 44, fur);
            c.ShadeEllipse(64, 56, 54, 44, fur, 6);
            for (int i = 0; i < 9; i++)
            {
                int x = 22 + (i % 3) * 42 + (i / 3 % 2) * 10, y = 30 + (i / 3) * 26;
                c.Ellipse(x, y, 11, 8, i % 2 == 0 ? fur : dark);
                c.Ellipse(x + 9, y + 2, 5, 4, Shade(fur, 1.1f));
                c.Rect(x + 11, y + 3, 2, 2, Rgb(220, 30, 40));
                c.Ellipse(x + 2, y + 8, 3, 3, Rgb(200, 150, 150));
            }
            for (int i = 0; i < 6; i++) c.Line(40 + i * 9, 8, 64 + (i - 3) * 3, 20, Rgb(200, 150, 150));
            c.Rect(40, 96, 48, 12, crown);
            for (int i = 0; i < 5; i++) c.Rect(40 + i * 11, 106, 5, 10, crown);
            for (int i = 0; i < 3; i++) c.Ellipse(50 + i * 14, 101, 2.5f, 2.5f, Rgb(120, 30, 40));
            c.Outline(Ink);
        }

        /// <summary>L'Huissier : Maître Ferrand, chapeau melon, lunettes, teint gris de fantôme, liasse de papiers.</summary>
        private static void Bailiff(Pix c)
        {
            Color32 skin = Rgb(185, 195, 205), coat = Rgb(35, 35, 45);
            BossFace(c, skin, coat, Rgb(240, 240, 250));
            c.Ring(51, 85, 8, 6, 1.5f, Ink); c.Ring(77, 85, 8, 6, 1.5f, Ink); c.Rect(59, 86, 10, 1, Ink);
            c.Rect(54, 58, 20, 2, Ink);
            c.Ellipse(64, 112, 30, 12, coat); c.Rect(26, 104, 76, 5, coat);
            for (int y = 2; y < 28; y++) c.Rect(64 - (28 - y) / 5, y, (28 - y) / 3 + 1, 1, White);
            c.Rect(94, 6, 22, 28, Rgb(235, 228, 210));
            for (int y = 10; y < 30; y += 3) c.Rect(97, y, 16, 1, Rgb(140, 130, 120));
            c.Ellipse(110, 10, 4, 4, Rgb(170, 25, 35));
            for (int i = 0; i < 4; i++) c.Rect(8 + i * 4, 40 + i * 12, 2, 8, Rgba(200, 210, 230, 120));
            c.Outline(Ink);
        }

        /// <summary>Le Forain : veste rayée rouge et blanc, haut-de-forme, sourire trop large aux dents d'or.</summary>
        private static void Showman(Pix c)
        {
            Color32 skin = Rgb(235, 200, 170), red = Rgb(190, 40, 45);
            BossFace(c, skin, red, Rgb(30, 25, 30));
            for (int x = 20; x < 108; x += 8) c.Rect(x, 0, 4, 34, White);
            c.Ellipse(64, 60, 18, 6, Rgb(60, 20, 30));
            for (int i = 0; i < 7; i++) c.Rect(48 + i * 5, 60, 3, 4, i % 2 == 0 ? Gold : White);
            c.Rect(46, 86, 4, 4, White); c.Rect(78, 86, 4, 4, White);
            c.Rect(30, 108, 68, 6, Rgb(30, 25, 30)); c.Rect(42, 113, 44, 15, Rgb(30, 25, 30)); c.Rect(42, 113, 44, 3, red);
            for (int i = 0; i < 4; i++) { c.Rect(6 + i * 3, 20 + i * 20, 12, 7, Rgb(240, 200, 90)); c.Rect(9 + i * 3, 22 + i * 20, 6, 3, red); }
            c.Outline(Ink);
        }

        /// <summary>Celui que tu deviens : le vendeur en costume noir, cravate rouge, yeux blancs, sans ombre.</summary>
        private static void FutureYou(Pix c)
        {
            Color32 skin = Rgb(220, 190, 160), suit = Rgb(25, 25, 32), hair = Rgb(80, 50, 30);
            BossFace(c, skin, suit, White);
            c.Ellipse(64, 108, 30, 14, hair); c.Rect(36, 98, 56, 10, hair);
            c.Rect(46, 84, 10, 4, Rgb(255, 255, 255)); c.Rect(72, 84, 10, 4, Rgb(255, 255, 255));
            c.Rect(52, 58, 24, 2, Ink); c.Rect(52, 60, 3, 2, Ink); c.Rect(73, 60, 3, 2, Ink);
            for (int y = 2; y < 30; y++) c.Rect(64 - (30 - y) / 4, y, (30 - y) / 2 + 1, 1, White);
            c.Rect(61, 4, 6, 26, Rgb(170, 20, 30));
            c.Ring(104, 20, 6, 6, 2f, Gold); c.Rect(108, 18, 12, 3, Gold);
            c.Outline(Ink);
        }

        /// <summary>Silhouettes en boutique des 6 nouveaux boss.</summary>
        private static void NewBossShop(Pix c, int boss)
        {
            switch (boss)
            {
                case 0: // Horloger : tablier, loupe dorée
                    Person(c, Rgb(60, 55, 70), Rgb(50, 45, 55), Rgb(205, 190, 170), Rgb(200, 200, 205), 0, true, false);
                    c.Set(19, 50, Rgb(200, 165, 80)); c.Set(20, 50, Rgb(200, 165, 80));
                    break;
                case 1: // Mariée du miroir : longue robe blanche, voile
                    Person(c, Rgb(235, 235, 240), Rgb(235, 235, 240), Rgb(225, 228, 235), Rgb(240, 240, 245), 0, false, false);
                    c.Rect(8, 0, 17, 20, Rgb(235, 235, 240));
                    c.Ellipse(16, 52, 10, 11, Rgba(245, 245, 250, 150));
                    break;
                case 2: // Roi des Rats : manteau gris trop large, couronne rouillée
                    Person(c, Rgb(105, 95, 90), Rgb(75, 68, 66), Rgb(190, 175, 165), Rgb(105, 95, 90), 0, false, false);
                    c.Rect(5, 18, 22, 22, Rgb(105, 95, 90));
                    c.Rect(11, 57, 10, 3, Rgb(170, 140, 60)); c.Set(11, 60, Rgb(170, 140, 60)); c.Set(16, 60, Rgb(170, 140, 60)); c.Set(20, 60, Rgb(170, 140, 60));
                    c.Set(7, 26, Rgb(220, 30, 40)); c.Set(24, 30, Rgb(220, 30, 40));
                    break;
                case 3: // Huissier : manteau noir, chapeau melon, teint gris
                    Person(c, Rgb(35, 35, 45), Rgb(30, 30, 38), Rgb(185, 195, 205), Rgb(35, 35, 45), 0, false, false);
                    c.Ellipse(16, 58, 6, 4, Rgb(30, 30, 38)); c.Rect(9, 56, 14, 1, Rgb(30, 30, 38));
                    c.Rect(23, 30, 5, 7, Rgb(235, 228, 210));
                    break;
                case 4: // Forain : veste rayée, haut-de-forme
                    Person(c, Rgb(190, 40, 45), Rgb(30, 25, 30), Rgb(235, 200, 170), Rgb(30, 25, 30), 0, false, false);
                    for (int y = 22; y < 40; y += 3) c.Rect(10, y, 13, 1, White);
                    c.Rect(9, 56, 14, 2, Rgb(30, 25, 30)); c.Rect(11, 57, 10, 7, Rgb(30, 25, 30)); c.Rect(11, 58, 10, 1, Rgb(190, 40, 45));
                    break;
                default: // Celui que tu deviens : costume noir, cravate rouge, cheveux du vendeur
                    Person(c, Rgb(25, 25, 32), Rgb(25, 25, 32), Rgb(220, 190, 160), Rgb(80, 50, 30), 0, false, false);
                    c.Rect(15, 22, 3, 16, Rgb(170, 20, 30));
                    c.Rect(12, 49, 2, 2, White); c.Rect(18, 49, 2, 2, White);
                    break;
            }
            c.Outline(Ink);
        }

        // ================================================================ Boss

        private static void BossFace(Pix c, Color32 skin, Color32 clothes, Color32 eyes)
        {
            BustBody(c, skin, clothes);
            c.Ellipse(64, 80, 28, 36, skin);
            c.ShadeEllipse(64, 80, 28, 36, skin, 6);
            c.Rect(46, 82, 10, 6, eyes);
            c.Rect(72, 82, 10, 6, eyes);
            c.Rect(45, 90, 12, 2, Ink); c.Rect(71, 90, 12, 2, Ink);
            c.Rect(62, 70, 4, 9, Shade(skin, 0.75f));
        }

        private static void Collector(Pix c)
        {
            Color32 skin = Rgb(175, 170, 165), coat = Rgb(45, 40, 50);
            BossFace(c, skin, coat, Gold);
            c.Rect(52, 58, 24, 3, Ink);
            c.Rect(54, 55, 2, 3, White); c.Rect(60, 55, 2, 3, White); c.Rect(66, 55, 2, 3, White); c.Rect(72, 55, 2, 3, White);
            c.Rect(26, 108, 76, 7, coat);
            c.Rect(40, 114, 48, 14, coat);
            c.Rect(40, 114, 48, 3, Rgb(130, 30, 40));
            c.Ring(77, 85, 8, 7, 1.5f, Gold); c.Line(85, 85, 90, 60, Gold);
            for (int i = 0; i < 4; i++) c.Ellipse(24 + i * 4, 16 + i * 5, 5, 3, Gold);
            c.Outline(Ink);
        }

        private static void MistLady(Pix c)
        {
            Color32 skin = Rgb(215, 220, 228), dress = Rgb(80, 85, 105), veil = Rgb(150, 150, 170);
            c.Ellipse(64, 84, 38, 44, veil);
            c.Rect(26, 20, 76, 64, veil);
            BossFace(c, skin, dress, Rgb(20, 20, 30));
            c.Rect(56, 58, 16, 2, Rgb(90, 60, 90));
            c.Rect(50, 74, 2, 8, Rgb(150, 190, 230)); c.Rect(78, 70, 2, 10, Rgb(150, 190, 230));
            for (int y = 92; y < 124; y += 3) c.Rect(32, y, 64, 1, Shade(veil, 0.9f));
            c.Ellipse(64, 6, 60, 8, Rgb(190, 195, 205));
            c.Outline(Ink);
        }

        private static void FrostMerchant(Pix c)
        {
            Color32 skin = Rgb(170, 210, 240), coat = Rgb(60, 90, 150);
            BossFace(c, skin, coat, White);
            c.Rect(52, 58, 24, 3, Rgb(40, 60, 110));
            c.Rect(46, 46, 36, 10, White); c.Rect(52, 40, 24, 8, White); // barbe de givre
            for (int i = 0; i < 6; i++) c.Rect(38 + i * 9, 112, 6, 8 + (i % 2) * 8, Rgb(220, 245, 255));
            c.Rect(36, 110, 56, 4, Rgb(220, 245, 255));
            c.Rect(10, 24, 108, 4, White);
            for (int i = 0; i < 5; i++) c.Rect(20 + i * 20, 10, 3, 6, Rgb(200, 235, 255));
            c.Outline(Ink);
        }

        private static void SnowThing(Pix c)
        {
            Color32 fur = Rgb(232, 232, 238), dark = Rgb(190, 190, 205);
            c.Ellipse(64, 50, 62, 50, fur);
            c.Ellipse(64, 86, 40, 40, fur);
            c.ShadeEllipse(64, 70, 62, 60, fur, 8);
            for (int i = 0; i < 12; i++) c.Rect(8 + i * 10, 96 - (i % 3) * 6, 4, 10, dark);
            c.Ellipse(64, 66, 22, 14, Rgb(60, 20, 30));
            for (int i = 0; i < 6; i++) { c.Rect(46 + i * 7, 72, 4, 7, White); c.Rect(48 + i * 6, 54, 3, 6, White); }
            c.Rect(46, 82, 10, 6, Rgb(200, 30, 40)); c.Rect(72, 82, 10, 6, Rgb(200, 30, 40));
            c.Rect(59, 96, 10, 5, Rgb(200, 30, 40));
            c.Outline(Ink);
        }

        private static void Bloom(Pix c)
        {
            Color32 skin = Rgb(150, 190, 110), dress = Rgb(70, 110, 50), petal = Rgb(250, 120, 180);
            BossFace(c, skin, dress, petal);
            c.Rect(54, 58, 20, 3, Rgb(60, 90, 40));
            c.Line(40, 60, 36, 40, Rgb(60, 100, 40)); c.Line(88, 60, 94, 38, Rgb(60, 100, 40));
            for (int i = 0; i < 5; i++)
            {
                int x = 34 + i * 15, y = 114 + (i % 2) * 4;
                c.Ellipse(x, y, 6, 6, petal);
                c.Ellipse(x, y, 2.5f, 2.5f, Gold);
            }
            for (int i = 0; i < 6; i++) c.Ellipse(20 + i * 18, 18 + (i % 2) * 6, 4, 4, Shade(petal, 0.85f));
            c.Outline(Ink);
        }

        private static void Landlord(Pix c)
        {
            Color32 skin = Rgb(220, 180, 150), suit = Rgb(30, 30, 38);
            c.Line(36, 110, 26, 126, Ink); c.Line(37, 110, 27, 126, Ink); c.Line(38, 108, 30, 124, Ink);
            c.Line(92, 110, 102, 126, Ink); c.Line(91, 110, 101, 126, Ink); c.Line(90, 108, 98, 124, Ink);
            BossFace(c, skin, suit, Rgb(230, 30, 30));
            c.Ellipse(64, 110, 30, 10, Rgb(40, 35, 35));
            c.Rect(50, 58, 28, 2, Ink);
            c.Rect(50, 60, 3, 2, Ink); c.Rect(75, 60, 3, 2, Ink); // sourire
            for (int y = 2; y < 30; y++) c.Rect(64 - (30 - y) / 4, y, (30 - y) / 2 + 1, 1, White); // chemise
            c.Rect(61, 4, 6, 26, Rgb(170, 20, 30));
            c.Rect(96, 8, 16, 20, White);
            for (int y = 11; y < 26; y += 3) c.Rect(98, y, 12, 1, Rgb(150, 150, 150));
            c.Rect(104, 12, 6, 4, Rgb(170, 20, 30));
            c.Outline(Ink);
        }
    }
}
