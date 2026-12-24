//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System.Collections;
using UnityEngine;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Helper extensions for easier use of unity's animator.
    /// </summary>
    public static class AnimatorExtensions
    {
        /// <summary>
        /// Waits for an animation state to complete.
        /// </summary>
        /// <param name="animator">The animator whose state is being tracked.</param>
        /// <param name="animatorLayer">The layer the state is located on.</param>
        /// <param name="endState">The end state being waited for (the animation state to reach 0 or 1).</param>
        /// <remarks>For context the current state of an animation is 0 or at the start of the animation and 1 being the end of the animation.</remarks>
        public static IEnumerator WaitForStateToComplete(this Animator animator, int animatorLayer = 0, float endState = 1f)
        {
            yield return null;

            endState = Mathf.Clamp(endState, 0f, 1f);

            while (animator.GetCurrentAnimatorStateInfo(animatorLayer).speed != 0 &&
                (animator.GetCurrentAnimatorStateInfo(animatorLayer).normalizedTime < endState ||
                animator.IsInTransition(animatorLayer)))
                yield return null;

            yield break;
        }

        /// <summary>
        /// Retrieves the animation clip with the specified name, otherwise null.
        /// </summary>
        /// <param name="animator">The animator being searched.</param>
        /// <param name="clipName">Name of the animation clip desired.</param>
        /// <returns>The animation clip with the specified name, otherwise null.</returns>
        public static AnimationClip GetAnimationClip(this Animator animator, string clipName)
        {
            foreach (AnimationClip ac in animator.runtimeAnimatorController.animationClips)
                if (ac.name == clipName)
                    return ac;

            UnityEngine.Debug.LogWarning($"ALERT: Animation Clip {clipName} was Not found! Check the Animator and make sure it's there!");

            return null;
        }
    }
}