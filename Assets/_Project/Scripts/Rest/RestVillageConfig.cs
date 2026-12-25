using UnityEngine;

namespace HacHo
{
    [CreateAssetMenu(fileName = "RestVillageConfig", menuName = "HacHo/Config/Rest Village Config")]
    public class RestVillageConfig : ScriptableObject
    {
        public RestVillageSettings settings = new RestVillageSettings();
    }
}
