using System;

namespace HacHo
{
    /// <summary>One row of a menu. A row without Submit and Adjust is plain text and cannot be selected.</summary>
    public sealed class MenuItemModel
    {
        public readonly string Label;
        public readonly Action Submit;
        public readonly Action<int> Adjust;

        public bool IsSelectable => Submit != null || Adjust != null;

        public MenuItemModel(string label, Action submit = null, Action<int> adjust = null)
        {
            Label = label;
            Submit = submit;
            Adjust = adjust;
        }
    }
}
