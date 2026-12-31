using Il2CppCustomUIRendering_Access;
using Il2CppMenu;
using Il2CppUI_AsciiFields;
using Il2CppUI_Selection;
using Il2CppJCustom;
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
    public abstract class CustomPage
    {
        public virtual string Key => GetType().Name;
        public Menu_Page.PageID PageID { get; internal set; }
        public Menu_Page Page { get; internal set; }
        public virtual int AsciiHeight => 50;
        public virtual ColorSchemes.BackgroundColors BkgColors => ColorSchemes.BackgroundColors.BlueAndGray;
        public virtual Vector2 SkewScale => Vector2.one;
        public virtual Vector2 SkewRotation => Vector2.zero;
        public virtual Vector2 SkewAngle => Vector2.zero;
        public virtual Vector2 SkewPinch => Vector2.zero;
        public virtual Vector2 SkewOffset => Vector2.zero;
        public virtual void OnInit() { }
        public virtual void OnWakeUp() { }
        public virtual void OnUpdateTick(bool isCurrent) { }
        public virtual void OnDraw(float iPol) { }
        public virtual void OnDestroy() { }
        public virtual void OnMenuButtonPressed(MenuButton.MenuButtonID buttonID, int uuid) { }
        public virtual bool MenuButtonWantsToBeActive(MenuButton button) => Page.mainAscii.rootNode.goalEnabled;
        public virtual bool MenuButtonPromptWantsToBeActive(MenuButtonPrompt prompt) => Page.main.GamePadMode <= 0.5f;
        public virtual bool OnBumperNavigation(int bumperNav, FocusMode focusMode) => false;
        
    }

}
