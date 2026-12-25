namespace HacHo
{
    /// <summary>One binding of HacHoControls the player may change.</summary>
    public sealed class RebindableSlot
    {
        public const string Keyboard = "Keyboard";
        public const string Gamepad = "Gamepad";

        public readonly string Id;
        public readonly string Device;
        public readonly string Action;
        /// <summary>Composite part name ("left"), or null for a plain binding.</summary>
        public readonly string Part;
        public readonly string LabelKey;

        public RebindableSlot(string device, string action, string part, string labelKey)
        {
            Device = device;
            Action = action;
            Part = part;
            LabelKey = labelKey;
            Id = device + "/" + action + (part == null ? "" : "/" + part);
        }
    }
}
