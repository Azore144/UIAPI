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
        /// <summary>
        /// Creates an AsciiField_Panel with an empty AsciiField_Object as its root.
        /// </summary>
        /// <param name="name">GameObject name of the panel.</param>
        /// <param name="cellSize">Size of the panel in ascii cells.</param>
        /// <param name="anchoredPosition">The position of the panel, relative to the screen.</param>
        /// <param name="cellScale">Scale of one ascii cell</param>
        /// <param name="defaultActive">If true, the panel will be active by default.</param>
        /// <param name="spawnSlide">Determines the starting point of the panel's activation animation</param>
        /// <param name="spawnSlideExitSame">If true, the panel's diactivation animation will be the activation one but in reverse.</param>
        /// <param name="customSkew">Skew parameters of the panel.</param>
        /// <returns>An AsciiField_Panel.</returns>
        protected AsciiField_Panel CreatePanel(
            string name,
            int2 cellSize,
            Vector2 anchoredPosition,
            float cellScale = 18f,
            bool defaultActive = true,
            Vector2? spawnSlide = null,
            bool spawnSlideExitSame = false,
            SkewContainer.SkewData? customSkew = null)
            {
                AsciiField_Panel panel = BuildPanel(
                    name, cellSize, anchoredPosition, cellScale,
                    defaultActive, spawnSlide, spawnSlideExitSame, customSkew);
                var rootObj = new AsciiField_Object(null, int2.zero, cellSize);
                panel.Init(rootObj);
                return panel;
            }
        /// <summary>
        /// Creates an AsciiField_Panel with a Window as its root.
        /// </summary>
        /// <param name="name">GameObject name of the panel.</param>
        /// <param name="cellSize">Size of the panel in ascii cells.</param>
        /// <param name="anchoredPosition">The position of the panel, relative to the screen.</param>
        /// <param name="title">The title of the window.</param>
        /// <param name="colors">The color scheme of the window.</param>
        /// <param name="cellScale">Scale of one ascii cell</param>
        /// <param name="defaultActive">If true, the panel will be active by default.</param>
        /// <param name="spawnSlide">Determines the starting point of the panel's activation animation</param>
        /// <param name="spawnSlideExitSame">If true, the panel's diactivation animation will be the activation one but in reverse.</param>
        /// <param name="customSkew">Skew parameters of the panel.</param>
        /// <returns></returns>
        protected (AsciiField_Panel panel, Window window) CreateWindowPanel(
            string name,
            int2 cellSize,
            Vector2 anchoredPosition,
            string title,
            ColorSchemes.WindowColors colors = ColorSchemes.WindowColors.Standard,
            float cellScale = 18f,
            bool defaultActive = true,
            Vector2? spawnSlide = null,
            bool spawnSlideExitSame = false,
            SkewContainer.SkewData? customSkew = null)
            {
                AsciiField_Panel panel = BuildPanel(
                    name, cellSize, anchoredPosition, cellScale,
                    defaultActive, spawnSlide, spawnSlideExitSame, customSkew);
                var window = new Window(null, int2.zero, cellSize, title, colors);
                panel.Init(window);
                return (panel, window);
            }

        private AsciiField_Panel BuildPanel(
            string name,
            int2 cellSize,
            Vector2 anchoredPosition,
            float cellScale,
            bool defaultActive,
            Vector2? spawnSlide,
            bool spawnSlideExitSame,
            SkewContainer.SkewData? customSkew)
            {
                AsciiField_Panel panel = RuntimePopupPanel.Create(Page, name, cellSize, cellScale);
                panel.defaultActive = defaultActive;
                panel.spawnSlide = spawnSlide ?? Vector2.zero;
                panel.spawnSlideExitSame = spawnSlideExitSame;

                if (panel.TryGetComponent<RectTransform>(out var rect))
                {
                    rect.anchoredPosition = anchoredPosition;
                }
                if (customSkew.HasValue && panel.TryGetComponent<SkewContainer>(out var skew))
                {
                    skew.SkewDataParams = customSkew.Value;
                }
                return panel;
            }
    }

}
