using System;

namespace HacHo
{
    /// <summary>
    /// One-time mini game rewards per save slot (decision Q5). Coins are handed to the wallet by the
    /// caller; potions are only counted here and written into SaveData (decision Q6).
    /// </summary>
    public sealed class MiniGameRewardLedger
    {
        private int _pendingPotions;
        private int _pendingQiPotions;

        public bool MudBallClaimed { get; private set; }
        public int BestPotCount { get; private set; }
        public bool BoatRaceClaimed { get; private set; }
        public bool StiltWalkClaimed { get; private set; }

        public MiniGameReward ClaimBoatRace(bool won, BoatRaceSettings settings)
        {
            var reward = new MiniGameReward();
            if (!won || BoatRaceClaimed) return reward;

            BoatRaceClaimed = true;
            reward.coins = settings.rewardCoins;
            reward.qiPotions = settings.rewardQiPotions;
            _pendingQiPotions += reward.qiPotions;
            return reward;
        }

        public MiniGameReward ClaimStiltWalk(bool won, StiltWalkSettings settings)
        {
            var reward = new MiniGameReward();
            if (!won || StiltWalkClaimed) return reward;

            StiltWalkClaimed = true;
            reward.coins = settings.rewardCoins;
            return reward;
        }

        public MiniGameReward ClaimMudBall(MudBallResult result, MudBallSettings settings)
        {
            var reward = new MiniGameReward();
            if (result != MudBallResult.Win || MudBallClaimed) return reward;

            MudBallClaimed = true;
            reward.coins = settings.rewardCoins;
            reward.potions = settings.rewardPotions;
            _pendingPotions += reward.potions;
            return reward;
        }

        /// <summary>Pays only for pots above the best count so far.</summary>
        public MiniGameReward ClaimPots(int broken, PotStrikeSettings settings)
        {
            var reward = new MiniGameReward();
            if (broken <= BestPotCount) return reward;

            reward.coins = (broken - BestPotCount) * settings.coinsPerPot;
            BestPotCount = broken;
            return reward;
        }

        /// <summary>Adds what the save already records.</summary>
        public void Merge(SaveData data)
        {
            if (data == null) return;
            MudBallClaimed |= data.mudBallRewardClaimed;
            BestPotCount = Math.Max(BestPotCount, data.bestPotCount);
            BoatRaceClaimed |= data.boatRaceRewardClaimed;
            StiltWalkClaimed |= data.stiltWalkRewardClaimed;
        }

        public void CaptureInto(SaveData data)
        {
            if (data == null) return;
            Merge(data);
            data.mudBallRewardClaimed = MudBallClaimed;
            data.bestPotCount = BestPotCount;
            data.potionCount += _pendingPotions;
            _pendingPotions = 0;
            data.boatRaceRewardClaimed = BoatRaceClaimed;
            data.stiltWalkRewardClaimed = StiltWalkClaimed;
            data.qiPotionCount += _pendingQiPotions;
            _pendingQiPotions = 0;
        }

        /// <summary>Forgets everything and takes the state of another save.</summary>
        public void Reset(SaveData data = null)
        {
            MudBallClaimed = false;
            BestPotCount = 0;
            _pendingPotions = 0;
            _pendingQiPotions = 0;
            BoatRaceClaimed = false;
            StiltWalkClaimed = false;
            Merge(data);
        }
    }
}
