using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CursedCommerce.EditorTools
{
    /// <summary>
    /// Génère des sons TEMPORAIRES (synthèse très simple) dans Assets/Audio/Sfx.
    /// Pour mettre tes sons : écrase le .wav par le tien, même nom (le GUID est gardé, rien à relier).
    /// Ne remplace jamais un fichier existant.
    /// </summary>
    public static class PlaceholderSoundGenerator
    {
        private const string Folder = "Assets/Audio/Sfx/";
        private const int SampleRate = 22050;

        private delegate float Synth(float t, float duration);

        [MenuItem("Cursed Commerce/Générer les sons temporaires manquants")]
        public static void GenerateMissing()
        {
            int created = 0;
            created += Make("door_bell.wav", 0.6f, (t, d) => Decay(t, d, 3f) * (0.6f * Sine(t, t < 0.15f ? 1320f : 990f)));
            created += Make("gunshot.wav", 0.35f, (t, d) => Decay(t, d, 9f) * Noise() * 0.9f);
            created += Make("hurt.wav", 0.3f, (t, d) => Decay(t, d, 4f) * 0.6f * Square(t, Mathf.Lerp(220f, 90f, t / d)));
            created += Make("coins.wav", 0.35f, (t, d) => Decay(t, d, 6f) * 0.5f * Sine(t, t < 0.1f ? 1800f : 2400f));
            created += Make("dialogue_blip.wav", 0.05f, (t, d) => 0.35f * Square(t, 520f) * (1f - t / d));
            created += Make("qte_success.wav", 0.25f, (t, d) => Decay(t, d, 3f) * 0.5f * Sine(t, t < 0.1f ? 880f : 1320f));
            created += Make("qte_fail.wav", 0.35f, (t, d) => Decay(t, d, 3f) * 0.5f * Square(t, 110f));
            AssetDatabase.Refresh();
            Debug.Log($"Sons temporaires : {created} créé(s) dans {Folder}");
        }

        private static int Make(string fileName, float duration, Synth synth)
        {
            string path = Path.GetFullPath(Folder + fileName);
            if (File.Exists(path)) return 0;
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? throw new InvalidOperationException(path));
            int count = Mathf.RoundToInt(duration * SampleRate);
            var samples = new short[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                samples[i] = (short)(Mathf.Clamp(synth(t, duration), -1f, 1f) * short.MaxValue);
            }
            WriteWav(path, samples);
            return 1;
        }

        private static float Sine(float t, float frequency) => Mathf.Sin(2f * Mathf.PI * frequency * t);
        private static float Square(float t, float frequency) => Sine(t, frequency) >= 0f ? 1f : -1f;
        private static float Noise() => UnityEngine.Random.Range(-1f, 1f);
        private static float Decay(float t, float duration, float sharpness) => Mathf.Exp(-sharpness * t / duration);

        private static void WriteWav(string path, short[] samples)
        {
            using (var writer = new BinaryWriter(File.Create(path)))
            {
                int dataSize = samples.Length * 2;
                writer.Write(new[] { 'R', 'I', 'F', 'F' });
                writer.Write(36 + dataSize);
                writer.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                writer.Write(16);
                writer.Write((short)1);          // PCM
                writer.Write((short)1);          // mono
                writer.Write(SampleRate);
                writer.Write(SampleRate * 2);    // octets par seconde
                writer.Write((short)2);          // octets par échantillon
                writer.Write((short)16);         // bits
                writer.Write(new[] { 'd', 'a', 't', 'a' });
                writer.Write(dataSize);
                foreach (short sample in samples) writer.Write(sample);
            }
        }
    }
}
