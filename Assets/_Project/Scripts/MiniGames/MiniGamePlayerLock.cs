using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>
    /// Takes Truong away from normal control and gives him back. Disabling PlayerController drops all
    /// J/K/L/I/Q handlers, so nothing in combat reacts; the mini game then reads the map itself.
    /// </summary>
    public sealed class MiniGamePlayerLock
    {
        private PlayerController _controller;
        private FighterMotor _motor;
        private InputActionMap _map;
        private Vector2 _returnPosition;
        private int _returnFacing;
        private bool _controllerWasEnabled;
        private bool _motorWasEnabled;

        public bool IsLocked { get; private set; }

        public static bool CanLock(PlayerController controller)
        {
            if (controller == null || !controller.isActiveAndEnabled) return false;
            var motor = controller.GetComponent<FighterMotor>();
            var health = controller.GetComponent<HealthComponent>();
            var grapple = controller.GetComponent<GrappleSystem>();
            if (motor == null || !motor.IsGrounded || motor.IsCrouching) return false;
            if (health != null && (health.IsDead || health.IsInHitstun)) return false;
            return grapple == null || !grapple.IsGrappling;
        }

        public void Lock(PlayerController controller, InputActionMap map)
        {
            if (IsLocked || controller == null) return;

            _controller = controller;
            _motor = controller.GetComponent<FighterMotor>();
            _map = map;
            _returnPosition = controller.transform.position;
            _controllerWasEnabled = controller.enabled;
            _motorWasEnabled = _motor != null && _motor.enabled;
            _returnFacing = _motor != null ? _motor.FacingDirection : 1;

            var combo = controller.GetComponent<ComboRunner>();
            if (combo != null) combo.CancelCurrentAttack();
            var guard = controller.GetComponent<GuardSystem>();
            if (guard != null) guard.ResetGuard();

            controller.enabled = false;
            if (_motor != null)
            {
                _motor.SetHorizontalInput(0f);
                _motor.enabled = false;
            }

            _map?.Enable();
            IsLocked = true;
        }

        /// <summary>Puts Truong at a world position while locked.</summary>
        public void Place(Vector2 position, int facing)
        {
            if (!IsLocked || _motor == null) return;
            _motor.SetFacingDirection(facing);
            _motor.TeleportTo(position);
        }

        public void Unlock()
        {
            if (!IsLocked) return;
            IsLocked = false;

            // The player may already be destroyed when a scene unloads.
            if (_motor != null)
            {
                _motor.TeleportTo(_returnPosition);
                _motor.SetFacingDirection(_returnFacing);
                _motor.SetMovementLocked(false);
                _motor.enabled = _motorWasEnabled;
            }

            _map?.Disable();
            if (_controller != null) _controller.enabled = _controllerWasEnabled;
            _controller = null;
            _motor = null;
        }
    }
}
