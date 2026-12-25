using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>
    /// Shared entry zone, player locking and camera locking. Control and camera are restored on finish,
    /// on disable and therefore on scene unload.
    /// </summary>
    public abstract class MiniGameBehaviour : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string actionMapName = "Gameplay";
        [Tooltip("Half width of the entry zone around this object.")]
        [SerializeField] private float entryHalfWidth = 1.5f;

        private readonly MiniGamePlayerLock _lock = new MiniGamePlayerLock();
        private PlayerController _player;
        private StageCameraController _camera;
        private bool _inZone;

        protected InputAction Move { get; private set; }
        protected InputAction Jump { get; private set; }
        protected InputAction Crouch { get; private set; }
        protected InputAction Attack { get; private set; }
        protected InputAction Grab { get; private set; }
        protected InputAction Guard { get; private set; }
        private InputActionMap _map;

        public bool IsRunning => _lock.IsLocked;

        protected abstract string EntryPrompt { get; }
        protected abstract void Begin();
        protected abstract void Tick();
        protected abstract void DrawGame();
        protected virtual void End() { }

        public void ConfigureEntry(InputActionAsset actions, float halfWidth)
        {
            inputActions = actions;
            entryHalfWidth = halfWidth;
        }

        private void Update()
        {
            if (_lock.IsLocked)
            {
                Tick();
                return;
            }

            _inZone = IsPlayerInZone();
            if (_inZone && Guard != null && Guard.WasPressedThisFrame()) Enter();
        }

        private void OnDisable() => Leave();

        protected void Leave()
        {
            if (!_lock.IsLocked) return;
            End();
            if (_camera != null) _camera.UnlockBounds();
            _camera = null;
            _lock.Unlock();
        }

        protected void PlacePlayer(Vector2 position, int facing) => _lock.Place(position, facing);

        private void Enter()
        {
            if (!MiniGamePlayerLock.CanLock(_player)) return;

            _lock.Lock(_player, _map);
            _camera = StageCameraController.Active;
            if (_camera != null) _camera.LockBounds(transform.position.x, transform.position.x);
            Begin();
        }

        // TODO(thiết kế): entry uses L (guard), since K would throw a held weapon.
        private bool IsPlayerInZone()
        {
            if (_player == null)
            {
                GameObject found = GameObject.FindWithTag("Player");
                _player = found != null ? found.GetComponent<PlayerController>() : null;
                if (_player == null) return false;
            }

            if (_map == null && !Bind()) return false;

            Vector3 offset = _player.transform.position - transform.position;
            return Mathf.Abs(offset.x) <= entryHalfWidth && Mathf.Abs(offset.y) <= 1f;
        }

        private bool Bind()
        {
            if (inputActions == null) return false;
            _map = inputActions.FindActionMap(actionMapName, false);
            if (_map == null) return false;

            Move = _map.FindAction("Move", false);
            Jump = _map.FindAction("Jump", false);
            Crouch = _map.FindAction("Crouch", false);
            Attack = _map.FindAction("Attack", false);
            Grab = _map.FindAction("Grab", false);
            Guard = _map.FindAction("Guard", false);
            return true;
        }

        protected static bool Pressed(InputAction action) => action != null && action.WasPressedThisFrame();

        private void OnGUI()
        {
            if (_lock.IsLocked) DrawGame();
            else if (_inZone) MiniGameGui.Label(Screen.height * 0.7f, EntryPrompt, 22, DongHoPalette.VangHoaHoe);
        }
    }
}
