//Original Author: SeleniumSoul
//Reworked Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;

namespace DREditor.Characters
{
    /// <summary>
    /// Scriptable Object containing character data plus a student card containing personal data on the character for the report card.
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Characters/Student", fileName = "New Student")]
    public class Student : Character
    {
        /// <summary>
        /// Personal data on the character for the report card UI.
        /// </summary>
        public StudentCard StudentCard;
    }
}