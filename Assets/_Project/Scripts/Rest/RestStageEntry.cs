using System;

namespace HacHo
{
    [Serializable]
    public class RestStageEntry
    {
        public string stageId;
        public string displayName;
        public string sceneName;
        [UnityEngine.Tooltip("Finishing this stage lets Trường learn one wrestling move.")]
        public bool grantsMove = true;
    }
}
