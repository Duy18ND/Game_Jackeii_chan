using UnityEngine;

namespace HacHo
{
    /// <summary>Bà Lang: gives the herb quest and rewards it. No collider, so she cannot be hurt or block.</summary>
    public class BaLang : MonoBehaviour
    {
        // TODO(thiết kế): all lines are temporary.
        private const string AskLine = "Bà Lang: Cháu hái giúp bà năm cây thuốc nam ở quanh bến nhé. (tạm)";
        private const string ProgressLine = "Bà Lang: Mới được {0}/{1} cây, cháu tìm thêm cho bà. (tạm)";
        private const string DoneLine = "Bà Lang: Đủ thuốc rồi. Uống bát này cho dai sức! Máu tối đa +{0}. (tạm)";
        private const string AfterLine = "Bà Lang: Đi đường cẩn thận nghe cháu. (tạm)";

        [SerializeField] private HerbQuestConfig config;

        private HerbQuestSettings _settings;
        private HerbQuest _quest;
        private SaveService _service;
        private HealthComponent _health;
        private Transform _player;
        private bool _inRange;
        private string _message;
        private float _messageTimer;

        public static BaLang Active { get; private set; }

        public HerbQuest Quest => _quest ??= new HerbQuest(Settings.requiredHerbs, Settings.maxHealthBonus);

        private HerbQuestSettings Settings =>
            _settings ??= config != null ? config.settings : new HerbQuestSettings();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Active = null;

        public void Configure(HerbQuestConfig questConfig) => config = questConfig;

        public void CollectHerb(string herbId)
        {
            if (!Quest.Collect(herbId)) return;
            Say($"Hái được thuốc nam ({Quest.Found}/{Quest.Required})");
            if (_service != null && _service.Session != null) Quest.CaptureInto(_service.Session);
        }

        private void OnEnable()
        {
            Active = this;
            Bind(SaveService.Active);
        }

        private void Start()
        {
            Bind(SaveService.Active);
            // A scene loaded without ApplySession still shows the progress of the running session.
            if (_service != null && _service.Session != null) HandleApply(_service.Session);
        }

        private void OnDisable()
        {
            Bind(null);
            if (Active == this) Active = null;
        }

        private void Update()
        {
            if (!ReferenceEquals(_service, SaveService.Active)) Bind(SaveService.Active);
            if (_messageTimer > 0f) _messageTimer -= Time.deltaTime;
            if (!FindPlayer()) return;

            bool near = ((Vector2)(_player.position - transform.position)).sqrMagnitude
                <= Settings.talkRadius * Settings.talkRadius;
            bool arrived = near && !_inRange;
            _inRange = near;
            if (!near) return;

            // TODO(thiết kế): no Interact action exists; walking up to her is the talk.
            if (Quest.TryComplete()) Reward();
            else if (arrived)
            {
                Say(Quest.IsCompleted ? AfterLine
                    : Quest.Found == 0 ? AskLine : string.Format(ProgressLine, Quest.Found, Quest.Required));
            }
        }

        private void Reward()
        {
            Say(string.Format(DoneLine, Quest.MaxHealthBonus));
            SaveData session = _service != null ? _service.Session : null;
            int maxHealth = _health != null ? _health.MaxHealth + Quest.MaxHealthBonus : 0;
            if (session != null)
            {
                Quest.CaptureInto(session);
                maxHealth = session.maxHealth;
            }
            if (_health == null) return;
            _health.SetMaxHealth(maxHealth, refill: false);
            _health.Heal(Quest.MaxHealthBonus);
        }

        private bool FindPlayer()
        {
            if (_player != null) return true;
            GameObject found = GameObject.FindWithTag("Player");
            if (found == null) return false;
            _player = found.transform;
            _health = found.GetComponent<HealthComponent>();
            SaveData session = _service != null ? _service.Session : null;
            if (session != null) ApplyMaxHealth(session);
            return true;
        }

        // The save holds the total max HP, so applying it again (here or elsewhere) changes nothing.
        private void ApplyMaxHealth(SaveData data)
        {
            if (_health != null && data.maxHealth > 0 && data.maxHealth != _health.MaxHealth)
            {
                _health.SetMaxHealth(data.maxHealth);
            }
        }

        private void Say(string message)
        {
            _message = message;
            _messageTimer = Settings.dialogueSeconds;
        }

        private void OnGUI()
        {
            if (_messageTimer > 0f) MiniGameGui.Label(Screen.height * 0.74f, _message, 18, DongHoPalette.DenThan);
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

        private void HandleCapture(SaveData data) => Quest.CaptureInto(data);

        private void HandleApply(SaveData data)
        {
            Quest.Reset(data);
            _inRange = false;
            if (FindPlayer()) ApplyMaxHealth(data);
        }
    }
}
