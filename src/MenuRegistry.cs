using Il2CppMenu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UIAPI
{
    public static class MenuRegistry
    {
        private static int _nextPageId = 10000;
        private static readonly Dictionary<string, Menu_Page.PageID> _keyToId = new(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<Menu_Page.PageID, CustomPage> _idToCustompage = new();
        private static readonly Dictionary<IntPtr, CustomPage> _ptrToCustomPage = new();

        /// <summary>
        /// Registers a custom menu page into the MenuRegistry system.
        /// </summary>
        /// <param name="page">Your custom page class.</param>
        /// <returns></returns>
        public static Menu_Page.PageID Register(CustomPage page)
        {
            string key = page.Key;
            Menu_Page.PageID id = (Menu_Page.PageID)_nextPageId++;
            page.PageID = id;
            _keyToId[key] = id;
            _idToCustompage[id] = page;
            return id;
        }
        /// <summary>
        /// Get a custom page's ID by it's key.
        /// </summary>
        /// <param name="key">Custom page's key.</param>
        /// <returns>That page's Menu_Page.PageID as an integer.</returns>
        /// <exception cref="KeyNotFoundException"></exception>
        public static Menu_Page.PageID GetCustomPageId(string key)
        {
            if (_keyToId.TryGetValue(key, out var id)) return id;
            throw new KeyNotFoundException($"No key found! {key}");
        }
        public static bool TryGetById(Menu_Page.PageID id, out CustomPage customPage) =>
            _idToCustompage.TryGetValue(id, out customPage);
        internal static void BindMenu(Menu_Page page, CustomPage customPage)
        {
            customPage.Page = page;
            _ptrToCustomPage[page.Pointer] = customPage;
        }
        internal static void UnbindMenu(Menu_Page page)
        {
            if(_ptrToCustomPage.TryGetValue(page.Pointer, out var customPage))
            {
                customPage.Page = null;
                _ptrToCustomPage.Remove(page.Pointer);
            }
        }
        internal static bool TryGetCustomPagebyPage(Menu_Page page, out CustomPage customPage)
        {
            customPage = null;
            if (page == null)
                return false;

            return _ptrToCustomPage.TryGetValue(page.Pointer, out customPage);
        }
        internal static void ResetInstances()
        {
            foreach (var controller in _ptrToCustomPage.Values)
            {
                controller.Page = null;
            }
            _ptrToCustomPage.Clear();
        }
    }
}
