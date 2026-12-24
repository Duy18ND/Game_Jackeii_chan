using UnityEngine;

namespace HacHo
{
    [CreateAssetMenu(fileName = "SaveConfig", menuName = "HacHo/Save Config")]
    public class SaveConfig : ScriptableObject
    {
        public const int DefaultSlotCount = 3;
        public const string DefaultSlotKeyPattern = "save_slot_{0}";

        [Min(1)] public int slotCount = DefaultSlotCount;

        [Tooltip("Storage key per slot; {0} is the slot index. Changing it hides existing saves.")]
        public string slotKeyPattern = DefaultSlotKeyPattern;
    }
}
