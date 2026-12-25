namespace HacHo
{
    /// <summary>
    /// Takes the controls away from Truong by disabling PlayerController, and gives them back only if this lock
    /// took them, so it never undoes a lock made by a story sequence.
    /// </summary>
    public sealed class PlayerControlLock
    {
        private PlayerController _player;

        public void Lock(PlayerController player)
        {
            if (_player != null || player == null || !player.enabled) return;
            _player = player;

            if (player.TryGetComponent(out ComboRunner combo)) combo.CancelCurrentAttack();
            if (player.TryGetComponent(out GuardSystem guard)) guard.SetGuardInput(false, false);
            if (player.TryGetComponent(out FighterMotor motor))
            {
                motor.SetHorizontalInput(0f);
                motor.SetCrouch(false);
                motor.SetMovementLocked(true);
            }
            player.enabled = false;
        }

        public void Release()
        {
            if (_player == null) return;
            PlayerController player = _player;
            _player = null;

            if (player.TryGetComponent(out FighterMotor motor)) motor.SetMovementLocked(false);
            player.enabled = true;
        }
    }
}
