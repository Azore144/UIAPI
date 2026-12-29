using AirframeAPI.Registration;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppMenu;
using Il2CppUI_AsciiFields;
using Il2CppUI_Localization;
using MelonLoader;
using Unity.Mathematics;
using UnityEngine.AddressableAssets;
using UnityEngine;

[assembly: AirframeModTags(typeof(UIAPI.Core), ModTags.CanJoinVanilla)]
[assembly: MelonInfo(typeof(UIAPI.Core), "UIAPI", "1.0.0", "Azore", null)]
[assembly: MelonAdditionalDependencies("AirframeAPI")]
[assembly: MelonGame("Videocult", "Airframe")]

namespace UIAPI
{
    public class Core : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("UIAPI Initialized.");
        }
        public override void OnLateInitializeMelon()
        {
            LocRegistry.ScanModsForLoc();
        }
    }
    //Remove this when it gets added to AirframeAPI
    public static class SpriteCache
    {
        private static readonly Dictionary<string, Sprite> cache = new();

        public static void Register(string key, Sprite texture)
        {
            if (cache.ContainsKey(key))
                return;

            UnityEngine.Object.DontDestroyOnLoad(texture);
            texture.hideFlags = HideFlags.HideAndDontSave;
            texture.hideFlags = HideFlags.DontUnloadUnusedAsset;

            cache.Add(key, texture);
        }
        
        public static Sprite? Find(string name)
        {
            if (cache.TryGetValue(name, out Sprite? ret)) // Already cached.
                return ret;

            if (!name.StartsWith("Assets/")) // Not valid addressable!
                return FindNaive(name); // Try to get from loaded resources.

            ret = Addressables.LoadAssetAsync<Sprite>(name).WaitForCompletion(); // Request from Unity.

            // Cache and return
            Register(name, ret);
            Register(ret.name, ret);

            return ret;
        }

        public static Sprite? FindNaive(string name)
        {
            if (cache.TryGetValue(name, out Sprite? ret))
                return ret;

            // Search in all the textures
            Sprite[] all_textures = Resources.FindObjectsOfTypeAll<Sprite>();

            // Not found
            if (all_textures.All(t => t.name != name)) return null;

            ret = all_textures.First(t => t.name == name);

            // Cache and return
            Register(ret.name, ret);

            return ret;
        }
    }
}