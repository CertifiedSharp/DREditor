//Original Author: Happy30
//Reworked Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Characters
{
    /// <summary>
    /// The scriptable object holding all data pertaining to a character in DREditor.
    /// </summary>
    [System.Serializable]
    public class Character : ScriptableObject, IDynamicCollection<ICharacterData>
    {
        /// <summary>
        /// The last name of the character.
        /// </summary>
        [FormerlySerializedAs("LastName")]
        [SerializeField] protected string lastName = "";

        /// <summary>
        /// The first name of the character.
        /// </summary>
        [FormerlySerializedAs("FirstName")]
        [SerializeField] protected string firstName = "";

        /// <summary>
        /// This characters designated default sprite.
        /// </summary>
        [FormerlySerializedAs("DefaultSprite")]
        [SerializeField] protected Texture2D defaultSprite;

        /// <summary>
        /// The specific portrait used for this character when they are speaking during trial gameplay.
        /// </summary>
        [FormerlySerializedAs("TrialPortrait")]
        [SerializeField] protected Texture2D trialPortrait;

        /// <summary>
        /// The specific portrait used for this character when they are speaking during NSD gameplay.
        /// </summary>
        [FormerlySerializedAs("NSDPortrait")]
        [SerializeField] protected Texture2D nSDPortrait;

        /// <summary>
        /// The Game Object of this character so that it can be spawned during gameplay.
        /// </summary>
        [FormerlySerializedAs("ActorPrefab")]
        [SerializeField] protected GameObject actorPrefab;

        /// <summary>
        /// The material specifically for rendering the black cut out behind the character in the Three D mode.
        /// </summary>
        [FormerlySerializedAs("BlackExpression")]
        [SerializeField] protected Material blackExpression;

        /// <summary>
        /// The texture containing the characters name to be displayed to the UI during dialogue gameplay.
        /// </summary>
        [FormerlySerializedAs("Nameplate")]
        [SerializeField] protected Texture2D nameplate;

        /// <summary>
        /// The texture containing the characters name to be displayed to the UI during trial gameplay.
        /// </summary>
        [FormerlySerializedAs("TrialNameplate")]
        [SerializeField] protected Texture2D trialNameplate;

        /// <summary>
        /// The height offset applied to the trial camera when looking at this character during trial gameplay.
        /// </summary>
        [FormerlySerializedAs("TrialHeight")]
        [SerializeField] protected float trialHeight = 7.88f;

        /// <summary>
        /// The trial index seat focus for the character during trial gameplay.
        /// </summary>
        [FormerlySerializedAs("TrialPosition")]
        [SerializeField] protected int trialPosition = 0;

        /// <summary>
        /// Data that when false this character is considered possible to interact with during free time.
        /// </summary>
        [FormerlySerializedAs("NotFTECharacter")]
        [SerializeField] protected bool notFTECharacter = false;
#if UNITY_EDITOR
        /// <summary>
        /// Editor only material that's used to fill in unfilled expression slots.
        /// </summary>
        [FormerlySerializedAs("MissingMat")]
        [SerializeField] protected Material missingMat;

        /// <summary>
        /// Editor only sprite that's used to fill in unfilled sprites slots.
        /// </summary>
        [FormerlySerializedAs("MissingTex")]
        [SerializeField] protected Sprite missingTex;

        /// <summary>
        /// Editor only bool for whether to display the list of sprites instead of expressions.
        /// </summary>
        [FormerlySerializedAs("ShowSprites")]
        [SerializeField] protected bool showSprites = false;
#endif

        /// <summary>
        /// List of different materials to be expressed by the character when using a quad or mesh.
        /// </summary>
        public List<Expression> Expressions = new();

        /// <summary>
        /// List of different sprites to be expressed by the character when using sprite renderers.
        /// </summary>
        public List<Unlit> Sprites = new();

        /// <summary>
        /// List of different Aliases the character can go by. (Alternate Names)
        /// </summary>
        public List<Alias> Aliases = new();

        /// <summary>
        /// The collection of different types of objects that inherit <see cref="ICharacterData"/>.
        /// </summary>
        [SelectType]
        [SerializeReference]
        public List<ICharacterData> datas = new();


        /// <summary>
        /// The last name of the character.
        /// </summary>
        public virtual string LastName { get => lastName; set => lastName = value; }

        /// <summary>
        /// The first name of the character.
        /// </summary>
        public virtual string FirstName { get => firstName; set => firstName = value; }

        /// <summary>
        /// This characters designated default sprite.
        /// </summary>
        public virtual Texture2D DefaultSprite { get => defaultSprite; set => defaultSprite = value; }

        /// <summary>
        /// The specific portrait used for this character when they are speaking during trial gameplay.
        /// </summary>
        public virtual Texture2D TrialPortrait { get => trialPortrait; set => trialPortrait = value; }

        /// <summary>
        /// The specific portrait used for this character when they are speaking during NSD gameplay.
        /// </summary>
        public virtual Texture2D NSDPortrait { get => nSDPortrait; set => nSDPortrait = value; }

        /// <summary>
        /// The Game Object of this character so that it can be spawned during gameplay.
        /// </summary>
        public virtual GameObject ActorPrefab { get => actorPrefab; set => actorPrefab = value; }

        /// <summary>
        /// The material specifically for rendering the black cut out behind the character in the Three D mode.
        /// </summary>
        public virtual Material BlackExpression { get => blackExpression; set => blackExpression = value; }

        /// <summary>
        /// The texture containing the characters name to be displayed to the UI during dialogue gameplay.
        /// </summary>
        public virtual Texture2D Nameplate { get => nameplate; set => nameplate = value; }

        /// <summary>
        /// The texture containing the characters name to be displayed to the UI during trial gameplay.
        /// </summary>
        public virtual Texture2D TrialNameplate { get => trialNameplate; set => trialNameplate = value; }

        /// <summary>
        /// The height offset applied to the trial camera when looking at this character during trial gameplay.
        /// </summary>
        public virtual float TrialHeight { get => trialHeight; set => trialHeight = value; }

        /// <summary>
        /// The trial index seat focus for the character during trial gameplay.
        /// </summary>
        public virtual int TrialPosition { get => trialPosition; set => trialPosition = value; }

        /// <summary>
        /// Data that when false this character is considered possible to interact with during free time.
        /// </summary>
        public virtual bool NotFTECharacter { get => notFTECharacter; set => notFTECharacter = value; }
#if UNITY_EDITOR
        /// <summary>
        /// Editor only material that's used to fill in unfilled expression slots.
        /// </summary>
        public virtual Material MissingMat { get => missingMat; set => missingMat = value; }

        /// <summary>
        /// Editor only sprite that's used to fill in unfilled sprites slots.
        /// </summary>
        public virtual Sprite MissingTex { get => missingTex; set => missingTex = value; }

        /// <summary>
        /// Editor only bool for whether to display the list of sprites instead of expressions.
        /// </summary>
        public virtual bool ShowSprites { get => showSprites; set => showSprites = value; }
#endif
        /// <inheritdoc/>
        public virtual List<ICharacterData> DynamicDatas => datas;

        /// <inheritdoc/>
        IEnumerable<object> IDynamicCollection.DynamicDatas => DynamicDatas;


        /// <summary>
        /// Updates the collection of different types of objects that inherit <see cref="ICharacterData"/>.
        /// </summary>
        /// <param name="datas">The new collection of different types of objects that inherit <see cref="ICharacterData"/>.</param>
        public virtual void SetCharacterDatas(List<ICharacterData> datas) => this.datas = datas;

        /// <summary>
        /// Updates the list of different materials to be expressed by the character when using a quad or mesh.
        /// </summary>
        /// <param name="Expressions">The new list of materials to be expressed by the character when using a quad or mesh.</param>
        public virtual void SetExpressions(List<Expression> Expressions) => this.Expressions = Expressions;

        /// <summary>
        /// Updates the list of different sprites to be expressed by the character when using sprite renderers.
        /// </summary>
        /// <param name="Sprites">The new list of sprites to be expressed by the character when using sprite renderers.</param>
        public virtual void SetSprites(List<Unlit> Sprites) => this.Sprites = Sprites;
    }
}
