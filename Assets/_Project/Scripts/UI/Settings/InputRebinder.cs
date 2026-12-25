using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace HacHo
{
    /// <summary>Every Input System rebinding call of the game lives here.</summary>
    public sealed class InputRebinder
    {
        // TODO(thiết kế): the design gives no time limit for waiting for a new key.
        private const float TimeoutSeconds = 6f;

        private InputActionRebindingExtensions.RebindingOperation _operation;

        public bool IsListening => _operation != null;

        /// <summary>The path written in the asset, or null when the asset has no such binding.</summary>
        public static string DefaultPath(InputActionAsset actions, string slotId)
        {
            RebindableSlot slot = RebindRules.Find(slotId);
            InputAction action = Action(actions, slot);
            int index = IndexOf(action, slot);
            return index < 0 ? null : action.bindings[index].path;
        }

        public static void Apply(InputActionAsset actions, IReadOnlyList<KeyOverride> overrides)
        {
            foreach (RebindableSlot slot in RebindRules.Slots)
            {
                InputAction action = Action(actions, slot);
                int index = IndexOf(action, slot);
                if (index < 0) continue;

                string path = RebindRules.PathOf(overrides, slot.Id, _ => null);
                if (path != null) action.ApplyBindingOverride(index, path);
                else action.RemoveBindingOverride(index);
            }
        }

        public static string DisplayName(string path) => string.IsNullOrEmpty(path)
            ? "—"
            : InputControlPath.ToHumanReadableString(path, InputControlPath.HumanReadableStringOptions.OmitDevice);

        /// <summary>
        /// Waits for a control of the slot's device. The action must be disabled. onDone gets null when
        /// cancelled or timed out.
        /// </summary>
        public void Listen(InputActionAsset actions, string slotId, Action<string> onDone)
        {
            Stop();
            RebindableSlot slot = RebindRules.Find(slotId);
            InputAction action = Action(actions, slot);
            int index = IndexOf(action, slot);
            if (index < 0)
            {
                onDone?.Invoke(null);
                return;
            }

            action.Disable(); // rebinding throws on an enabled action
            string picked = null;
            _operation = action.PerformInteractiveRebinding(index)
                .WithControlsHavingToMatchPath("<" + slot.Device + ">")
                .WithControlsExcluding("<Keyboard>/anyKey")
                .WithCancelingThrough(slot.Device == RebindableSlot.Keyboard ? "<Keyboard>/escape" : "<Gamepad>/start")
                .WithTimeout(TimeoutSeconds)
                .OnMatchWaitForAnother(0.1f)
                .OnApplyBinding((operation, path) => picked = path)
                .OnComplete(operation => Finish(onDone, picked))
                .OnCancel(operation => Finish(onDone, null));
            _operation.Start();
        }

        /// <summary>Drops a pending capture without calling back (menu closed, scene unloaded).</summary>
        public void Stop()
        {
            InputActionRebindingExtensions.RebindingOperation operation = _operation;
            _operation = null;
            operation?.Dispose();
        }

        private void Finish(Action<string> onDone, string path)
        {
            if (_operation == null) return;
            Stop();
            onDone?.Invoke(path);
        }

        private static InputAction Action(InputActionAsset actions, RebindableSlot slot) =>
            actions == null || slot == null ? null : actions.FindAction("Gameplay/" + slot.Action, throwIfNotFound: false);

        private static int IndexOf(InputAction action, RebindableSlot slot)
        {
            if (action == null) return -1;

            for (int i = 0; i < action.bindings.Count; i++)
            {
                InputBinding binding = action.bindings[i];
                if (binding.groups == null || !binding.groups.Contains(slot.Device)) continue;
                if (slot.Part == null)
                {
                    if (!binding.isComposite && !binding.isPartOfComposite) return i;
                }
                else if (binding.isPartOfComposite && binding.name == slot.Part) return i;
            }

            return -1;
        }
    }
}
