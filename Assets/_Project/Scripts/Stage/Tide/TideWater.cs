using UnityEngine;

namespace HacHo
{
    /// <summary>Grey-box water: one box from the ground up to the surface.</summary>
    public class TideWater : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private float bottomY;

        public void Configure(SpriteRenderer waterBody, float groundY)
        {
            body = waterBody;
            bottomY = groundY;
        }

        public void SetSurface(float surfaceY)
        {
            if (body == null) return;
            float depth = surfaceY - bottomY;
            body.enabled = depth > 0.02f;
            if (!body.enabled) return;

            Transform t = body.transform;
            t.position = new Vector3(t.position.x, bottomY + depth * 0.5f, t.position.z);
            t.localScale = new Vector3(t.localScale.x, depth, 1f);
        }
    }
}
