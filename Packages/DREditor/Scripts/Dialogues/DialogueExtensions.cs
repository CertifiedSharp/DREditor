//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.Characters;
using System.Collections.Generic;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Additional extensions to help in handling dialogue.
    /// </summary>
    public static class DialogueExtensions
    {
        /// <summary>
        /// Retrieves a list of unique characters found in the dialogue.
        /// </summary>
        /// <param name="dialogue">The dialogue being scanned.</param>
        /// <returns>List of unique characters found in the dialogue.</returns>
        public static List<Character> GetCharactersInDialogue(this Dialogue dialogue)
        {
            List<Character> characters = new();

            ScanCharactersInDialogue(characters, dialogue);

            return characters;
        }

        /// <summary>
        /// Updates a sent list to fill with unique characters found in a dialogue asset.
        /// </summary>
        /// <typeparam name="T">The target type of line being held by the dialogue.</typeparam>
        /// <param name="characters">List of unique characters to update.</param>
        /// <param name="dialogue">The dialogue being scanned.</param>
        private static void ScanCharactersInDialogue<T>(List<Character> characters, DialogueBase<T> dialogue)
            where T : Line
        {
            foreach (Line line in dialogue.Lines)
                if (!characters.Contains(line.Speaker))
                    characters.Add(line.Speaker);

            if (dialogue.GetEndEvent<DirectTo>() != null &&
                dialogue.GetEndEvent<DirectTo>().NewDialogue != null &&
                dialogue != dialogue.GetEndEvent<DirectTo>().NewDialogue &&
                dialogue.GetEndEvent<DirectTo>().NewDialogue.IsValid(out DialogueBase<T> validResult))
                ScanCharactersInDialogue(characters, validResult);
        }

        /// <summary>
        /// Checks whether a dialogue is a dialogue base containing lines of type <typeparamref name="T"/> and if so outputs it.
        /// </summary>
        /// <typeparam name="T">The target type of line being held by the dialogue.</typeparam>
        /// <param name="dialogue">The dialogue being evaluated and casted.</param>
        /// <param name="result">The dialogue core as a dialogue base containing lines of type <typeparamref name="T"/>.</param>
        /// <returns>True if the dialogue is that kind of dialogue base.</returns>
        public static bool IsValid<T>(this DialogueCore dialogue, out DialogueBase<T> result)
        {
            result = null;

            if (dialogue is DialogueBase<T> validResult)
                result = validResult;

            return result != null;
        }
    }
}
