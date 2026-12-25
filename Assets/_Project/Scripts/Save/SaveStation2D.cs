using UnityEngine;

namespace HacHo
{
    /// <summary>Rest hut trigger: autosaves when the player walks into it.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class SaveStation2D : MonoBehaviour
    {
        [SerializeField] private string stageId = "man1_ha_de";
        [SerializeField] private string checkpointId = "";

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        public void Configure(string stage, string checkpoint)
        {
            stageId = stage;
            checkpointId = checkpoint;
        }

        public void SaveNow()
        {
            if (SaveService.Active == null)
            {
                Debug.LogWarning("SaveStation2D: no SaveService in the scene.", this);
                return;
            }

            SaveService.Active.Autosave(stageId, checkpointId);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            var player = other.GetComponentInParent<PlayerController>();
            if (player != null) player.SetRespawnCheckpoint(new Vector2(transform.position.x, player.transform.position.y));
            SaveNow();
        }
    }
}
