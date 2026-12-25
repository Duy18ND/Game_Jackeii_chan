using UnityEngine;

namespace HacHo
{
    /// <summary>Keeps the reward ledger in step with SaveService and pays coins into the wallet.</summary>
    public class MiniGameRewards : MonoBehaviour
    {
        private readonly MiniGameRewardLedger _ledger = new MiniGameRewardLedger();
        private SaveService _service;
        private SaveData _session;

        private void OnEnable() => Bind(SaveService.Active);

        private void Start() => Bind(SaveService.Active);

        private void OnDisable() => Bind(null);

        public MiniGameReward ClaimMudBall(MudBallResult result, MudBallSettings settings)
        {
            Sync();
            return Pay(_ledger.ClaimMudBall(result, settings));
        }

        public MiniGameReward ClaimPots(int broken, PotStrikeSettings settings)
        {
            Sync();
            return Pay(_ledger.ClaimPots(broken, settings));
        }

        public MiniGameReward ClaimBoatRace(bool won, BoatRaceSettings settings)
        {
            Sync();
            return Pay(_ledger.ClaimBoatRace(won, settings));
        }

        public MiniGameReward ClaimStiltWalk(bool won, StiltWalkSettings settings)
        {
            Sync();
            return Pay(_ledger.ClaimStiltWalk(won, settings));
        }

        private MiniGameReward Pay(MiniGameReward reward)
        {
            if (reward.coins > 0)
            {
                if (CoinWallet.Active != null) CoinWallet.Active.Add(reward.coins);
                else if (_session != null) _session.coins += reward.coins;
            }

            if (_session != null) _ledger.CaptureInto(_session);
            return reward;
        }

        private void Sync()
        {
            Bind(SaveService.Active);
            SaveData current = _service != null ? _service.Session : null;
            if (!ReferenceEquals(current, _session))
            {
                // Another slot was opened: forget the old one. A first session keeps unsaved claims.
                if (_session != null) _ledger.Reset();
                _session = current;
            }

            _ledger.Merge(_session);
        }

        private void Bind(SaveService service)
        {
            if (ReferenceEquals(_service, service)) return;

            if (!ReferenceEquals(_service, null))
            {
                _service.OnCapture -= HandleCapture;
                _service.OnApply -= HandleApply;
            }

            _service = service;
            if (ReferenceEquals(_service, null)) return;

            _service.OnCapture += HandleCapture;
            _service.OnApply += HandleApply;
        }

        private void HandleCapture(SaveData data)
        {
            if (_session != null && !ReferenceEquals(data, _session)) _ledger.Reset();
            _session = data;
            _ledger.CaptureInto(data);
        }

        private void HandleApply(SaveData data)
        {
            _session = data;
            _ledger.Reset(data);
        }
    }
}
