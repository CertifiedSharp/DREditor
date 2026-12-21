//Completely Reworked Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
//Originally done by Willy Bee
using DREditor.EventObjects;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.UI.RegulationRules
{
    /// <summary>
    ///
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Regulations/Regulation", fileName = "Regulation")]
    public class Regulation : ScriptableObject, IRegulation
    {
        /// <summary>
        ///
        /// </summary>
        [Header("")]
        [Space]
        [Tooltip("")]
        [FormerlySerializedAs("stateData")]
        [SerializeField] protected ActiveBySceneEvent state;

        /// <summary>
        ///
        /// </summary>
        [Tooltip("")]
        [FormerlySerializedAs("regulationImg")]
        [SerializeField] protected Sprite image;

        /// <summary>
        ///
        /// </summary>
        [Tooltip("")]
        [TextArea]
        [SerializeField] protected string text;


        public Sprite Image => image;

        public string Text => text;


        /// <inheritdoc/>
        public virtual void Initialize()
        {
            if (state != null)
                state.Initialize();
        }

        /// <inheritdoc/>
        public virtual void Resolve()
        {
            if (state != null)
                state.Resolve();
        }

        /// <inheritdoc/>
        public virtual bool IsActiveRegulation() => state == null || state.Value;

        /// <inheritdoc/>
        public virtual void SetRegulationState(bool active)
        {
            if (state != null)
                state.Load(active);
        }
        

#if UNITY_EDITOR

        /// <summary>
        ///
        /// </summary>
        /// <param name="text"></param>
        public virtual void SetText(string text) => this.text = text;

        /// <summary>
        ///
        /// </summary>
        /// <param name="image"></param>
        public virtual void SetImage(Sprite image) => this.image = image;

#endif
    }
}