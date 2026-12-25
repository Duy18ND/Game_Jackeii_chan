using UnityEngine;

namespace HacHo
{
    /// <summary>
    /// M4-05: plays sprite effects from a fixed pool of SpriteRenderers built in Awake (no Instantiate and no
    /// allocation while playing). Scaled effects freeze with hit-stop on the frame they are on, so frame 0 of
    /// every strip is the readable impact pose.
    /// </summary>
    [DefaultExecutionOrder(1000)] // after the camera and fighters have moved this frame
    public class VfxPlayer : MonoBehaviour
    {
        private struct Live
        {
            public VfxDef Def;
            public Sprite Single;
            public Transform Follow;
            public bool Following;
            public Vector3 Origin;
            public Color Tint;
            public float Age;
            public float Scale;
            public float AlphaScale;
            public int Facing;
        }

        [SerializeField] private VfxLibrary library;

        private VfxSlotPool _pool;
        private SpriteRenderer[] _renderers;
        private Live[] _live;

        public static VfxPlayer Active { get; private set; }

        public VfxLibrary Library => library;
        public int LiveCount => _pool != null ? _pool.ActiveCount : 0;
        public bool ReducedFlashing => VfxSettings.Resolve(library != null && library.reducedFlashingDefault);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Active = null;
        }

        public void Configure(VfxLibrary vfxLibrary)
        {
            library = vfxLibrary;
        }

        private void Awake()
        {
            Build();
        }

        private void OnEnable()
        {
            Active = this;
        }

        private void OnDisable()
        {
            StopAll();
            if (Active == this) Active = null;
        }

        private void Build()
        {
            if (_pool != null) return;
            _pool = new VfxSlotPool(library != null ? library.maxLiveEffects : 24);
            _renderers = new SpriteRenderer[_pool.Capacity];
            _live = new Live[_pool.Capacity];
            for (int i = 0; i < _renderers.Length; i++)
            {
                var go = new GameObject("Vfx_" + i);
                go.transform.SetParent(transform, false);
                _renderers[i] = go.AddComponent<SpriteRenderer>();
                _renderers[i].enabled = false;
            }
        }

        /// <summary>
        /// Starts an effect and returns its handle (0 = not played). <paramref name="position"/> is a world
        /// position, or an offset from <paramref name="follow"/> when given. A delayed effect stays hidden.
        /// </summary>
        public int Play(VfxKind kind, Vector3 position, int facing = 1, Transform follow = null, float scale = 1f,
            float delaySeconds = 0f, Sprite single = null)
        {
            if (library == null || _pool == null || !isActiveAndEnabled) return 0;
            VfxDef def = library.Find(kind);
            if (def == null || (single == null && (def.frames == null || def.frames.Length == 0))) return 0;

            int handle = _pool.Acquire(def.priority);
            if (handle == 0) return 0;

            int slot = VfxSlotPool.SlotOf(handle);
            _live[slot] = new Live
            {
                Def = def,
                Single = single,
                Follow = follow,
                Following = follow != null,
                Origin = position,
                Tint = Color.white,
                Age = -Mathf.Max(0f, delaySeconds),
                Scale = scale,
                AlphaScale = ReducedFlashing ? library.reducedAlphaScale : 1f,
                Facing = facing >= 0 ? 1 : -1
            };
            _renderers[slot].sortingOrder = def.sortingOrder;
            Render(slot);
            return handle;
        }

        public bool IsAlive(int handle) => _pool != null && _pool.IsAlive(handle);

        public void SetTint(int handle, Color tint)
        {
            if (!IsAlive(handle)) return;
            int slot = VfxSlotPool.SlotOf(handle);
            _live[slot].Tint = tint;
            Render(slot);
        }

        public void SetScale(int handle, float scale)
        {
            if (IsAlive(handle)) _live[VfxSlotPool.SlotOf(handle)].Scale = scale;
        }

        public void Stop(int handle)
        {
            if (IsAlive(handle)) Release(VfxSlotPool.SlotOf(handle));
        }

        public void StopAll()
        {
            if (_pool == null) return;
            for (int i = 0; i < _pool.Capacity; i++) Release(i);
        }

        private void LateUpdate()
        {
            if (_pool == null || _pool.ActiveCount == 0) return;
            for (int i = 0; i < _pool.Capacity; i++)
            {
                if (!_pool.IsActiveSlot(i)) continue;
                VfxDef def = _live[i].Def;
                _live[i].Age += def.unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

                bool followLost = _live[i].Following &&
                                  (_live[i].Follow == null || !_live[i].Follow.gameObject.activeInHierarchy);
                if (followLost || (!def.loop && _live[i].Age >= def.Duration))
                {
                    Release(i);
                    continue;
                }

                Render(i);
            }
        }

        private void Render(int slot)
        {
            SpriteRenderer sr = _renderers[slot];
            Live live = _live[slot];
            VfxDef def = live.Def;
            if (live.Age < 0f)
            {
                sr.enabled = false;
                return;
            }

            float progress = def.loop ? 0f : VfxTimeline.Progress(live.Age, def.Duration);
            sr.sprite = live.Single != null
                ? live.Single
                : def.frames[VfxTimeline.FrameIndex(live.Age, def.frameSeconds, def.frames.Length, def.loop)];
            sr.flipX = live.Facing < 0;
            Color c = live.Tint;
            c.a = VfxTimeline.Alpha(progress, def.fadeStart, def.alpha * live.AlphaScale);
            sr.color = c;

            float age = def.loop ? 0f : live.Age;
            Vector3 basePos = live.Following ? live.Follow.position + live.Origin : live.Origin;
            basePos.x += (def.offset.x + def.velocity.x * age) * live.Facing;
            basePos.y += def.offset.y + def.velocity.y * age;
            if (live.Following) basePos.z = 0f;
            float scale = live.Scale * VfxTimeline.Scale(progress, def.startScale, def.endScale);
            Transform t = sr.transform;
            t.position = basePos;
            t.localScale = new Vector3(scale, scale, 1f);
            sr.enabled = true;
        }

        private void Release(int slot)
        {
            if (_renderers[slot] != null)
            {
                _renderers[slot].enabled = false;
                _renderers[slot].sprite = null;
            }
            _live[slot] = default;
            _pool.ReleaseSlot(slot);
        }
    }
}
