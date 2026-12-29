# UIAPI
A library for all stuff UI in Airframe Ultra. 
## Usage
### Custom menus
To create a custom menu page, inherit from the `CustomPage` class and register it using `MenuRegistry.Register(new YourCustomPage())`. To get your custom page's PageID (for example, to open it with `GoToMenu`), use `MenuRegistry.GetCustomPageId("page's key")`

To create panels inside the menu, use `CreatePanel` and `CreateWindowPanel`
### MenuButtons
MenuButtons are these sprite buttons you may see on the menus. They are seprate GameObjects, and require creating them with `Menu_Page.AddMenuButton`.
### Localization
Some menu objects require Localization Enums. To create them, make a `Localization` folder inside your project and create `MenuText.csv` and `Tooltips.csv` as embedded resources. These will get added and registered automaticly.  

To get your Localization Enums or their keys, use `LocRegistry.GetMenuText("key")`, `GetTooltip("key")` or `GetMenuTextIL2CPP("key")` and `GetTooltipIL2CPP("key")` in case you need them as a `Il2CppSystem.Enum`.

## Example
```csharp
    public class MyPage : CustomPage
    {
        public override string Key => "mymod.mypage";
        public override int AsciiHeight => 60;
        public override ColorSchemes.BackgroundColors BkgColors => ColorSchemes.BackgroundColors.YellowAndBlack;
        public override void OnInit()
        {
            Page.AddMenuButton("MyButton", MenuPageExtensions.MenuLabelPlacement.Left, "my text", LocRegistry.GetTooltip("mymod.mytooltip"), MenuButton.MenuButtonID.Info,
                0, MenuPageExtensions.MenuButtonSize.Medium, Il2CppUI_Utility.UI_Palette.COLOR_ID.Blue,MenuPageExtensions.ButtonTexPair.FromPrefix("Button_Prefix"));
        }
        public override void OnMenuButtonPressed(MenuButton.MenuButtonID buttonID, int uuid)
        {
            if (buttonID == MenuButton.MenuButtonID.Info && uuid == 0) Page.main.GoToPage(MenuRegistry.GetCustomPageId("mymod.myotherpage"));
        }
    }
```
# License
GNU LESSER GENERAL PUBLIC LICENSE v3.0. See License.txt for the full text.

# Special thanks
Wack - for providing MenuButton code.
