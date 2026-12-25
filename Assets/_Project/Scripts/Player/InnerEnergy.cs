using System;
using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M1-05: 3-segment Nội khí (Inner Energy) resource matching GDD v2 §7.1.
    /// Gains from Parry (+35), Normal Guard (+2), Grapple Win (+60), Nhịp Lắng (+10/s), and Thuốc khí (+100).
    /// Normal attacks grant 0 so Nội khí rewards defense and wrestling.
    /// </summary>
    public class InnerEnergy : MonoBehaviour
    {
        [SerializeField] private InnerEnergyConfig config;

        private float _currentPoints;
        private float _gainMultiplier = 1f;
        private float _gainBoostTimer;

        public InnerEnergyConfig Config => config;
        public int SegmentCount => config != null ? Mathf.Max(1, config.segmentCount) : 3;
        public float PointsPerSegment => config != null ? Mathf.Max(1f, config.pointsPerSegment) : 100f;
        public float MaxPoints => SegmentCount * PointsPerSegment;
        public float CurrentPoints => _currentPoints;
        public int FullSegments => Mathf.FloorToInt(_currentPoints / PointsPerSegment + 0.0001f);
        public float Normalized => MaxPoints > 0f ? Mathf.Clamp01(_currentPoints / MaxPoints) : 0f;
        public float GainMultiplier => _gainMultiplier;

        public event Action<float, float> OnEnergyChanged;
        public event Action<int> OnSegmentFilled;

        public void Configure(InnerEnergyConfig energyConfig)
        {
            config = energyConfig;
            _currentPoints = Mathf.Clamp(_currentPoints, 0f, MaxPoints);
            OnEnergyChanged?.Invoke(_currentPoints, MaxPoints);
        }

        private void Update()
        {
            if (_gainBoostTimer > 0f)
            {
                _gainBoostTimer = Mathf.Max(0f, _gainBoostTimer - Time.deltaTime);
                if (_gainBoostTimer <= 0f)
                {
                    _gainMultiplier = 1f;
                }
            }
        }

        public float AddPoints(float rawAmount, string source = null)
        {
            if (rawAmount <= 0f) return 0f;

            int prevSegments = FullSegments;
            float scaled = rawAmount * Mathf.Max(0f, _gainMultiplier);
            float prev = _currentPoints;
            _currentPoints = Mathf.Clamp(_currentPoints + scaled, 0f, MaxPoints);
            float delta = _currentPoints - prev;

            if (delta > 0.0001f)
            {
                OnEnergyChanged?.Invoke(_currentPoints, MaxPoints);
                int newSegments = FullSegments;
                if (newSegments > prevSegments)
                {
                    OnSegmentFilled?.Invoke(newSegments);
                }

                if (!string.IsNullOrEmpty(source))
                {
                    M0DebugState.PushFrameLog($"[Nội khí] +{delta:F0} ({source}) -> {_currentPoints:F0}/{MaxPoints:F0} ({newSegments}/{SegmentCount} vạch)");
                }
            }

            return delta;
        }

        public float AddFromParry()
        {
            float gain = config != null ? config.parryGain : 35f;
            return AddPoints(gain, "Hóa giải");
        }

        public float AddFromNormalGuard()
        {
            float gain = config != null ? config.normalGuardGain : 2f;
            return AddPoints(gain, "Đỡ thường");
        }

        public float AddFromGrappleWin()
        {
            float gain = config != null ? config.grappleWinGain : 60f;
            return AddPoints(gain, "Vật thắng");
        }

        public float AddFromNormalAttack()
        {
            float gain = config != null ? config.normalAttackHitGain : 0f;
            return AddPoints(gain);
        }

        /// <summary>Drink a qi potion using the boost values from <see cref="InnerEnergyConfig"/>.</summary>
        public float AddFromQiPotion()
        {
            float multiplier = config != null ? config.qiPotionBoostMultiplier : 1.5f;
            float seconds = config != null ? config.qiPotionBoostSeconds : 30f;
            return AddFromQiPotion(multiplier, seconds);
        }

        /// <summary>Explicit-boost variant; calls with no arguments bind to the config-driven overload above.</summary>
        public float AddFromQiPotion(float bonusMultiplier = 1.5f, float bonusSeconds = 30f)
        {
            float gain = config != null ? config.qiPotionGain : 100f;
            float added = AddPoints(gain, "Thuốc khí");
            if (bonusSeconds > 0f && bonusMultiplier > 1f)
            {
                _gainMultiplier = bonusMultiplier;
                _gainBoostTimer = bonusSeconds;
            }
            return added;
        }

        public float AddFromNhipLang(float deltaTime)
        {
            if (deltaTime <= 0f) return 0f;
            float rate = config != null ? config.nhipLangGainPerSecond : 10f;
            return AddPoints(rate * deltaTime);
        }

        public bool CanSpendSegments(int segments)
        {
            if (segments <= 0) return true;
            return _currentPoints + 0.0001f >= segments * PointsPerSegment;
        }

        public bool TrySpendSegments(int segments)
        {
            if (segments <= 0) return true;
            float cost = segments * PointsPerSegment;
            if (_currentPoints + 0.0001f < cost) return false;

            _currentPoints = Mathf.Max(0f, _currentPoints - cost);
            OnEnergyChanged?.Invoke(_currentPoints, MaxPoints);
            return true;
        }

        public float GetSegmentFill(int segmentIndex)
        {
            if (segmentIndex < 0 || segmentIndex >= SegmentCount) return 0f;
            float segStart = segmentIndex * PointsPerSegment;
            return Mathf.Clamp01((_currentPoints - segStart) / PointsPerSegment);
        }

        public void FillFull()
        {
            int prevSegments = FullSegments;
            _currentPoints = MaxPoints;
            OnEnergyChanged?.Invoke(_currentPoints, MaxPoints);
            if (FullSegments > prevSegments)
            {
                OnSegmentFilled?.Invoke(FullSegments);
            }
        }

        public void ResetEnergy()
        {
            _currentPoints = 0f;
            _gainMultiplier = 1f;
            _gainBoostTimer = 0f;
            OnEnergyChanged?.Invoke(_currentPoints, MaxPoints);
        }
    }
}
