// Author: Bart Heijltjes (Wispfire)
// EventObjects - A scriptable-object based messaging system for Unity
//
// Copyright (c) 2019 Bart Heijltjes (Wispfire)
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.
//

//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Holds/tracks a <typeparamref name="T"/> value combined with a <typeparamref name="TY"/> to notify systems that the active value has changed.
    /// </summary>
    /// <typeparam name="T">The type of value that will be held and tracked by this event.</typeparam>
    /// <typeparam name="TY">A unity event that passes <typeparamref name="T"/>.</typeparam>
    public abstract class ValueWithEvent<T,TY> : BaseValueWithEvent where TY : UnityEvent<T>, new()
    {
        /// <summary>
        /// When checked, always invokes the events even if the updated value is the current one.
        /// </summary>
        [Tooltip("When checked, always invokes the events even if the updated value is the current one.")]
        [SerializeField] protected bool alwaysInvokeOnSetValue = false;

        /// <summary>
        /// Unity Event invoked when the value is updated and passes the updated value.
        /// </summary>
        [Header("Unity Event invoked when the value is updated and passes the updated value.")]
        [SerializeField] protected TY OnChange = new();


        /// <summary>
        /// The initial/first <typeparamref name="T"/> tracked by this event.
        /// </summary>
        [Header("Debug Viewing")]
        [Space]
        [Tooltip("The initial/first value tracked by this event.")]
        [FormerlySerializedAs("InitialValue")]
        [SerializeField] protected T initialValue;

        /// <summary>
        /// The <typeparamref name="T"/> tracked by this event.
        /// </summary>
        [Tooltip("The value tracked by this event.")]
        [SerializeField] private T _value;


        /// <summary>
        /// The initial/first <typeparamref name="T"/> tracked by this event.
        /// </summary>
        public virtual T InitialValue => initialValue;

        /// <summary>
        /// The <typeparamref name="T"/> tracked by this event.
        /// </summary>
        public virtual T Value
        {
            get
            {
                if (!IsInitialized) 
                    Init();

                return _value;
            }

            set => SetValue(value);
        }

        /// <inheritdoc/>
        public override bool IsInitialized { get; protected set; }


        protected virtual void OnEnable()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.playModeStateChanged += PlayModeStateChange;
#endif
        }

        protected virtual void OnDisable()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.playModeStateChanged -= PlayModeStateChange;
#endif
        }
#if UNITY_EDITOR
        /// <summary>
        /// In the editor, reset IsInitialized value when changing playmode.
        /// </summary>
        /// <param name="state">The state the unity editor is in.</param>
        private void PlayModeStateChange(UnityEditor.PlayModeStateChange state)
        {
            if (state == UnityEditor.PlayModeStateChange.ExitingPlayMode ||
                state == UnityEditor.PlayModeStateChange.ExitingEditMode)
                Reset();
        }
#endif

        /// <inheritdoc/>
        public override void Reset()
        {
            _value = default;

            IsInitialized = false;
        }

        /// <inheritdoc/>
        public override void Invoke()
        {
            OnChange.Invoke(Value);

            InvokeUpdated();
        }

        /// <inheritdoc/>
        public override void Init()
        {
            if (debug)
                UnityEngine.Debug.Log("REPORT: " + name + "'s value Initialized to: " + InitialValue);

            _value = InitialValue;

            IsInitialized = true;
        }

        /// <summary>
        /// Attempts to update the value to the one sent and notify all systems listening to when this value is changed.
        /// </summary>
        /// <param name="newValue">The new value to be tracked and sent to listeners.</param>
        public virtual void SetValue(T newValue)
        {
            if (!IsInitialized)
                IsInitialized = true;

            if (CanBeUpdatedWith(newValue))
                UpdateValueTo(newValue);

            if (newValue == null)
                _value = default;

            if (debug)
                UnityEngine.Debug.Log(name + "'s value set to: " + _value);
        }

        /// <summary>
        /// Evaluates whether the sent value can be used the replace the current one.
        /// </summary>
        /// <param name="newValue">The new value to be tracked and sent to listeners.</param>
        /// <returns>Whether the sent value can be used the replace the current one.</returns>
        protected virtual bool CanBeUpdatedWith(T newValue) => newValue != null && (alwaysInvokeOnSetValue || !newValue.Equals(_value));

        /// <summary>
        /// Updates the current value held by this event to the new one sent.
        /// </summary>
        /// <param name="newValue">The new value to be tracked and sent to listeners.</param>
        protected virtual void UpdateValueTo(T newValue)
        {
            _value = newValue;

            OnChange.Invoke(newValue);

            InvokeUpdated();
        }

        /// <summary>
        /// Starts listening to when the value is updated and passing the updated value.
        /// </summary>
        /// <param name="action">Callback response that's invoked whe the value is updated.</param>
        public virtual void AddListener(UnityAction<T> action)
        {
            if (debug)
                UnityEngine.Debug.Log(name + ": OnChange has been subscribed to.");

            OnChange.AddListener(action);
        }

        /// <summary>
        /// Stops listening to when the value is updated and passing the updated value.
        /// </summary>
        /// <param name="action">Callback response to unsubscribe.</param>
        public virtual void RemoveListener(UnityAction<T> action)
        {
            if (debug)
                UnityEngine.Debug.Log(name + ": OnChange has been unsubscribed to.");

            OnChange.RemoveListener(action);
        }
    }
}
