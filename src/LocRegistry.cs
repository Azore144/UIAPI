using HarmonyLib;
using Il2CppUI_Localization;
using MelonLoader.Utils;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace UIAPI
{
    public class LocRegistry
    {

        private static int _nextMenuTextId = 10000;
        private static int _nextTooltipId = 50000;
        //entry (id, translations(lang, string))
        private static readonly Dictionary<string, (int Id, Dictionary<string, string> Translations)> _menuTexts = new(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, (int Id, Dictionary<string, string> Translations)> _tooltips = new(StringComparer.OrdinalIgnoreCase);

        public static MenuText GetMenuText(string key) =>
            string.IsNullOrWhiteSpace(key) ? default : (MenuText)GetOrCreateEntry(_menuTexts, key, ref _nextMenuTextId).Id;
        public static TooltipID GetTooltip(string key) =>
            string.IsNullOrWhiteSpace(key) ? default : (TooltipID)GetOrCreateEntry(_tooltips, key, ref _nextTooltipId).Id;
        public static Il2CppSystem.Enum GetMenuTextIL2CPP(string key)
        {
            return Il2CppSystem.Enum.ToObject(Il2CppInterop.Runtime.Il2CppType.Of<MenuText>(), (int)GetMenuText(key)).Cast<Il2CppSystem.Enum>();
        }
        public static Il2CppSystem.Enum GetTooltipIL2CPP(string key)
        {
            return Il2CppSystem.Enum.ToObject(Il2CppInterop.Runtime.Il2CppType.Of<TooltipID>(), (int)GetTooltip(key)).Cast<Il2CppSystem.Enum>();
        }
        private static (int Id, Dictionary<string, string> Translations) GetOrCreateEntry(
            Dictionary<string, (int Id, Dictionary<string, string> Translations)> dict,
            string key,
            ref int nextId)
            {
            if (!dict.TryGetValue(key, out var entry))
            {
                entry = (nextId++, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
                dict[key] = entry;
            }
            return entry;
        }
        public static void ScanModsForLoc()
        {
            foreach (var mod in MelonMod.RegisteredMelons)
            {
                Assembly assembly = mod.MelonAssembly.Assembly;
                string modLocFolder = Path.Combine(MelonEnvironment.ModsDirectory, mod.Info.Name, "Localization");

                foreach (string resourcename in assembly.GetManifestResourceNames())
                {
                    if (resourcename.EndsWith("MenuText.csv", StringComparison.OrdinalIgnoreCase))
                    {
                        Stream s = assembly.GetManifestResourceStream(resourcename);
                        if (s != null) ParseCsv(s, _menuTexts, ref _nextMenuTextId);
                    }
                    else if (resourcename.EndsWith("Tooltips.csv", StringComparison.OrdinalIgnoreCase))
                    {
                        Stream s = assembly.GetManifestResourceStream(resourcename);
                        if (s != null) ParseCsv(s, _tooltips, ref _nextTooltipId);
                    }
                }
                //for quick edits
                if (Directory.Exists(modLocFolder))
                {
                    string extMenuText = Path.Combine(modLocFolder, "MenuText.csv");
                    if (File.Exists(extMenuText))
                    {
                        FileStream fs = File.OpenRead(extMenuText);
                        ParseCsv(fs, _menuTexts, ref _nextMenuTextId);
                    }

                    string extTooltips = Path.Combine(modLocFolder, "Tooltips.csv");
                    if (File.Exists(extTooltips))
                    {
                        FileStream fs = File.OpenRead(extTooltips);
                        ParseCsv(fs, _tooltips, ref _nextTooltipId);
                    }
                }
            }

            if (Loc.loaded)
            {
                InjectAllIntoLoc();
            }
        }
        private static void ParseCsv(
            Stream stream,
            Dictionary<string, (int Id, Dictionary<string, string> Translations)> targetDict,
            ref int nextId)
            {
            var reader = new StreamReader(stream, Encoding.UTF8);
            var rows = Loc.ParseCsv(reader.ReadToEnd());
            if (rows == null || rows.Count < 2)
                return;

            var headers = rows[0];
            for (int r = 1; r < rows.Count; r++)
            {
                var cells = rows[r];
                if (cells == null || cells.Count == 0 || string.IsNullOrWhiteSpace(cells[0]))
                    continue;

                string key = cells[0].Trim();
                var entry = GetOrCreateEntry(targetDict, key, ref nextId);

                for (int col = 1; col < headers.Count && col < cells.Count; col++)
                {
                    string langName = headers[col]?.Trim();
                    string text = cells[col];
                    if (!string.IsNullOrEmpty(langName) && !string.IsNullOrEmpty(text))
                    {
                        entry.Translations[langName] = text;
                    }
                }
            }
        }

        internal static void InjectAllIntoLoc()
        {
            InjectDictionary(_menuTexts);
            InjectDictionary(_tooltips);
        }

        private static void InjectDictionary(Dictionary<string, (int Id, Dictionary<string, string> Translations)> dict)
        {
            foreach (var entry in dict.Values)
            {
                string locKey = entry.Id.ToString();
                foreach (var langEntry in entry.Translations)
                {
                    int langIdx = Loc.GetOrAddLanguage(langEntry.Key);
                    if (langIdx >= 0)
                    {
                        Loc.Store(locKey, langIdx, langEntry.Value);
                    }
                }
            }
        }
    }
    [HarmonyPatch(typeof(Loc))]
    public static class LocPatches
    {
        [HarmonyPatch("EnsureLoaded")]
        [HarmonyPostfix]
        public static void EnsureLoaded_Postfix()
        {
            LocRegistry.InjectAllIntoLoc();
        }
    }

}
