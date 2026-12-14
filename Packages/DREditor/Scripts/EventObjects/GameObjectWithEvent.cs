//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// ValueWithEvent to globally control a game object variable.
    /// </summary>
    [Serializable]
    [CreateAssetMenu(menuName = "DREditor/Event Objects/GameObject", fileName = "New GameObject")]
    public class GameObjectWithEvent : ValueWithEvent<GameObject, GameObjectEvent> { }
}