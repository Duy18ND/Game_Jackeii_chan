using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>
    /// Camera dolly for art-review scenes (Art_*.unity), not for gameplay: walks the camera across an
    /// area so parallax, wind and loops can be judged in Play mode without the player.
    /// A / D or Left / Right moves it at walking speed; with no key held it ping-pongs on its own.
    /// F toggles a small FPS readout (text rebuilt twice a second, so no per-frame allocations).
    /// </summary>
    public class ArtPreviewPan : MonoBehaviour
    {
        [SerializeField] private float minX;
        [SerializeField] private float maxX = 48f;

        [Tooltip("Units per second. Truong walks at about 4.")]
        [Min(0f)] [SerializeField] private float speed = 4f;

        [SerializeField] private bool autoPan = true;
        [SerializeField] private bool showFps = true;

        [Min(1f)] [SerializeField] private float pixelsPerUnit = 16f;

        private float _x;
        private float _direction = 1f;
        private float _fpsTimer;
        private int _fpsFrames;
        private string _fpsText = "";
        private GUIStyle _fpsStyle;

        public void Configure(float fromX, float toX, float unitsPerSecond)
        {
            minX = Mathf.Min(fromX, toX);
            maxX = Mathf.Max(fromX, toX);
            speed = Mathf.Max(0f, unitsPerSecond);
        }

        private void Start()
        {
            _x = Mathf.Clamp(transform.position.x, minX, maxX);
        }

        private void Update()
        {
            float input = 0f;
            Keyboard k = Keyboard.current;
            if (k != null)
            {
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) input -= 1f;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) input += 1f;
                if (k.fKey.wasPressedThisFrame) showFps = !showFps;
            }

            if (input != 0f)
            {
                _direction = input;
            }
            else if (autoPan)
            {
                if (_x >= maxX) _direction = -1f;
                else if (_x <= minX) _direction = 1f;
                input = _direction;
            }

            _x = Mathf.Clamp(_x + input * speed * Time.deltaTime, minX, maxX);
            Vector3 p = transform.position;
            p.x = Mathf.Round(_x * pixelsPerUnit) / pixelsPerUnit;
            transform.position = p;

            _fpsFrames++;
            _fpsTimer += Time.unscaledDeltaTime;
            if (_fpsTimer >= 0.5f)
            {
                _fpsText = "FPS " + Mathf.RoundToInt(_fpsFrames / _fpsTimer) + "   (A/D đi, F ẩn)";
                _fpsFrames = 0;
                _fpsTimer = 0f;
            }
        }

        private void OnGUI()
        {
            if (!showFps) return;
            if (_fpsStyle == null)
            {
                _fpsStyle = new GUIStyle(GUI.skin.label) { font = GameFont.Get(), fontSize = 18 };
                _fpsStyle.normal.textColor = DongHoPalette.DenThan;
            }

            GUI.Label(new Rect(10f, 8f, 400f, 28f), _fpsText, _fpsStyle);
        }
    }
}
