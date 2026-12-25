using System.Collections.Generic;

namespace HacHo
{
    /// <summary>A menu opened with L inside the zone: W/S select, J confirms, L leaves.</summary>
    public abstract class RestMenuStation : MiniGameBehaviour
    {
        private readonly MenuCursor _cursor = new MenuCursor();
        private readonly List<string> _rows = new List<string>();

        protected string Message { get; set; } = "";
        protected abstract string Title { get; }

        protected abstract void FillRows(List<string> rows);
        protected abstract void Confirm(int index);

        protected override void Begin()
        {
            _cursor.Reset();
            Message = "";
            Refresh();
        }

        protected override void Tick()
        {
            if (Pressed(Guard))
            {
                Leave();
                return;
            }

            if (Pressed(Jump)) _cursor.Move(-1, _rows.Count);
            if (Pressed(Crouch)) _cursor.Move(1, _rows.Count);
            if (Pressed(Attack) && _rows.Count > 0)
            {
                Confirm(_cursor.Index);
                Refresh();
            }
        }

        protected override void DrawGame()
        {
            string footer = "W/S chọn · J đồng ý · L rời";
            RestMenuGui.Draw(Title, _rows, _cursor.Index,
                string.IsNullOrEmpty(Message) ? footer : Message + "    |    " + footer);
        }

        protected void Refresh()
        {
            _rows.Clear();
            FillRows(_rows);
            _cursor.Clamp(_rows.Count);
        }
    }
}
