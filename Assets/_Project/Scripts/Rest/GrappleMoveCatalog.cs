using UnityEngine;

namespace HacHo
{
    [CreateAssetMenu(fileName = "GrappleMoveCatalog", menuName = "HacHo/Config/Grapple Move Catalog")]
    public class GrappleMoveCatalog : ScriptableObject
    {
        public GrappleMoveSettings settings = new GrappleMoveSettings();
    }
}
