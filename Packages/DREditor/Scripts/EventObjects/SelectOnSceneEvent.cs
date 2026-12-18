//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine.EventSystems;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Scene Event Listener that once the event is invoked, sets the currently selected object to this one.
    /// </summary>
    [ClassHeader(nameof(SceneEventListener) +
        "\n\nScene Event Listener that once the event is invoked, sets the currently selected object to this one.")]
    public class SelectOnSceneEvent : SceneEventListener
    {
        protected override void OnResponseInvoked()
        {
            base.OnResponseInvoked();

            EventSystem.current.SetSelectedGameObject(gameObject);
        }
    }
}