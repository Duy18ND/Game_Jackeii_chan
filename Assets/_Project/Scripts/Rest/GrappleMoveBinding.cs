using UnityEngine;

namespace HacHo
{
    /// <summary>Restores the learned moves of the save session onto Truong.</summary>
    public class GrappleMoveBinding : MonoBehaviour
    {
        [SerializeField] private GrappleMoveCatalog catalog;

        private GrappleMoveSettings _fallback;
        private SaveService _service;

        public GrappleMoveSettings Settings =>
            catalog != null ? catalog.settings : _fallback ??= new GrappleMoveSettings();

        public void Configure(GrappleMoveCatalog moveCatalog) => catalog = moveCatalog;

        private void OnEnable() => Bind(SaveService.Active);

        private void Start()
        {
            Bind(SaveService.Active);
            Refresh();
        }

        private void OnDisable() => Bind(null);

        public void Refresh()
        {
            SaveData data = SaveService.Active != null ? SaveService.Active.Session : null;
            if (data != null) Apply(data);
        }

        private void Apply(SaveData data)
        {
            GrappleMoveBonuses bonuses = GrappleMoveRules.Aggregate(Settings, data.unlockedGrappleIds);
            if (TryGetComponent(out GrappleSystem grapple)) grapple.SetMoveBonuses(bonuses);
            if (TryGetComponent(out GuardSystem guard)) guard.SetMaxStaminaBonus(bonuses.guardStaminaBonus);
        }

        private void Bind(SaveService service)
        {
            if (ReferenceEquals(_service, service)) return;
            if (!ReferenceEquals(_service, null)) _service.OnApply -= Apply;
            _service = service;
            if (!ReferenceEquals(_service, null)) _service.OnApply += Apply;
        }
    }
}
