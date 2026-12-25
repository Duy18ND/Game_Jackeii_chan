using UnityEngine;

namespace HacHo
{
    /// <summary>Shows "saved" or "save failed" for a few seconds after each save.</summary>
    public class RestSaveNotice : MonoBehaviour
    {
        [SerializeField] private float seconds = 2f;

        private SaveService _service;
        private string _text;
        private float _until;

        private void Start()
        {
            _service = SaveService.Active;
            if (_service != null) _service.OnSaved += HandleSaved;
        }

        private void OnDestroy()
        {
            if (!ReferenceEquals(_service, null)) _service.OnSaved -= HandleSaved;
        }

        private void HandleSaved(SaveResult result)
        {
            _text = result == SaveResult.Ok ? "Đã lưu" : "Lưu thất bại";
            _until = Time.unscaledTime + seconds;
        }

        private void OnGUI()
        {
            if (Time.unscaledTime < _until) MiniGameGui.Label(40f, _text, 20, DongHoPalette.DoSon);
        }
    }
}
