using UnityEngine;

namespace HacHo
{
    /// <summary>A trang quyền phổ lying in the stage. Unlocks its move and shows the "Chiêu mới" panel.</summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class PagePickup2D : MonoBehaviour
    {
        [SerializeField] private string pageId = "trang_1";
        [SerializeField] private GameObject visual;
        [SerializeField, Min(1f)] private float panelSeconds = 6f;

        private CircleCollider2D _trigger;
        private SpecialMoveRunner _runner;
        private PageInfo _info;
        private float _panelTimer;

        public string PageId => pageId;

        public void Configure(string id, GameObject visualRoot)
        {
            pageId = id;
            visual = visualRoot;
        }

        private void Awake()
        {
            _trigger = GetComponent<CircleCollider2D>();
            _trigger.isTrigger = true;
        }

        private void Update()
        {
            if (_panelTimer > 0f) _panelTimer -= Time.unscaledDeltaTime;

            // Follows the loaded save: a held page stays gone, another slot brings it back.
            if (_runner == null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if (player != null) _runner = player.GetComponent<SpecialMoveRunner>();
            }
            bool available = _runner == null || !_runner.HasCollected(pageId);
            if (_trigger.enabled == available) return;
            _trigger.enabled = available;
            if (visual != null) visual.SetActive(available);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var runner = other.GetComponentInParent<SpecialMoveRunner>();
            if (runner == null || !runner.CollectPage(pageId)) return;
            _runner = runner;
            PageCatalog.TryGet(pageId, out _info);
            _panelTimer = panelSeconds;
        }

        private void OnGUI()
        {
            if (_panelTimer <= 0f) return;

            float width = Mathf.Min(620f, Screen.width - 20f);
            var box = new Rect((Screen.width - width) * 0.5f, Screen.height * 0.24f, width, 124f);
            MiniGameGui.Fill(box, DongHoPalette.TrangDiep);
            MiniGameGui.Label(box.y + 28f, "Chiêu mới", 18, DongHoPalette.DenThan);
            MiniGameGui.Label(box.y + 64f, _info.MoveName, 26, DongHoPalette.DoSon);
            MiniGameGui.Label(box.y + 100f, _info.HowTo, 15, DongHoPalette.DenThan);
        }
    }
}
