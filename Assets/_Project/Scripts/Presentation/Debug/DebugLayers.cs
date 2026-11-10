using System;
using System.Collections.Generic;
using UnityEngine;

namespace Companion.Presentation
{
    /// <summary>
    /// The debug layers, to turn them on and off one by one and explain the trick step by step. Each layer is
    /// a group of views: turning the layer off turns the component off (and each view cleans up when turned off).
    /// It does not read the keyboard: whoever uses it tells it which layer to change.
    /// </summary>
    public sealed class DebugLayers : MonoBehaviour
    {
        [Serializable]
        public sealed class Layer
        {
            public string name;
            public Behaviour[] views;
            [Tooltip("How the game starts.")]
            public bool isOn = true;
        }

        [SerializeField] Layer[] layers;

        readonly List<Behaviour> retired = new List<Behaviour>();
        bool waiting;

        /// <summary>
        /// Optional. Called when debug mode goes from "no layer on" to "some" (true) or the other way around
        /// (false), with what has to be done to apply the change. Whoever hooks in (the recording kit, with its
        /// switch) decides when to apply it; if nobody hooks in, it is applied right away.
        /// </summary>
        public Action<bool, Action> OnDebugModeChanged { get; set; }

        public int Count => layers.Length;

        public bool AnyOn
        {
            get
            {
                foreach (Layer layer in layers)
                    if (layer.isOn) return true;
                return false;
            }
        }

        void Start()
        {
            foreach (Layer layer in layers) Apply(layer, layer.isOn);
        }

        public void Toggle(int number) => SetLayer(number, !layers[number].isOn);

        public void TurnOn(int number) => SetLayer(number, true);

        public void TurnOff(int number) => SetLayer(number, false);

        public void ToggleAll() => SetAll(!AnyOn);

        public void TurnOnAll() => SetAll(true);

        public void TurnOffAll() => SetAll(false);

        /// <summary>A view that must not be turned on again (the downed hunter).</summary>
        public void Retire(Behaviour view) => retired.Add(view);

        void SetLayer(int number, bool turnOn)
        {
            Layer layer = layers[number];
            if (waiting || layer.isOn == turnOn) return;

            // Changes debug mode if it is the first layer to be turned on or the last to be turned off.
            bool changesMode = turnOn ? !AnyOn : OthersOff(layer);
            Change(changesMode, turnOn, () => Apply(layer, turnOn));
        }

        void SetAll(bool turnOn)
        {
            if (waiting) return;

            bool changesMode = turnOn != AnyOn;
            Change(changesMode, turnOn, () =>
            {
                foreach (Layer layer in layers) Apply(layer, turnOn);
            });
        }

        void Change(bool changesMode, bool turnOn, Action apply)
        {
            if (!changesMode || OnDebugModeChanged == null)
            {
                apply();
                return;
            }

            waiting = true;
            OnDebugModeChanged(turnOn, () =>
            {
                waiting = false;
                apply();
            });
        }

        bool OthersOff(Layer current)
        {
            foreach (Layer layer in layers)
                if (layer != current && layer.isOn) return false;
            return true;
        }

        void Apply(Layer layer, bool isOn)
        {
            layer.isOn = isOn;
            foreach (Behaviour view in layer.views)
                if (view != null && !retired.Contains(view)) view.enabled = isOn;
        }
    }
}
