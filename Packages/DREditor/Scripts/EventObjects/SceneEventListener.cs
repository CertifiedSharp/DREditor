//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor.
using DREditor.Processables;
using UnityEngine;
using UnityEngine.Events;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Behaviour that listens to <see cref="SceneEvent"/>s and invokes a response through a unity event or overriden function.
    /// </summary>
    public class SceneEventListener : MonoBehaviour, ISceneEventListener, IPrioritizable
    {
        /// <summary>
        /// The global event this script will listen to.
        /// </summary>
        [Header(nameof(ISceneEventListener) + ", " + nameof(IPrioritizable) +
            "\n\nBehaviour that listens to " + nameof(SceneEvent) + "s and invokes a response through a unity event or overriden function.")]
        [Space]
        [Tooltip("The global event this script will listen to.")]
        [SerializeField] protected SceneEvent Event;

        /// <summary>
        /// Optional <see cref="BoolWithEvent"/> condition that must match a specified value in order for this script to invoke the response event.
        /// </summary>
        [Tooltip("Optional " + nameof(BoolWithEvent) + 
            " condition that must match a specified value in order for this script to invoke the response event.")]
        public BoolWithEvent Condition;

        /// <summary>
        /// What the <see cref="BoolWithEvent"/> condition's value must be in order for this script to invoke the response event. <br/>
        /// Does nothing if the condition is not filled.
        /// </summary>
        [ShowIf(nameof(ConditionAssigned))]
        [Tooltip("What the " + nameof(BoolWithEvent) + " condition's value must be in order for this script to invoke the response event." +
            "\nDoes nothing if the condition is not filled.")]
        [SerializeField] protected bool conditionMustBe = true;

        /// <summary>
        /// The priorty level for this object.
        /// </summary>
        [Tooltip("The priorty level for this object.")]
        [SerializeField] protected int priority = 0;


        /// <summary>
        /// The Unity Event invoked when the scene event is raised.
        /// </summary>
        [Header("The Unity Event invoked when the scene event is raised.")]
        [SerializeField] protected UnityEvent Response;


        /// <inheritdoc/>
        public virtual int Priority { get => priority; set => priority = value; }

        
        protected virtual void OnEnable()
        {
            if (Event != null)
                Event.RegisterListener(this);
        }

        protected virtual void OnDisable()
        {
            if (Event != null)
                Event.UnregisterListener(this);
        }

        /// <inheritdoc/>
        public virtual void OnEventRaised()
        {
            if (ConditionAssigned() && !ConditionMatchesTarget())
                return;

            InvokeResponse();
        }

        /// <summary>
        /// Evaluates whether the <see cref="Condition"/> field has been assigned.
        /// </summary>
        /// <returns>True if the <see cref="Condition"/> field has been assigned.</returns>
        protected virtual bool ConditionAssigned() => Condition != null;

        /// <summary>
        /// Evaluates whether <see cref="Condition"/>s value matches what the <see cref="conditionMustBe"/>.
        /// </summary>
        /// <returns>True if the <see cref="Condition"/>s value matches what the <see cref="conditionMustBe"/>.</returns>
        protected virtual bool ConditionMatchesTarget() => Condition.Value == conditionMustBe;

        /// <summary>
        /// Invokes the <see cref="Response"/> unity event.
        /// </summary>
        protected virtual void InvokeResponse() => Response.Invoke();


        /// <summary>
        /// Adds a runtime listener to the <see cref="Response"/> unity event.
        /// </summary>
        /// <param name="action">The callback function to execute when the event is invoked.</param>
        public virtual void AddListener(UnityAction action) => Response?.AddListener(action);

        /// <summary>
        /// Removes a runtime listener to the <see cref="Response"/> unity event.
        /// </summary>
        /// <param name="action">The callback function to remove.</param>
        public virtual void RemoveListener(UnityAction action) => Response?.RemoveListener(action);
    }
}