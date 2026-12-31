using Il2CppCustomUIRendering_Access;
using Il2CppInterop.Runtime;
using Il2CppMenu;
using Il2CppUI_AsciiFields;
using Il2CppUI_Localization;
using Il2CppUI_Utility;
using MelonLoader;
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
    public static class MenuPageExtensions
    {
        public enum MenuButtonSize
        {
            Small,
            Medium,
            Large
        }

        public enum MenuLabelPlacement
        {
            Above,
            Below,
            Left,
            Right,
        }

        public readonly struct ButtonTexPair(Sprite up, Sprite down)
        {
            public readonly Sprite up = up;
            public readonly Sprite down = down;

            public static ButtonTexPair FromTextures(Texture2D up, Texture2D down)
            {
                return new ButtonTexPair(
                    Sprite.Create(up, new Rect(0, 0, up.width, up.height), new Vector2(up.width / 2.0f, up.height / 2.0f)),
                    Sprite.Create(down, new Rect(0, 0, down.width, down.height), new Vector2(down.width / 2.0f, down.height / 2.0f))
                );
            }

            public static ButtonTexPair FromPrefix(string prefix)
            {
                Sprite? up = SpriteCache.FindNaive(prefix + "_Up");
                Sprite? down = SpriteCache.FindNaive(prefix + "_Down");
                return new ButtonTexPair(up, down);
            }

            public static ButtonTexPair FromSize(MenuButtonSize size)
            {
                return size switch
                {
                    MenuButtonSize.Small => FromPrefix("ButtonPrompt_Face_Socket"),
                    MenuButtonSize.Medium => FromPrefix("MenuButton_Medium_Socket"),
                    MenuButtonSize.Large => FromPrefix("MenuButton_Big_Socket"),

                    _ => throw new ArgumentOutOfRangeException(nameof(size), size, null)
                };
            }
        }
        /// <summary>
        /// Creates a MenuButton.
        /// </summary>
        /// <param name="page">The page on which it is created.</param>
        /// <param name="name">Button's GameObject name</param>
        /// <param name="label_placement">Button's label position</param>
        /// <param name="label_text">Button's label text</param>
        /// <param name="tooltip">Button's tooltip</param>
        /// <param name="type">Button's type</param>
        /// <param name="uuid">Number ID of the button</param>
        /// <param name="size">Button's size settings</param>
        /// <param name="up_color">Primary color</param>
        /// <param name="button_textures">Textures</param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static MenuButton AddMenuButton(
            this Menu_Page page,
            string name,
            MenuLabelPlacement label_placement,
            string? label_text,
            TooltipID? tooltip,
            MenuButton.MenuButtonID type,
            int uuid,
            MenuButtonSize size,
            UI_Palette.COLOR_ID up_color,
            ButtonTexPair button_textures
        )
        {
            // Create main button object.
            GameObject go = new(name, Il2CppType.Of<RectTransform>());
            RectTransform transform = go.GetComponentAtIndex<RectTransform>(0);

            // Create button.
            MenuButton button = go.AddComponent<MenuButton>();

            button.page = page;
            button.color = PaletteColor.FromID(up_color);
            button.ID = type;
            button.uniqueIdentifier = uuid;
            if(tooltip != null )
            {
                button.toolTip = tooltip.Value;
            }
            // Create the socket graphics.
            ButtonTexPair socket_tex = ButtonTexPair.FromSize(size);

            PaletteSprite socket = CreatePalettedSprite(
                transform,
                "Socket",
                socket_tex.up,
                UI_Palette.COLOR_ID.Black,
                UI_Palette.COLOR_ID.Black
            );

            float socketAngle = type switch
            {
                MenuButton.MenuButtonID.QuestionMark or MenuButton.MenuButtonID.Info or MenuButton.MenuButtonID.BugReport => 315f,
                MenuButton.MenuButtonID.Square_Back => 327f,
                _ => 302.5f
            };

            socket.rectTransform.localRotation = Quaternion.Euler(0f, 0f, socketAngle);
            socket.rectTransform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

            button.socketImage = socket.gameObject.GetComponent<Image>();
            button.socketImage.material = new Material(page.main.paletteUIMaterial);

            button.socketUp = socket_tex.up;
            button.socketDown = socket_tex.down;

            // Set button rect to socket rect
            transform.sizeDelta /= 2.2f;

            // Create the clicky graphics.
            PaletteSprite clicky = CreatePalettedSprite(
                socket.rectTransform,
                "Button",
                button_textures.up,
                UI_Palette.COLOR_ID.Black,
                UI_Palette.COLOR_ID.Black
            );
            clicky.rectTransform.localPosition = new Vector3(-0.3f, 1.5f, 0f);
            clicky.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 0f);
            clicky.rectTransform.localScale = new Vector3(0.85f, 0.8f, 1.0f);

            button.buttonImage = clicky.gameObject.GetComponent<Image>();
            button.buttonImage.material = new Material(page.main.paletteUIMaterial);

            button.buttonUp = button_textures.up;
            button.buttonDown = button_textures.down;

            button.socketImage = socket.gameObject.GetComponent<Image>();
            button.socketUp = socket_tex.up;
            button.socketDown = socket_tex.down;
            ASCIILabel label = null;

            // Create the label.
            if (label_text != null)
            {
                const float padding = 10f;

                TextAlignment alignment;
                Vector3 offset;

                Vector2 dsize = transform.sizeDelta / 2.2f;

                switch (label_placement)
                {
                    case MenuLabelPlacement.Above:
                        alignment = TextAlignment.Center;
                        offset = Vector3.up * (dsize.y + padding);
                        break;

                    case MenuLabelPlacement.Below:
                        alignment = TextAlignment.Center;
                        offset = Vector3.down * (dsize.y + padding);
                        break;

                    case MenuLabelPlacement.Left:
                        alignment = TextAlignment.Right;
                        offset = Vector3.left * (dsize.x + padding);
                        offset += Vector3.up * padding;
                        break;

                    case MenuLabelPlacement.Right:
                        alignment = TextAlignment.Left;
                        offset = Vector3.right * (dsize.x + padding);
                        offset += Vector3.up * padding;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException(nameof(label_placement), label_placement, null);
                }

                label = CreateMenuLabel(
                    transform,
                    "Label",
                    label_text,
                    alignment
                );

                label.rectTransform.localPosition = offset;
                label.rectTransform.localScale = new Vector3(0.15f, 0.15f, 1.0f);

                button.label = label;
                button.labelBlink = new LabelBlink(label);

            }

            // Activate button.
            button.Start();
            button.SetActive(true);
            button.Initiate();
            page.MenuButtonWantsToBeActive(button);

            // Finalize.
            transform.SetParent(page.mainSkew.transform);
            transform.localPosition = Vector2.zero;
            if (label != null) label.OnEnable();

            return button;
        }

        public static PaletteSprite CreatePalettedSprite(RectTransform parent, string name, Sprite? sprite, UI_Palette.COLOR_ID brighter, UI_Palette.COLOR_ID darker)
        {
            GameObject go = new(name, Il2CppType.Of<RectTransform>(), Il2CppType.Of<CanvasRenderer>());

            RectTransform transform = go.GetComponentAtIndex<RectTransform>(0);
            transform.SetParent(parent);
            transform.localPosition = Vector2.zero;

            Image image = go.AddComponent<Image>();
            image.rectTransform.SetParent(transform);
            image.rectTransform.localPosition = Vector3.zero;

            image.name = name;
            image.sprite = sprite;

            PaletteSprite paletted = go.AddComponent<PaletteSprite>();
            paletted.rectTransform.SetParent(transform);
            paletted.rectTransform.localPosition = Vector3.zero;

            paletted.Brighter = PaletteColor.FromID(brighter);
            paletted.Darker = PaletteColor.FromID(darker);

            paletted.Refresh();

            return paletted;
        }

        public static ASCIILabel CreateMenuLabel(RectTransform parent, string name, string text, TextAlignment alignment)
        {
            GameObject go = new(name, Il2CppType.Of<RectTransform>(), Il2CppType.Of<CanvasRenderer>());

            RectTransform transform = go.GetComponentAtIndex<RectTransform>(0);
            transform.SetParent(parent);
            transform.localPosition = Vector2.zero;

            ASCIILabel label = go.AddComponent<ASCIILabel>();
            label.name = name;
            label.Text = text;

            label.SizeX = text.Split(' ').Select(s => s.Length).Max();
            label.SizeY = Mathf.CeilToInt((float)text.Length / label.SizeX);

            label.textAlignment = alignment;

            label.enabled = true;

            return label;
        }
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
        public static AsciiField_Panel CreatePanel(
            this Menu_Page page,
            string name,
            int2 cellSize,
            Vector2 anchoredPosition,
            float cellScale = 18f,
            bool defaultActive = true,
            Vector2? spawnSlide = null,
            bool spawnSlideExitSame = false,
            SkewContainer.SkewData? customSkew = null)
        {
            AsciiField_Panel panel = BuildPanel(page,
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
        public static (AsciiField_Panel panel, Window window) CreateWindowPanel(
            this Menu_Page page,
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
            AsciiField_Panel panel = BuildPanel(page,
                name, cellSize, anchoredPosition, cellScale,
                defaultActive, spawnSlide, spawnSlideExitSame, customSkew);
            var window = new Window(null, int2.zero, cellSize, title, colors);
            panel.Init(window);
            return (panel, window);
        }

        public static AsciiField_Panel BuildPanel(
            this Menu_Page page,
            string name,
            int2 cellSize,
            Vector2 anchoredPosition,
            float cellScale,
            bool defaultActive,
            Vector2? spawnSlide,
            bool spawnSlideExitSame,
            SkewContainer.SkewData? customSkew)
        {
            AsciiField_Panel panel = RuntimePopupPanel.Create(page, name, cellSize, cellScale);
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
