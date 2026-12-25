using UnityEngine;

namespace HacHo
{
    /// <summary>M6-05: the fisherman who keeps page 4 and hands it over once the salt workers are safe.</summary>
    public class PageKeeper : MonoBehaviour
    {
        [SerializeField] private SaltWorkerRescue rescue;
        [SerializeField] private PagePickup2D page;
        [SerializeField] private Transform player;
        [SerializeField, Min(0f)] private float talkRange = 3f;
        [SerializeField] private string waitingLine = "Lính Bóng đang giữ nhóm diêm dân ngoài ruộng muối. Cứu họ giúp tôi với! (tạm)";
        [SerializeField] private string thanksLine = "Cảm ơn cậu. Trang giấy này tôi giữ hộ, cậu cầm lấy. (tạm)";

        public void Configure(SaltWorkerRescue rescueQuest, PagePickup2D pagePickup, Transform playerTransform)
        {
            rescue = rescueQuest;
            page = pagePickup;
            player = playerTransform;
        }

        private void Awake() => ShowPage();

        private void Update() => ShowPage();

        private void ShowPage()
        {
            if (page == null || rescue == null) return;
            // Once handed over it stays active: the pickup hides itself and shows its own panel.
            if (page.gameObject.activeSelf != rescue.IsRescued) page.gameObject.SetActive(rescue.IsRescued);
        }

        private void OnGUI()
        {
            if (player == null || rescue == null) return;
            if (Mathf.Abs(player.position.x - transform.position.x) > talkRange) return;

            float y = Screen.height * 0.78f;
            MiniGameGui.Fill(new Rect(Screen.width * 0.5f - 380f, y - 24f, 760f, 48f), DongHoPalette.TrangDiep);
            MiniGameGui.Label(y, rescue.IsRescued ? thanksLine : waitingLine, 18, DongHoPalette.DenThan);
        }
    }
}
