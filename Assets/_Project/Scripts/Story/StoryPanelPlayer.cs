using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>
    /// M3-08: full-screen Dong Ho story panels (IMGUI, same stack as the HUD). Confirm or Attack advances,
    /// holding either skips the sequence. Runs on unscaled time, so it works while the game is paused.
    /// It does not block gameplay: the caller disables PlayerController / pauses until <see cref="OnFinished"/>.
    /// </summary>
    public class StoryPanelPlayer : MonoBehaviour
    {
        public const string AdvanceHintKey = "ui.story.hint_advance";
        public const string SkipHintKey = "ui.story.hint_skip";

        private const float ReferenceHeight = 720f;
        private const float MaxStepSeconds = 0.1f;

        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private StringTable stringTable;
        [Tooltip("Optional. Empty = OS font (not available on WebGL).")]
        [SerializeField] private Font font;
        [SerializeField] private StorySequenceDef sequenceOnStart;
        // TODO(thiết kế): fade and skip-hold durations are not in the design.
        [SerializeField, Min(0f)] private float fadeSeconds = 0.35f;
        [SerializeField, Min(0.1f)] private float skipHoldSeconds = 1f;

        private readonly StorySequenceRunner _runner = new StorySequenceRunner();
        private InputActionAsset _ownActions;
        private InputAction _confirmAction;
        private InputAction _attackAction;
        private StorySequenceDef _sequence;
        private GUIStyle _captionStyle;
        private GUIStyle _hintStyle;
        private string _caption;
        private string _advanceHint;
        private string _skipHint;
        private int _shownIndex = -1;

        public event Action OnFinished;

        public bool IsPlaying => _runner.IsRunning;
        public bool WasSkipped => _runner.WasSkipped;

        public void Configure(InputActionAsset actions, StringTable table)
        {
            inputActions = actions;
            stringTable = table;
        }

        /// <summary>Starts a sequence. A null or empty one finishes immediately so callers never hang.</summary>
        public void Play(StorySequenceDef sequence)
        {
            EnsureInput();
            SetInputEnabled(true);

            _sequence = sequence;
            _shownIndex = -1;
            _advanceHint = StringTableLookup.Get(stringTable, AdvanceHintKey);
            _skipHint = StringTableLookup.Get(stringTable, SkipHintKey);
            _runner.Start(sequence != null ? sequence.panels : null, sequence != null && sequence.allowSkip,
                fadeSeconds, skipHoldSeconds);

            if (!_runner.IsRunning)
            {
                Finish();
                return;
            }

            RefreshCaption();
        }

        private void Awake()
        {
            useGUILayout = false;
            if (font == null) font = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Tahoma", "Arial" }, 24);
        }

        private void Start()
        {
            if (sequenceOnStart != null && !IsPlaying) Play(sequenceOnStart);
        }

        private void OnDestroy()
        {
            if (_ownActions != null) Destroy(_ownActions);
        }

        private void Update()
        {
            if (!_runner.IsRunning) return;

            float step = Mathf.Min(Time.unscaledDeltaTime, MaxStepSeconds);
            _runner.Tick(step, IsDown(_confirmAction) || IsDown(_attackAction));

            if (_runner.IsRunning) RefreshCaption();
            else Finish();
        }

        private static bool IsDown(InputAction action)
        {
            // WasPressedThisFrame also catches a tap shorter than one frame.
            return action != null && (action.IsPressed() || action.WasPressedThisFrame());
        }

        private void EnsureInput()
        {
            if (_ownActions != null || inputActions == null) return;

            // A private copy, so enabling and disabling here never changes the player's actions.
            _ownActions = Instantiate(inputActions);
            _confirmAction = _ownActions.FindAction("Gameplay/Confirm", throwIfNotFound: false);
            _attackAction = _ownActions.FindAction("Gameplay/Attack", throwIfNotFound: false);
        }

        private void SetInputEnabled(bool value)
        {
            if (value)
            {
                _confirmAction?.Enable();
                _attackAction?.Enable();
            }
            else
            {
                _confirmAction?.Disable();
                _attackAction?.Disable();
            }
        }

        private void RefreshCaption()
        {
            if (_shownIndex == _runner.PanelIndex) return;

            _shownIndex = _runner.PanelIndex;
            _caption = StringTableLookup.Get(stringTable, _sequence.panels[_shownIndex].captionKey);
        }

        private void Finish()
        {
            SetInputEnabled(false);
            OnFinished?.Invoke();
        }

        private void OnGUI()
        {
            if (!_runner.IsRunning) return;

            EnsureStyles();
            GUI.depth = -100; // above the HUD

            float width = Screen.width;
            float height = Screen.height;
            float scale = height / ReferenceHeight;
            _captionStyle.fontSize = Mathf.RoundToInt(28f * scale);
            _hintStyle.fontSize = Mathf.RoundToInt(16f * scale);

            Color previous = GUI.color;

            // The backdrop stays opaque so the scene never flashes between panels.
            DrawBlock(new Rect(0f, 0f, width, height), DongHoPalette.DenThan, 1f);

            float alpha = _runner.Alpha;
            var picture = new Rect(width * 0.14f, height * 0.07f, width * 0.72f, height * 0.63f);
            float border = 8f * scale;
            DrawBlock(new Rect(picture.x - border, picture.y - border, picture.width + border * 2f,
                picture.height + border * 2f), DongHoPalette.TrangDiep, alpha);

            Sprite image = _sequence.panels[_shownIndex].image;
            if (image != null) DrawSprite(picture, image, alpha);
            else DrawBlock(picture, PlaceholderColor(_shownIndex), alpha);

            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.Label(new Rect(width * 0.12f, height * 0.73f, width * 0.76f, height * 0.18f), _caption, _captionStyle);

            GUI.color = Color.white;
            var hint = new Rect(width * 0.5f, height - 40f * scale, width * 0.5f - 20f * scale, 26f * scale);
            GUI.Label(hint, _advanceHint, _hintStyle);

            float skip = _runner.SkipProgress;
            if (skip > 0.15f)
            {
                GUI.Label(new Rect(hint.x, hint.y - 34f * scale, hint.width, hint.height), _skipHint, _hintStyle);
                DrawBlock(new Rect(hint.xMax - 160f * scale, hint.y - 8f * scale, 160f * scale * skip, 6f * scale),
                    DongHoPalette.VangHoaHoe, 1f);
            }

            GUI.color = previous;
        }

        private void EnsureStyles()
        {
            if (_captionStyle != null) return;

            _captionStyle = new GUIStyle(GUI.skin.label)
            {
                font = font,
                alignment = TextAnchor.UpperCenter,
                wordWrap = true,
                normal = { textColor = DongHoPalette.TrangDiep }
            };

            _hintStyle = new GUIStyle(GUI.skin.label)
            {
                font = font,
                alignment = TextAnchor.MiddleRight,
                normal = { textColor = DongHoPalette.VangHoaHoe }
            };
        }

        private static void DrawBlock(Rect rect, Color color, float alpha)
        {
            color.a *= alpha;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
        }

        private static Color PlaceholderColor(int index)
        {
            switch (index % 3)
            {
                case 0: return DongHoPalette.XanhLa;
                case 1: return DongHoPalette.NauDat;
                default: return DongHoPalette.XanhCham;
            }
        }

        /// <summary>Draws the sprite's own region of its texture, letterboxed inside the frame.</summary>
        private static void DrawSprite(Rect frame, Sprite sprite, float alpha)
        {
            Rect source = sprite.textureRect;
            float fit = Mathf.Min(frame.width / source.width, frame.height / source.height);
            var target = new Rect(0f, 0f, source.width * fit, source.height * fit) { center = frame.center };
            Texture texture = sprite.texture;
            var uv = new Rect(source.x / texture.width, source.y / texture.height,
                source.width / texture.width, source.height / texture.height);
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTextureWithTexCoords(target, texture, uv);
        }
    }
}
