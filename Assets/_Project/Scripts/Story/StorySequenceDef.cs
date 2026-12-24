using System.Collections.Generic;
using UnityEngine;

namespace HacHo
{
    /// <summary>Ordered story panels shown between scenes.</summary>
    [CreateAssetMenu(menuName = "HacHo/Story/Story Sequence", fileName = "story_sequence")]
    public class StorySequenceDef : ScriptableObject
    {
        public string id;
        public List<StoryPanelDef> panels = new List<StoryPanelDef>();
        public bool allowSkip = true;
    }
}
