using HarmonyLib;
using Il2CppMenu;
using Il2CppUI_Selection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UIAPI
{
    [HarmonyPatch(typeof(Menu_Page))]
    public static class MenuPagePatches
    {
        [HarmonyPatch(nameof(Menu_Page.mainAsciiHeight), MethodType.Getter)]
        [HarmonyPrefix]
        public static bool MainAsciiHeight_Getter_Prefix(Menu_Page __instance, ref int __result)
        {
            if (MenuRegistry.TryGetCustomPagebyPage(__instance, out CustomPage customPage))
            {
                __result = customPage.AsciiHeight;
                return false;
            }
            return true;
        }

        [HarmonyPatch(nameof(Menu_Page.Init))]
        [HarmonyPostfix]
        public static void Init_Postfix(Menu_Page __instance)
        {
            if (MenuRegistry.TryGetCustomPagebyPage(__instance, out CustomPage customPage))
            {
                customPage.OnInit();
            }
        }

        [HarmonyPatch(nameof(Menu_Page.WakeUp))]
        [HarmonyPostfix]
        public static void WakeUp_Postfix(Menu_Page __instance)
        {
            if (MenuRegistry.TryGetCustomPagebyPage(__instance, out CustomPage customPage))
            {
                customPage.OnWakeUp();
            }
        }

        [HarmonyPatch(nameof(Menu_Page.UpdateTick))]
        [HarmonyPostfix]
        public static void UpdateTick_Postfix(Menu_Page __instance, bool isCurrent)
        {
            if (MenuRegistry.TryGetCustomPagebyPage(__instance, out CustomPage customPage))
            {
                customPage.OnUpdateTick(isCurrent);
            }
        }

        [HarmonyPatch(nameof(Menu_Page.Draw))]
        [HarmonyPostfix]
        public static void Draw_Postfix(Menu_Page __instance, float iPol)
        {
            if (MenuRegistry.TryGetCustomPagebyPage(__instance, out CustomPage customPage))
            {
                customPage.OnDraw(iPol);
            }
        }

        [HarmonyPatch(nameof(Menu_Page.OnDestroy))]
        [HarmonyPrefix]
        public static void OnDestroy_Prefix(Menu_Page __instance)
        {
            if (MenuRegistry.TryGetCustomPagebyPage(__instance, out CustomPage customPage))
            {
                customPage.OnDestroy();
                MenuRegistry.UnbindMenu(__instance);
            }
        }

        [HarmonyPatch(nameof(Menu_Page.MenuButtonWantsToBeActive))]
        [HarmonyPrefix]
        public static bool MenuButtonWantsToBeActive_Prefix(Menu_Page __instance, MenuButton button, ref bool __result)
        {
            if (MenuRegistry.TryGetCustomPagebyPage(__instance, out CustomPage customPage))
            {
                __result = customPage.MenuButtonWantsToBeActive(button);
                return false;
            }
            return true;
        }

        [HarmonyPatch(nameof(Menu_Page.MenuButtonPromptWantsToBeActive))]
        [HarmonyPrefix]
        public static bool MenuButtonPromptWantsToBeActive_Prefix(Menu_Page __instance, MenuButtonPrompt prompt, ref bool __result)
        {
            if (MenuRegistry.TryGetCustomPagebyPage(__instance, out CustomPage customPage))
            {
                __result = customPage.MenuButtonPromptWantsToBeActive(prompt);
                return false;
            }
            return true;
        }
    }
    [HarmonyPatch(typeof(MenuButton.SelectTarget), nameof(MenuButton.SelectTarget.Trigger))]
    public static class MenuButtonTriggerPatch
    {
        [HarmonyPrefix]
        public static bool Trigger_Prefix(MenuButton.SelectTarget __instance)
        {
            MenuButton owner = __instance?.owner;
            if (owner == null || owner.page == null)
                return true;
            if (MenuRegistry.TryGetCustomPagebyPage(owner.page, out CustomPage customPage))
            {
                customPage.OnMenuButtonPressed(owner.ID, owner.uniqueIdentifier);
                return false; 
            }

            return true;
        }
    }
    [HarmonyPatch(typeof(Menu_Main), nameof(Menu_Main.Update))]
    public static class MenuMainUpdateBumperPatch
    {
        [HarmonyPrefix]
        public static void Update_Prefix(Menu_Main __instance)
        {
            if (__instance == null || __instance.currentPage == null || __instance.menuInput == null || __instance.selector == null)
                return;

            if (__instance.introSequence != null && !__instance.introSequence.ReleaseMenuInput)
                return;

            if (!MenuRegistry.TryGetCustomPagebyPage(__instance.currentPage, out CustomPage customPage))
                return;

            int bumperReleased = __instance.menuInput.BumperReleased;
            if (bumperReleased != 0 && !__instance.bumperPressEaten)
            {
                if (customPage.OnBumperNavigation(bumperReleased, __instance.selector.CurrentFocusMode))
                {
                    __instance.bumperPressEaten = true;
                }
            }
        }
    }
}
