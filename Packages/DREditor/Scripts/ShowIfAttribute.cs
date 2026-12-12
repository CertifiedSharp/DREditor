//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System;
using UnityEngine;

namespace DREditor
{
    /// <summary>
    /// Only displays the field in the inspector if the named method evaluates to true. <br/>
    /// <b>If you want it to show if the method evaluates false, the add "!" to the method name.</b>
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
    public sealed class ShowIfAttribute : PropertyAttribute
    {
        /// <summary>
        /// The name of the method to invoke to evaluate whether to display the targeted field to the inspector GUI.
        /// </summary>
        public string MethodName { get; private set; }

        /// <summary>
        /// The bool value the invoked <see cref="MethodName"/> must match in order for the field to show.
        /// </summary>
        public bool MatchingResult { get; private set; }


        /// <summary>
        /// Only displays the field in the inspector if the named method evaluates to true.
        /// </summary>
        /// <param name="methodName">
        /// The name of the method to invoke to evaluate whether to display the targeted field to the inspector GUI.
        /// </param>
        public ShowIfAttribute(string methodName)
        {
            MethodName = methodName.Replace("!", "");

            MatchingResult = !methodName.Contains("!");
        }
    }
}