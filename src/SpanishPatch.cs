using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Reflection;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;
using TMPro;

[BepInPlugin("local.mystia.es", "Mystia en español", "0.1.1")]
public sealed class SpanishPatch : BasePlugin
{
    private static readonly Dictionary<string, string> Translations = new Dictionary<string, string>(StringComparer.Ordinal);
    private static readonly HashSet<string> Logged = new HashSet<string>(StringComparer.Ordinal);
    private static string directory;



    public override void Load()
    {

        directory = Path.Combine(Paths.BepInExRootPath, "MystiaEsp");
        foreach (string file in Directory.GetFiles(directory, "*.txt"))
            Translations.Add(Path.GetFileNameWithoutExtension(file), File.ReadAllText(file));

        var harmony = new Harmony("local.mystia.es");
        harmony.Patch(AccessTools.PropertySetter(typeof(TMP_Text), "text"), prefix: new HarmonyMethod(typeof(SpanishPatch), nameof(RenderSpanishMarks)));
        int patched = 0;
        foreach (Type type in Assembly.Load("Assembly-CSharp-firstpass").GetTypes())
        {
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (method.Name != "Breach" && method.Name != "BreachAsUTF8") continue;
                ParameterInfo[] args = method.GetParameters();
                if (args.Length == 0 || args[0].ParameterType != typeof(TextAsset)) continue;
                harmony.Patch(method, prefix: new HarmonyMethod(typeof(SpanishPatch), "Translate"));
                patched++;
            }
        }
        Log.LogInfo("MystiaEsp: " + patched + " TSV parsers patched");
    }

    private const string AccentedLetters = "áéíóúüñÁÉÍÓÚÜÑ";
    private const string BaseLetters = "aeiouunAEIOUUN";
    private static readonly char[] SpanishMarks = AccentedLetters.ToCharArray();

    // RiiT_F maps accented letters to blank outlines. Overlay marks from the same face.
    public static void RenderSpanishMarks(TMP_Text __instance, ref string __0)
    {
        if (string.IsNullOrEmpty(__0) || __instance.font?.name != "RiiT_F" ||
            !__instance.richText || __0.IndexOfAny(SpanishMarks) < 0) return;

        var text = new StringBuilder(__0.Length);
        bool inTag = false;
        foreach (char letter in __0)
        {
            if (letter == '<') inTag = true;
            int index = inTag ? -1 : AccentedLetters.IndexOf(letter);
            if (index < 0)
                text.Append(letter);
            else
            {
                char mark = letter == 'ñ' || letter == 'Ñ' ? '~' :
                    letter == 'ü' || letter == 'Ü' ? '¨' : '´';
                text.Append(BaseLetters[index]);
                if (mark == '~')
                    text.Append("<space=-0.5em>~");
                else
                    text.Append("<space=-0.75em>").Append(mark).Append("<space=-0.25em>");
            }
            if (letter == '>') inTag = false;
        }
        __0 = text.ToString();
    }

    public static void Translate(ref TextAsset __0)
    {
        if (__0 == null) return;
        string name = __0.name;
        if (string.IsNullOrEmpty(name)) return;
        string original = __0.text;
        string hash;
        using (var algorithm = SHA256.Create())
            hash = BitConverter.ToString(algorithm.ComputeHash(Encoding.UTF8.GetBytes(original))).Replace("-", "").ToLowerInvariant();
        string translated;
        if (Translations.TryGetValue(hash, out translated))
        {

            var asset = new TextAsset(translated);
            asset.name = name;
            __0 = asset;
            if (Logged.Add(hash))
                File.AppendAllText(Path.Combine(directory, "applied.log"), name + Environment.NewLine);
        }
    }
}
