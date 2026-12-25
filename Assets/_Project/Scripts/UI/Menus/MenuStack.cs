using System;
using System.Collections.Generic;

namespace HacHo
{
    /// <summary>Screen stack with selection, shared by the main menu and the pause menu.</summary>
    public sealed class MenuStack
    {
        private sealed class Frame
        {
            public Func<MenuPage> Build;
            public int Selected;
        }

        private readonly List<Frame> _frames = new List<Frame>();

        public MenuPage Page { get; private set; }
        public int Selected => _frames.Count > 0 ? _frames[_frames.Count - 1].Selected : -1;
        public int Depth => _frames.Count;
        public bool IsOpen => _frames.Count > 0;

        public void Open(Func<MenuPage> root)
        {
            _frames.Clear();
            Push(root);
        }

        public void Push(Func<MenuPage> build)
        {
            _frames.Add(new Frame { Build = build });
            Refresh();
        }

        /// <summary>Returns to the previous screen. False on the root screen, which stays.</summary>
        public bool Pop()
        {
            if (_frames.Count <= 1) return false;
            _frames.RemoveAt(_frames.Count - 1);
            Refresh();
            return true;
        }

        public void Close()
        {
            _frames.Clear();
            Page = null;
        }

        public void Refresh()
        {
            if (_frames.Count == 0) return;

            Frame frame = _frames[_frames.Count - 1];
            Page = frame.Build();
            int count = Page.Items.Count;
            frame.Selected = count == 0 ? 0 : Math.Max(0, Math.Min(frame.Selected, count - 1));
            if (count > 0 && !Page.Items[frame.Selected].IsSelectable) Step(1);
        }

        /// <summary>Moves to the next selectable row, wrapping around.</summary>
        public void Step(int direction)
        {
            if (_frames.Count == 0 || Page == null || direction == 0) return;

            Frame frame = _frames[_frames.Count - 1];
            int count = Page.Items.Count;
            int index = frame.Selected;
            for (int i = 0; i < count; i++)
            {
                index = (index + Math.Sign(direction) + count) % count;
                if (!Page.Items[index].IsSelectable) continue;
                frame.Selected = index;
                return;
            }
        }

        public void Select(int index)
        {
            if (Page == null || index < 0 || index >= Page.Items.Count || !Page.Items[index].IsSelectable) return;
            _frames[_frames.Count - 1].Selected = index;
        }

        public void Submit() => Run(item => item.Submit?.Invoke());

        public void Adjust(int direction) => Run(item => item.Adjust?.Invoke(direction));

        private void Run(Action<MenuItemModel> act)
        {
            if (Page == null || Selected < 0 || Selected >= Page.Items.Count) return;
            act(Page.Items[Selected]);
            Refresh();
        }
    }
}
