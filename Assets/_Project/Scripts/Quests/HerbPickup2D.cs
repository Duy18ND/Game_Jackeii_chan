using UnityEngine;

namespace HacHo
{
    /// <summary>One herb for Bà Lang. Hidden while the quest already holds it.</summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class HerbPickup2D : MonoBehaviour
    {
        [SerializeField] private string herbId = "cay_1";
        [SerializeField] private BaLang owner;
        [SerializeField] private GameObject visual;

        private CircleCollider2D _trigger;

        public void Configure(string id, BaLang baLang, GameObject visualRoot)
        {
            herbId = id;
            owner = baLang;
            visual = visualRoot;
        }

        private void Awake()
        {
            _trigger = GetComponent<CircleCollider2D>();
            _trigger.isTrigger = true;
        }

        private void Update()
        {
            BaLang baLang = owner != null ? owner : BaLang.Active;
            bool available = baLang != null && !baLang.Quest.IsCompleted && !baLang.Quest.HasHerb(herbId);
            if (_trigger.enabled == available) return;
            _trigger.enabled = available;
            if (visual != null) visual.SetActive(available);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            BaLang baLang = owner != null ? owner : BaLang.Active;
            if (baLang != null && other.GetComponentInParent<PlayerController>() != null) baLang.CollectHerb(herbId);
        }
    }
}
