using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>
    /// Menu navigation on a private copy of the asset: always the default keys (rebinding never locks
    /// anyone out of the menu) and independent of the gameplay map being enabled.
    /// </summary>
    public sealed class MenuInput
    {
        private InputActionAsset _own;
        private InputAction _move;
        private InputAction _confirm;
        private InputAction _pause;
        private InputAction _back;
        private readonly NavRepeater _vertical = new NavRepeater();
        private readonly NavRepeater _horizontal = new NavRepeater();
        private bool _waitRelease;

        public void Enable(InputActionAsset source)
        {
            if (_own != null || source == null) return;

            _own = Object.Instantiate(source);
            _move = Find("Move");
            _confirm = Find("Confirm");
            _pause = Find("Pause");
            _back = Find("Grab");
        }

        public void Dispose()
        {
            if (_own == null) return;
            _move?.Disable();
            _confirm?.Disable();
            _pause?.Disable();
            _back?.Disable();
            Object.Destroy(_own);
            _own = null;
        }

        /// <summary>Ignore input until every menu key is up (after capturing a new key).</summary>
        public void SuppressUntilReleased() => _waitRelease = true;

        public bool PausePressed => Pressed(_pause);

        public void Read(float unscaledDeltaSeconds, out int vertical, out int horizontal, out bool confirm, out bool back)
        {
            Vector2 move = _move != null ? _move.ReadValue<Vector2>() : Vector2.zero;
            // Screen order: stick up is the previous row.
            vertical = -_vertical.Step(move.y, unscaledDeltaSeconds);
            horizontal = _horizontal.Step(move.x, unscaledDeltaSeconds);
            confirm = Pressed(_confirm);
            back = Pressed(_pause) || Pressed(_back);

            if (!_waitRelease) return;
            bool down = IsDown(_confirm) || IsDown(_pause) || IsDown(_back) || move.sqrMagnitude > 0.25f;
            if (!down) _waitRelease = false;
            vertical = horizontal = 0;
            confirm = back = false;
        }

        private InputAction Find(string name)
        {
            InputAction action = _own.FindAction("Gameplay/" + name, throwIfNotFound: false);
            action?.Enable();
            return action;
        }

        private static bool Pressed(InputAction action) => action != null && action.WasPressedThisFrame();

        private static bool IsDown(InputAction action) => action != null && action.IsPressed();
    }
}
