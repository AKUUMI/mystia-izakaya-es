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

[BepInPlugin("local.mystia.es", "Mystia en español", "0.1.0")]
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


