using HarmonyLib;
using Il2Cpp;
using Il2CppCustomUIRendering_Access;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppMenu;
using Il2CppUI_Selection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace UIAPI
{
    [HarmonyPatch(typeof(Menu_Main))]   
    public static class MenuMainPatches
    {
        private static GameObject pagePrefab;
        [HarmonyPatch(nameof(Menu_Main.Awake))]
        [HarmonyPrefix]
        public static void Awake_Prefix(Menu_Main __instance)
        {
            if (__instance == null)
                return;
            MenuRegistry.ResetInstances();
            CreatePagePrefab();
        }
        private static void CreatePagePrefab()
        {
            if (pagePrefab != null)
                return;
            
            GameObject root = new GameObject("MenuPage_EmptyPage");
            root.SetActive(false);
            UnityEngine.Object.DontDestroyOnLoad(root);

            RectTransform rootRect = root.AddComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            root.AddComponent<Menu_Page>();
            GameObject mainSkewObj = new GameObject("MainSkew");
            mainSkewObj.transform.SetParent(root.transform, false);

            RectTransform skewRect = mainSkewObj.AddComponent<RectTransform>();
            skewRect.anchorMin = Vector2.zero;
            skewRect.anchorMax = Vector2.one;
            skewRect.offsetMin = Vector2.zero;
            skewRect.offsetMax = Vector2.zero;

            SkewContainer skew = mainSkewObj.AddComponent<SkewContainer>();
            skew.wipe = 0f;
            skew.glitch = 0f;
            skew.scale = new Vector2(1.1f, 1.1f);
            skew.rotation = Vector2.zero;
            skew.skew = Vector2.zero;
            skew.pinch = new Vector2(0.06f, 0.11f);
            GameObject mainAsciiObj = new GameObject("MainAscii");
            mainAsciiObj.transform.SetParent(mainSkewObj.transform, false);

            RectTransform asciiRect = mainAsciiObj.AddComponent<RectTransform>();
            asciiRect.anchorMin = Vector2.zero;
            asciiRect.anchorMax = Vector2.one;
            asciiRect.offsetMin = Vector2.zero;
            asciiRect.offsetMax = Vector2.zero;

            mainAsciiObj.AddComponent<CanvasRenderer>();

            RawImage rawImage = mainAsciiObj.AddComponent<RawImage>();
            rawImage.color = Color.white;
            rawImage.raycastTarget = true;
            rawImage.maskable = false;

            AsciiField_Panel asciiPanel = mainAsciiObj.AddComponent<AsciiField_Panel>();
            asciiPanel.wipe = 0f;
            asciiPanel.glitch = 0f;
            asciiPanel.sizeX = 1;
            asciiPanel.sizeY = 1;
            asciiPanel.isMain = true;
            asciiPanel.defaultActive = true;
            asciiPanel.spawnSlide = Vector2.zero;
            asciiPanel.spawnSlideExitSame = false;

            pagePrefab = root;
        }
        [HarmonyPatch(nameof(Menu_Main.GoToPage), typeof(Menu_Page.PageID))]
        [HarmonyPrefix]
        public static bool GoToPage_Prefix(Menu_Main __instance, Menu_Page.PageID ID)
        {
            //check if leaving into a vanilla page
            if (!MenuRegistry.TryGetById(ID, out CustomPage customPage))
            {
                if(__instance.currentPage != null && MenuRegistry.TryGetCustomPagebyPage(__instance.currentPage, out CustomPage customPageOut)) //if we are leaving from a custom
                {
                    __instance.currentPage.ClearPopups();
                    __instance.previousPageID = customPageOut.PageID;
                }
                return true;
            }
            Menu_Page.MainSkewOrientation prevSkew = default;
            if (__instance.currentPage != null) 
            {
                Menu_Page.PageID currentId = MenuRegistry.TryGetCustomPagebyPage(__instance.currentPage, out CustomPage custompage) ? custompage.PageID : __instance.currentPage.ID;
                if (currentId == ID) return false;
                prevSkew = __instance.currentPage.baseSkew;
                __instance.currentPage.ClearPopups();
                __instance.previousPageID = currentId;
            }

            if(!Setup.graphics.lessFlickeringLights && __instance.selector != null)
            {
                ISelectable savesel = __instance.selector.GetSaveSelection();
                if (savesel != null && __instance.selector.GetSaveSelection().TryCast<MenuButton.SelectTarget>() != null)
                    savesel = null;
                if (__instance.selector.GetCenterPosOfSelectable(__instance.selector.GetSaveSelection(), out Vector2 canvasPos))
                {
                    __instance.darkmodePattern.InitiateExpandCircle(canvasPos);
                }
            }
            if (__instance.mainPlayerPreview != null)
                __instance.mainPlayerPreview.ResetCharacterAnimation();

            if (__instance.selector != null)
                __instance.selector.ClearSelection(exitFocus: true);
            bool isFirstInit = false;
            if (customPage.Page == null) //if its first init, create menu
            {
                CreatePagePrefab();

                GameObject pageinstance = UnityEngine.Object.Instantiate(pagePrefab, __instance.transform, false);
                pageinstance.name = $"MenuPage_CustomPage_{customPage.Key}";
                pageinstance.SetActive(true);

                if (__instance.tooltipLabel != null)
                    __instance.tooltipLabel.transform.SetAsLastSibling();
                if (__instance.inputSymbol != null)
                    __instance.inputSymbol.transform.SetAsLastSibling();
                if (__instance.cursorSkewContainer != null)
                    __instance.cursorSkewContainer.transform.SetAsLastSibling();
                Menu_Page page = pageinstance.GetComponent<Menu_Page>();
                MenuRegistry.BindMenu(page, customPage);
                page.baseSkew = new Menu_Page.MainSkewOrientation()
                {
                    anchoredPosition = customPage.SkewOffset,
                    skewData = new SkewContainer.SkewData()
                    {
                        scale = customPage.SkewScale,
                        skew = customPage.SkewAngle,
                        pinch = customPage.SkewPinch,
                        rotation = customPage.SkewRotation
                    }
                };

                Transform mainskewtransform = pageinstance.transform.Find("MainSkew");
                if(mainskewtransform != null)
                {
                    if (mainskewtransform.TryGetComponent<RectTransform>(out var skewRect)) skewRect.anchoredPosition = customPage.SkewOffset;
                    if(mainskewtransform.TryGetComponent<SkewContainer>(out var skewContainer))
                    {
                        skewContainer.scale = customPage.SkewScale;
                        skewContainer.rotation = customPage.SkewRotation;
                        skewContainer.skew = customPage.SkewAngle;
                        skewContainer.pinch = customPage.SkewPinch;
                    }
                }
                page.bkgColors = customPage.BkgColors;
                page.Init(__instance);
                page.WakeUp();

                __instance.createdPages.Add(page);
                isFirstInit = true;
            }
            __instance.currentPage = customPage.Page;

            if(!__instance.activePages.Contains(customPage.Page)) __instance.activePages.Add(customPage.Page);
            if (__instance.selector != null)
            {
                __instance.selector.GetCurrentPageTargets = Il2CppInterop.Runtime.DelegateSupport.ConvertDelegate<Menu_Selector._getTargetsDelegate>(
                    new Func<Il2CppSystem.Collections.Generic.IReadOnlyList<Menu_Selector.ITarget>>(customPage.Page.SelectorTargets));
            }
            if(__instance.escapeHandlers != null) 
            {
                __instance.escapeHandlers.Clear();
            }
            if (!isFirstInit) customPage.Page.WakeUp();

            __instance.transitionSkewFrom = prevSkew;
            __instance.transitionSkewTo = customPage.Page.baseSkew;
            __instance.skewTransition = 0f;

            __instance.SetBackgroundVideoColors();

            if (__instance.cursor != null) __instance.cursor.DropPaintCan();
            if(__instance.selector != null)
            {
                __instance.selector.Lockout(customPage.Page.savedSelection == null ? 0.65f : 0.35f, customPage.Page.savedSelection, true);
            }
            if (!MenuAudio.Instance.suppressCues) MenuAudio.Instance.PlayCue(SoundCue.Menu_PageSwitch, 1f, 1f);
            return false;
        }
    }
}
