//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Kill/Cure: Beautiful Vice
using System;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DREditor.Dialogues.Events
{
	/// <summary>
	/// Dialogue event intended to flash the sprite (usually white) of the current character that is speaking.
	/// </summary>
	[Serializable]
	public class SpriteFlash : IDisplayableDialogueEvent
	{
		/// <summary>
		/// Whether to show the UI help box for details on this dialogue event.
		/// </summary>
		protected bool _showHelp = false;

		/// <inheritdoc/>
		public virtual void TriggerDialogueEvent() => DialogueEventSystem.TriggerEvent("SpriteFlash");

#if UNITY_EDITOR
        /// <inheritdoc/>
        public virtual void EditorUI(object value = null) =>
            EditorGUILayout.HelpBox("The current character's sprite will flash at this point.", MessageType.Info, true);

        /// <inheritdoc/>
        public virtual void ToggleHelpBox() => _showHelp = !_showHelp;

        /// <inheritdoc/>
        public virtual void ShowHelpBox()
		{
			if (_showHelp) 
				EditorGUILayout.HelpBox("Dialogue event intended to flash the sprite (usually white) of the current character that is speaking.", 
					MessageType.Info, true);
		}
		#endif
	}
}
