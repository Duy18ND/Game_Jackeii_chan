using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>Title and rows of one screen. Rebuilt after every input so labels stay current.</summary>
    public sealed class MenuPage
    {
        public readonly string Title;
        public readonly List<MenuItemModel> Items = new List<MenuItemModel>();

        public MenuPage(string title)
        {
            Title = title;
        }

        public MenuPage Text(string label)
        {
            Items.Add(new MenuItemModel(label));
            return this;
        }

        public MenuPage Button(string label, Action submit)
        {
            Items.Add(new MenuItemModel(label, submit));
            return this;
        }

        /// <summary>A value changed with left/right; Confirm steps forward.</summary>
        public MenuPage Choice(string label, Action<int> adjust)
        {
            Items.Add(new MenuItemModel(label, () => adjust(1), adjust));
            return this;
        }
    }
}
