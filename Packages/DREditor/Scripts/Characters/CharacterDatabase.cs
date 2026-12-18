//Original Author: SeleniumSoul
//Reworked Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Characters
{
    /// <summary>
    /// Database of characters that can speak in dialogue within the game.
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Characters/Database", fileName = "CharacterDatabase", order = 0)]
    public class CharacterDatabase : ScriptableObject
    {
        /// <summary>
        /// List of characters that can speak in dialogue within the game.
        /// </summary>
        [FormerlySerializedAs("Characters")]
        [SerializeField] protected List<Character> characters = new();


        /// <summary>
        /// List of characters that can speak in dialogue within the game.
        /// </summary>
        public virtual List<Character> Characters => characters;


        /// <summary>
        /// Gets the list of display names from the collection of characters. (Last Name First Name)
        /// </summary>
        /// <returns>String array of the list of display names from the collection of characters.</returns>
        public virtual string[] GetNames() => Characters.OfType<Student>()
            .Select(character => $"{character.LastName} {character.FirstName}")
            .ToArray();

        /// <summary>
        /// Retrieves the character by their first name.
        /// </summary>
        /// <param name="firstName">The first name of the desired character.</param>
        /// <returns>The character whose first name matches <paramref name="firstName"/>, null if not found.</returns>
        public virtual Character GetCharacter(string firstName) => 
            Characters.FirstOrDefault(character => character.FirstName == firstName);

        /// <summary>
        /// Retrieves the character by whether their first name is contained within <paramref name="text"/>.
        /// </summary>
        /// <param name="text">The text that should contain a characters first name.</param>
        /// <returns>Character asset whose first name is contained within <paramref name="text"/>.</returns>
        public virtual Character GetCharacterByContains(string text) => 
            Characters.FirstOrDefault(character => text.Contains(character.FirstName));

        /// <summary>
        /// Retrieves a collection from <see cref="Characters"/> made up of only characters that free time can be spent with.
        /// </summary>
        /// <returns>A collection from <see cref="Characters"/> made up of only characters that free time can be spent with.</returns>
        public virtual List<Character> GetFTECharacterList() => 
            Characters.Where((character) => !character.NotFTECharacter).ToList();

        /// <summary>
        /// Gets the total number of characters who can be spawned in the game.
        /// </summary>
        /// <returns>The int total number of characters who can be spawned in the game.</returns>
        public virtual int GetActorPrefabCount() => 
            Characters.Where((character) => character.ActorPrefab != null).Count();

        /// <summary>
        /// Whether or not the list of characters is considered valid.
        /// </summary>
        /// <returns>True if the list of characters is considered valid.</returns>
        public virtual bool IsValid()
        {
            if (Characters != null && 
                Characters.Count != 0 && 
                Characters.Where((character) => character == null).Count() == 0)
                return true;

            UnityEngine.Debug.LogWarning("Add at least one character in the CharacterDatabase or an element empty?");

            return false;
        }
    }
}