//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.Characters;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    /// <summary>
    /// 
    /// </summary>
    [System.Serializable]
    public abstract class LineBase
    {
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("Speaker")]
        [SerializeField] protected Character speaker;

        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("SpeakerNumber")]
        [SerializeField] protected int speakerNumber = -1;

        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("Expression")]
        [SerializeField] protected Expression expression;

        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("ExpressionNumber")]
        [SerializeField] protected int expressionNumber;


        /// <summary>
        /// 
        /// </summary>
        public virtual Character Speaker { get => speaker; set => speaker = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual int SpeakerNumber { get => speakerNumber; set => speakerNumber = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual Expression Expression { get => expression; set => expression = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual int ExpressionNumber { get => expressionNumber; set => expressionNumber = value; }


        protected LineBase() { }

        protected LineBase(Character speaker, int speakerNumber)
        {
            this.speaker = speaker;

            this.speakerNumber = speakerNumber;
        }

        protected LineBase(Character speaker, int speakerNumber, Expression expression, int expressionNumber) :
            this(speaker, speakerNumber)
        {
            this.expression = expression;

            this.expressionNumber = expressionNumber;
        }
    }
}