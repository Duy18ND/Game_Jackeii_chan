using UnityEngine;

namespace HacHo
{
    /// <summary>Builds the grey-box GameObject of a dropped pickup (Default layer, trigger added by RequireComponent).</summary>
    internal static class PickupFactory
    {
        public static GameObject Create(string name, Vector2 position, PickupConfig config, Color color, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.position = position;

            var visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform, false);
            visual.transform.localPosition = new Vector3(0f, size.y * 0.5f, 0f);
            visual.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = config.pickupSprite;
            renderer.color = color;
            renderer.sortingOrder = config.sortingOrder;
            return go;
        }

        public static void SetupTrigger(CircleCollider2D trigger, float radius)
        {
            trigger.isTrigger = true;
            trigger.radius = radius;
            trigger.offset = new Vector2(0f, radius * 0.5f);
        }
    }
}
