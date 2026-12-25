using UnityEngine;

namespace HacHo
{
    /// <summary>One of Chú Kép's stolen drumsticks. Hidden while the quest already holds it.</summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class DrumstickPickup2D : MonoBehaviour
    {
        [SerializeField] private string stickId = "dui_1";
        [SerializeField] private ChuKep owner;
        [SerializeField] private GameObject visual;

        private CircleCollider2D _trigger;

        public void Configure(string id, ChuKep chuKep, GameObject visualRoot)
        {
            stickId = id;
            owner = chuKep;
            visual = visualRoot;
        }

        private void Awake()
        {
            _trigger = GetComponent<CircleCollider2D>();
            _trigger.isTrigger = true;
        }

        private void Update()
        {
            ChuKep kep = owner != null ? owner : ChuKep.Active;
            bool available = kep != null && !kep.Quest.HasStick(stickId);
            if (_trigger.enabled == available) return;
            _trigger.enabled = available;
            if (visual != null) visual.SetActive(available);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            ChuKep kep = owner != null ? owner : ChuKep.Active;
            if (kep != null && other.GetComponentInParent<PlayerController>() != null) kep.CollectStick(stickId);
        }
    }
}
