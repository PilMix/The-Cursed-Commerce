using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using CursedCommerce.Config;
using UnityEditor;
using UnityEngine;

namespace CursedCommerce.EditorTools
{
    /// <summary>
    /// Génère des sons TEMPORAIRES (synthèse en code) dans Assets/Audio/Sfx, puis les range dans les champs vides
    /// de chaque asset <see cref="AudioConfig"/>.
    /// Pour mettre tes sons : écrase le .wav par le tien, même nom (le GUID est gardé, rien à relier).
    /// Ne remplace jamais un fichier existant ni un son déjà choisi dans l'Inspector.
    /// </summary>
    public static class PlaceholderSoundGenerator
    {
        private const string Folder = "Assets/Audio/Sfx/";
        private const int Rate = 22050;

        /// <summary>Nom du fichier » champ de l'AudioConfig où le ranger.</summary>
        private static readonly (string file, string field, Func<float[]> make)[] Sounds =
        {
            ("door_bell.wav", nameof(AudioConfig.doorBell), DoorBell),
            ("gunshot.wav", nameof(AudioConfig.gunshot), Gunshot),
            ("hurt.wav", nameof(AudioConfig.hurt), Hurt),
            ("coins.wav", nameof(AudioConfig.coins), Coins),
            ("dialogue_blip.wav", nameof(AudioConfig.dialogueBlip), Blip),
            ("qte_success.wav", nameof(AudioConfig.qteSuccess), QteSuccess),
            ("qte_fail.wav", nameof(AudioConfig.qteFail), QteFail),
            ("detector_beep.wav", nameof(AudioConfig.detectorBeep), DetectorBeep),
            ("reload.wav", nameof(AudioConfig.reload), Reload),
            ("empty_click.wav", nameof(AudioConfig.emptyClick), EmptyClick),
            ("scream.wav", nameof(AudioConfig.scream), Scream),
            ("camera_shutter.wav", nameof(AudioConfig.cameraShutter), CameraShutter),
            ("light_switch.wav", nameof(AudioConfig.lightSwitch), LightSwitch),
            ("page_turn.wav", nameof(AudioConfig.pageTurn), PageTurn),
            ("ui_click.wav", nameof(AudioConfig.uiClick), UiClick),
            ("objective_done.wav", nameof(AudioConfig.objectiveDone), ObjectiveDone),
            ("end_sting.wav", nameof(AudioConfig.endSting), EndSting),
            ("loop_clock.wav", nameof(AudioConfig.shopAmbience), ClockLoop),
            ("loop_heartbeat.wav", nameof(AudioConfig.heartbeat), HeartbeatLoop),
            ("loop_power_hum.wav", nameof(AudioConfig.powerHum), PowerHumLoop),
        };

        /// <summary>Niveaux réduits pour les sons forts ou très fréquents (sinon crête à 0,9).</summary>
        private static readonly Dictionary<string, float> Peaks = new Dictionary<string, float>
        {
            { "detector_beep.wav", 0.4f },
            { "dialogue_blip.wav", 0.55f },
            { "ui_click.wav", 0.5f },
            { "qte_success.wav", 0.7f },
            { "page_turn.wav", 0.6f },
            { "loop_clock.wav", 0.5f },
            { "loop_power_hum.wav", 0.5f },
        };

        private static System.Random random;

        [MenuItem("Cursed Commerce/Générer les sons temporaires manquants")]
        public static void GenerateMissing()
        {
            int created = 0;
            foreach (var sound in Sounds)
            {
                string path = Path.GetFullPath(Folder + sound.file);
                if (File.Exists(path)) continue;
                random = new System.Random(sound.file.GetHashCode()); // même fichier = même son
                Directory.CreateDirectory(Path.GetDirectoryName(path) ?? throw new InvalidOperationException(path));
                WriteWav(path, Normalize(sound.make(), Peaks.TryGetValue(sound.file, out float peak) ? peak : 0.9f));
                created++;
            }
            AssetDatabase.Refresh();
            int assigned = AssignToConfigs();
            Debug.Log($"Sons temporaires : {created} créé(s) dans {Folder}, {assigned} champ(s) rempli(s) dans les réglages audio.");
        }

        /// <summary>Range chaque son dans le champ correspondant des AudioConfig, s'il est vide.</summary>
        private static int AssignToConfigs()
        {
            int assigned = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(AudioConfig)))
            {
                var config = AssetDatabase.LoadAssetAtPath<AudioConfig>(AssetDatabase.GUIDToAssetPath(guid));
                if (config == null) continue;
                foreach (var sound in Sounds)
                {
                    FieldInfo field = typeof(AudioConfig).GetField(sound.field);
                    var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Folder + sound.file);
                    if (field == null || clip == null || field.GetValue(config) as AudioClip != null) continue;
                    field.SetValue(config, clip);
                    assigned++;
                }
                EditorUtility.SetDirty(config);
            }
            AssetDatabase.SaveAssets();
            return assigned;
        }

        // ───────────────────────────── Sons ─────────────────────────────

        private static float[] DoorBell()
        {
            // Clochette de boutique : deux tintements, partiels inharmoniques d'une petite cloche.
            float[] s = Buffer(1.4f);
            Bell(s, 0f, 1568f, 0.9f, 1.1f);
            Bell(s, 0.13f, 1318f, 0.7f, 1.2f);
            return s;
        }

        private static float[] Gunshot()
        {
            // Claquement (bruit très bref) + souffle filtré qui s'assombrit + coup sourd grave + écho de la pièce.
            float[] s = Buffer(0.9f);
            float low = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                float t = T(i);
                float n = Noise();
                float cutoff = Mathf.Lerp(0.9f, 0.04f, Mathf.Clamp01(t / 0.25f));
                low += cutoff * (n - low);
                float crack = t < 0.012f ? n * 1.2f : 0f;
                float body = low * Mathf.Exp(-t * 9f) * 1.4f;
                float thump = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(110f, 40f, Mathf.Clamp01(t / 0.15f)) * t) * Mathf.Exp(-t * 14f);
                s[i] = crack + body + thump * 0.9f;
            }
            Echo(s, 0.09f, 0.25f, 3);
            // Saturation douce : le corps du tir gagne en puissance sans que le claquement écrase tout.
            Normalize(s, 1f);
            for (int i = 0; i < s.Length; i++) s[i] = (float)Math.Tanh(s[i] * 4f);
            return s;
        }

        private static float[] Hurt()
        {
            // Choc sourd + craquement + râle descendant.
            float[] s = Buffer(0.45f);
            float low = 0f;
            float phase = 0f;
            lowGroan = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                float t = T(i);
                low += 0.15f * (Noise() - low);
                float thud = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(90f, 45f, t / 0.2f) * t) * Mathf.Exp(-t * 16f);
                phase += Mathf.Lerp(190f, 85f, t / 0.45f) / Rate;
                float groan = Saw(phase) * Envelope(t, 0.02f, 0.45f) * 0.35f;
                s[i] = thud + low * Mathf.Exp(-t * 20f) * 1.5f + Lowpass1(groan, ref lowGroan, 0.2f);
            }
            return s;
        }
        private static float lowGroan;

        private static float[] Coins()
        {
            // Quelques pièces qui tintent les unes contre les autres.
            float[] s = Buffer(0.7f);
            float[] times = { 0f, 0.05f, 0.11f, 0.15f, 0.24f, 0.31f };
            foreach (float start in times)
            {
                float f = 2600f + (float)random.NextDouble() * 2400f;
                Bell(s, start, f, 0.35f + (float)random.NextDouble() * 0.25f, 0.18f);
            }
            return s;
        }

        private static float[] Blip()
        {
            // « Bla » doux : carré filtré, attaque et chute rapides (la hauteur varie au jeu).
            float[] s = Buffer(0.07f);
            float low = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                float t = T(i);
                float sq = Square(t, 330f) * 0.6f + Square(t, 660f) * 0.2f;
                low += 0.25f * (sq - low);
                s[i] = low * Envelope(t, 0.005f, 0.07f);
            }
            return s;
        }

        private static float[] QteSuccess()
        {
            // Deux notes montantes, claires.
            float[] s = Buffer(0.35f);
            Tone(s, 0f, 0.12f, 784f, 0.6f);
            Tone(s, 0.08f, 0.27f, 1175f, 0.6f);
            return s;
        }

        private static float[] QteFail()
        {
            // Bourdon grave et dissonant qui descend.
            float[] s = Buffer(0.5f);
            float p1 = 0f, p2 = 0f, low = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                float t = T(i);
                float f = Mathf.Lerp(140f, 70f, t / 0.5f);
                p1 += f / Rate;
                p2 += f * 1.06f / Rate;
                float v = (Saw(p1) + Saw(p2)) * 0.5f;
                low += 0.12f * (v - low);
                s[i] = low * Envelope(t, 0.01f, 0.5f);
            }
            return s;
        }

        private static float[] DetectorBeep()
        {
            // Deux bips électroniques.
            float[] s = Buffer(0.4f);
            for (int i = 0; i < s.Length; i++)
            {
                float t = T(i);
                bool on = t < 0.11f || (t > 0.18f && t < 0.29f);
                s[i] = on ? Square(t, 1050f) * 0.35f : 0f;
            }
            return Smooth(s, 0.5f);
        }

        private static float[] Reload()
        {
            // Barillet qui tourne (cliquets) puis claque en place.
            float[] s = Buffer(0.75f);
            for (int k = 0; k < 6; k++) Click(s, 0.04f + k * 0.065f, 0.25f, 3500f);
            Click(s, 0.5f, 0.9f, 1400f);
            Click(s, 0.515f, 0.5f, 2600f);
            return s;
        }

        private static float[] EmptyClick()
        {
            float[] s = Buffer(0.12f);
            Click(s, 0f, 0.7f, 2200f);
            return s;
        }

        private static float[] Scream()
        {
            // Hurlement : plusieurs voix en dents de scie désaccordées, vibrato, souffle ; monte puis retombe.
            float[] s = Buffer(1.6f);
            float[] phases = new float[4];
            float[] detune = { 1f, 1.013f, 0.987f, 1.5f };
            float low = 0f, air = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                float t = T(i);
                float curve = t < 0.35f ? Mathf.Lerp(380f, 760f, t / 0.35f) : Mathf.Lerp(760f, 520f, (t - 0.35f) / 1.25f);
                float vibrato = 1f + 0.03f * Mathf.Sin(2f * Mathf.PI * 7f * t) + 0.01f * Noise();
                float v = 0f;
                for (int k = 0; k < phases.Length; k++)
                {
                    phases[k] += curve * vibrato * detune[k] / Rate;
                    v += Saw(phases[k]) * (k == 3 ? 0.4f : 1f);
                }
                low += 0.3f * (v * 0.3f - low);
                air += 0.5f * (Noise() - air);
                s[i] = (low + air * 0.25f) * Envelope(t, 0.06f, 1.6f);
            }
            Echo(s, 0.12f, 0.3f, 3);
            return s;
        }

        private static float[] CameraShutter()
        {
            // Déclic + petit moteur qui éjecte la photo.
            float[] s = Buffer(0.7f);
            Click(s, 0f, 0.9f, 3000f);
            Click(s, 0.05f, 0.6f, 1800f);
            float low = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                float t = T(i);
                if (t < 0.15f || t > 0.65f) continue;
                low += 0.3f * (Noise() - low);
                float motor = Square(t, 120f) * 0.15f + low * 0.4f;
                s[i] += motor * Envelope(t - 0.15f, 0.03f, 0.5f) * 0.6f;
            }
            return s;
        }

        private static float[] LightSwitch()
        {
            float[] s = Buffer(0.25f);
            Click(s, 0f, 1f, 900f);
            Click(s, 0.012f, 0.5f, 2400f);
            return s;
        }

        private static float[] PageTurn()
        {
            // Froissement de papier : bruit filtré qui monte puis retombe.
            float[] s = Buffer(0.45f);
            float low = 0f, high = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                float t = T(i);
                float n = Noise();
                low += 0.35f * (n - low);
                high = n - low;
                float grain = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * 30f * t + Noise() * 0.5f);
                s[i] = (high * 0.5f + low * 0.2f) * grain * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 0.42f)) * 0.7f;
            }
            return s;
        }

        private static float[] UiClick()
        {
            float[] s = Buffer(0.05f);
            Click(s, 0f, 0.5f, 1800f);
            return s;
        }

        private static float[] ObjectiveDone()
        {
            // Petit arpège en cloche (do, mi, sol, do).
            float[] s = Buffer(1.1f);
            float[] notes = { 1046f, 1318f, 1568f, 2093f };
            for (int k = 0; k < notes.Length; k++) Bell(s, k * 0.09f, notes[k], 0.55f, 0.6f);
            return s;
        }

        private static float[] EndSting()
        {
            // Accord grave et désaccordé qui gonfle puis s'éteint (fin de partie).
            float[] s = Buffer(3f);
            float[] freqs = { 55f, 82.4f, 116.5f, 110.6f, 164.8f };
            float[] phases = new float[freqs.Length];
            float low = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                float t = T(i);
                float v = 0f;
                for (int k = 0; k < freqs.Length; k++)
                {
                    phases[k] += freqs[k] * (1f - 0.04f * t / 3f) / Rate;
                    v += Saw(phases[k]);
                }
                low += 0.06f * (v / freqs.Length - low);
                s[i] = low * Envelope(t, 0.4f, 3f) * 1.5f;
            }
            Echo(s, 0.2f, 0.35f, 4);
            return s;
        }

        private static float[] ClockLoop()
        {
            // Horloge comtoise feutrée : tic à 0 s, tac à 1 s (boucle de 2 s). Grave et sans bruit, pour ne pas fatiguer.
            float[] s = Buffer(2f);
            SoftKnock(s, 0f, 0.5f, 620f);
            SoftKnock(s, 1f, 0.42f, 480f);
            return s;
        }

        private static float[] HeartbeatLoop()
        {
            // « Boum-boum » grave toutes les 0,8 s.
            float[] s = Buffer(0.8f);
            Thump(s, 0f, 1f);
            Thump(s, 0.18f, 0.7f);
            return s;
        }

        private static float[] PowerHumLoop()
        {
            // Ronronnement électrique grave (50 et 100 Hz), sans grésillement ; ondule lentement ; boucle sans raccord de 2 s.
            float[] s = Buffer(2f);
            for (int i = 0; i < s.Length; i++)
            {
                float t = T(i);
                float hum = Mathf.Sin(2f * Mathf.PI * 50f * t) * 0.6f + Mathf.Sin(2f * Mathf.PI * 100f * t) * 0.4f;
                s[i] = hum * (0.85f + 0.15f * Mathf.Sin(2f * Mathf.PI * 0.5f * t));
            }
            return s;
        }

        // ───────────────────────────── Outils de synthèse ─────────────────────────────

        private static float[] Buffer(float seconds) => new float[Mathf.RoundToInt(seconds * Rate)];
        private static float T(int i) => i / (float)Rate;
        private static float Noise() => (float)(random.NextDouble() * 2.0 - 1.0);
        private static float Square(float t, float f) => Mathf.Sin(2f * Mathf.PI * f * t) >= 0f ? 1f : -1f;
        private static float Saw(float phase) => 2f * (phase - Mathf.Floor(phase)) - 1f;

        /// <summary>Attaque linéaire puis chute exponentielle jusqu'à la fin.</summary>
        private static float Envelope(float t, float attack, float length)
        {
            if (t < 0f || t > length) return 0f;
            if (t < attack) return t / attack;
            return Mathf.Exp(-4f * (t - attack) / Mathf.Max(0.001f, length - attack)) * (1f - (t - attack) / (length - attack) * 0.1f);
        }

        private static float Lowpass1(float v, ref float state, float k)
        {
            state += k * (v - state);
            return state;
        }

        /// <summary>Petite cloche : partiels inharmoniques qui s'éteignent plus vite dans l'aigu.</summary>
        private static void Bell(float[] s, float start, float f, float gain, float length)
        {
            float[] ratios = { 1f, 2.76f, 5.4f, 8.93f };
            float[] gains = { 1f, 0.5f, 0.25f, 0.12f };
            int from = Mathf.RoundToInt(start * Rate);
            for (int i = from; i < s.Length; i++)
            {
                float t = T(i - from);
                if (t > length * 1.5f) break;
                float v = 0f;
                for (int k = 0; k < ratios.Length; k++)
                    v += Mathf.Sin(2f * Mathf.PI * f * ratios[k] * t) * gains[k] * Mathf.Exp(-t * (3f + k * 4f) / length);
                s[i] += v * gain * Mathf.Min(1f, t / 0.002f);
            }
        }

        private static void Tone(float[] s, float start, float length, float f, float gain)
        {
            int from = Mathf.RoundToInt(start * Rate);
            for (int i = from; i < s.Length; i++)
            {
                float t = T(i - from);
                if (t > length) break;
                float v = Mathf.Sin(2f * Mathf.PI * f * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * f * t);
                s[i] += v * gain * Envelope(t, 0.005f, length);
            }
        }

        /// <summary>Déclic mécanique : bruit très bref + résonance.</summary>
        private static void Click(float[] s, float start, float gain, float resonance, bool wood = false)
        {
            int from = Mathf.RoundToInt(start * Rate);
            float decay = wood ? 90f : 160f;
            for (int i = from; i < s.Length; i++)
            {
                float t = T(i - from);
                if (t > 0.08f) break;
                float noise = t < 0.003f ? Noise() : 0f;
                float ring = Mathf.Sin(2f * Mathf.PI * resonance * t) * Mathf.Exp(-t * decay);
                float body = wood ? Mathf.Sin(2f * Mathf.PI * resonance * 0.31f * t) * Mathf.Exp(-t * 60f) * 0.6f : 0f;
                s[i] += (noise * 0.8f + ring + body) * gain;
            }
        }

        /// <summary>Petit choc de bois étouffé : attaque adoucie, aucun bruit blanc.</summary>
        private static void SoftKnock(float[] s, float start, float gain, float f)
        {
            int from = Mathf.RoundToInt(start * Rate);
            for (int i = from; i < s.Length; i++)
            {
                float t = T(i - from);
                if (t > 0.2f) break;
                float v = Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t * 55f) + 0.6f * Mathf.Sin(2f * Mathf.PI * f * 0.4f * t) * Mathf.Exp(-t * 35f);
                s[i] += v * Mathf.Min(1f, t / 0.004f) * gain;
            }
        }

        private static void Thump(float[] s, float start, float gain)
        {
            int from = Mathf.RoundToInt(start * Rate);
            for (int i = from; i < s.Length; i++)
            {
                float t = T(i - from);
                if (t > 0.25f) break;
                float f = Mathf.Lerp(70f, 38f, t / 0.25f);
                s[i] += Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t * 18f) * Mathf.Min(1f, t / 0.008f) * gain;
            }
        }

        /// <summary>Échos décroissants (petite pièce).</summary>
        private static void Echo(float[] s, float delay, float feedback, int count)
        {
            int d = Mathf.RoundToInt(delay * Rate);
            float[] dry = (float[])s.Clone();
            float g = feedback;
            for (int k = 1; k <= count; k++, g *= feedback)
                for (int i = k * d; i < s.Length; i++) s[i] += dry[i - k * d] * g;
        }

        /// <summary>Passe-bas d'un pôle (adoucit les sons carrés).</summary>
        private static float[] Smooth(float[] s, float k)
        {
            float state = 0f;
            for (int i = 0; i < s.Length; i++) s[i] = Lowpass1(s[i], ref state, k);
            return s;
        }

        private static float[] Normalize(float[] s, float peak)
        {
            float max = 0.0001f;
            foreach (float v in s) max = Mathf.Max(max, Mathf.Abs(v));
            float g = peak / max;
            for (int i = 0; i < s.Length; i++) s[i] *= g;
            return s;
        }

        private static void WriteWav(string path, float[] data)
        {
            using (var writer = new BinaryWriter(File.Create(path)))
            {
                int dataSize = data.Length * 2;
                writer.Write(new[] { 'R', 'I', 'F', 'F' });
                writer.Write(36 + dataSize);
                writer.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                writer.Write(16);
                writer.Write((short)1);          // PCM
                writer.Write((short)1);          // mono
                writer.Write(Rate);
                writer.Write(Rate * 2);          // octets par seconde
                writer.Write((short)2);          // octets par échantillon
                writer.Write((short)16);         // bits
                writer.Write(new[] { 'd', 'a', 't', 'a' });
                writer.Write(dataSize);
                foreach (float v in data) writer.Write((short)(Mathf.Clamp(v, -1f, 1f) * short.MaxValue));
            }
        }
    }
}
