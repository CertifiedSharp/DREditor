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

namespace DREditor.EventObjects
{
    /// <summary>
    /// Abstract class for scriptable objects that hold a value that's able to be tracked like a global event.
    /// </summary>
    public abstract class BaseValueWithEvent : ScriptableObject
    {
        /// <summary>
        /// When true, logs information about the event as it updates to the console.
        /// </summary>
        [Tooltip("When true, logs information about the event as it updates to the console.")]
        [SerializeField] protected bool debug = false;


        /// <summary>
        /// Unity Event invoked when the value is updated.
        /// </summary>
        [Header("Unity Event invoked when the value is updated.")]
        [SerializeField] protected UnityEvent OnUpdated = new();


        /// <summary>
        /// Whether or not this events first default value has been processed.
        /// </summary>
        public abstract bool IsInitialized { get; protected set; }


        /// <summary>
        /// Invokes the unity event to signify this events held value has been updated.
        /// </summary>
        protected virtual void InvokeUpdated() => OnUpdated?.Invoke();


        /// <summary>
        /// Initializes the first value this event will hold.
        /// </summary>
        public abstract void Init();

        /// <summary>
        /// Invokes unity events listening to when this events value is updated.
        /// </summary>
        public abstract void Invoke();

        /// <summary>
        /// Reset is called when the user hits the Reset button in the inspector's context menu or when adding the component for the first time.
        /// </summary>
        public abstract void Reset();


        /// <summary>
        /// Starts listening to when the value is updated without passing the updated value.
        /// </summary>
        /// <param name="action">Callback response that's invoked when the value is updated.</param>
        public virtual void AddListener(UnityAction action)
        {
            if (debug)
                UnityEngine.Debug.Log(name + ": OnUpdated has been subscribed to.");

            OnUpdated.AddListener(action);
        }

        /// <summary>
        /// Stops listening to when the value is updated without passing the updated value.
        /// </summary>
        /// <param name="action">Callback response to unsubscribe.</param>
        public virtual void RemoveListener(UnityAction action)
        {
            if (debug)
                UnityEngine.Debug.Log(name + ": OnUpdated has been unsubscribed to.");

            OnUpdated.RemoveListener(action);
        }
    }
}