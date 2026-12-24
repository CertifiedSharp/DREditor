//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.Characters;
using DREditor.Dialogues.Events;
using DREditor.EventObjects;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    /// <summary>
    /// 
    /// </summary>
    [System.Serializable]
    public class Line : LineBase, IDialogueEventCollection
    {
        /// <summary>
        /// 
        /// </summary>
        [TextArea]
        [FormerlySerializedAs("Text")]
        [SerializeField] protected string text;
#if FMOD_UNITY
        /// <summary>
        /// 
        /// </summary>
        [FMODUnity.EventRef]
        [FormerlySerializedAs("Music")]
        [SerializeField] protected string music;

        /// <summary>
        /// 
        /// </summary>
        [FMODUnity.EventRef]
        [FormerlySerializedAs("VoiceSFX")]
        [SerializeField] protected string voiceSFX;

        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("SFX")]
        [FormerlySerializedAs("SFXs")]
        [FMODUnity.EventRef] 
        [SerializeField] protected List<string> sfxs = new();

        /// <summary>
        /// 
        /// </summary>
        [FMODUnity.EventRef]
        [FormerlySerializedAs("EnvSFX")]
        [SerializeField] protected string envSFX;
#else
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("Music")]
        [SerializeField] protected AudioClip music;

        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("VoiceSFX")]
        [SerializeField] protected AudioClip voiceSFX;
        
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("SFX")]
        [FormerlySerializedAs("SFXs")]
        [SerializeField] protected List<AudioClip> sfxs = new();

        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("EnvSFX")]
        [SerializeField] protected AudioClip envSFX;
#endif
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("Events")]
        [SerializeField] protected List<SceneEvent> events = new();

        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("TimeToNextLine")]
        [SerializeField] protected float timeToNextLine;
        
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("AutomaticLine")]
        [SerializeField] protected bool automaticLine;
        
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("AliasNumber")]
        [SerializeField] protected int aliasNumber;

        /// <summary>
        /// 
        /// </summary>
        [SerializeReference] protected List<IDialogueEvent> DiaEvents = new();

        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("MusicChange")]
        [SerializeField] protected bool musicChange;
        
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("ShowOptions")]
        [SerializeField] protected bool showOptions; // For toggling list of Visual effects below
        
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("DontPan")]
        [SerializeField] protected bool dontPan; // Don't change focus
        
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("StopEnv")]
        [SerializeField] protected bool stopEnv;
        
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("StopSFX")]
        [SerializeField] protected bool stopSFX;
       
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("PanToChar")]
        [SerializeField] protected bool panToChar;
        
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("CharToPanNum")]
        [SerializeField] protected int charToPanNum;
        
        /// <summary>
        /// 
        /// </summary>
        [FormerlySerializedAs("CharToPan")]
        [SerializeField] protected Character charToPan;
#if UNITY_EDITOR
        /// <summary>
        /// 
        /// </summary>
        [SerializeField] protected bool showDiaEvents;
#endif

        /// <summary>
        /// 
        /// </summary>
        public virtual string Text { get => text; set => text = value; }
#if FMOD_UNITY
        /// <summary>
        /// 
        /// </summary>
        public virtual string Music { get => music; set => music = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual string VoiceSFX { get => voiceSFX; set => voiceSFX = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual List<string> SFXs => sfxs;

        /// <summary>
        /// 
        /// </summary>
        public virtual string EnvSFX { get => envSFX; set => envSFX = value; }
#else
        /// <summary>
        /// 
        /// </summary>
        public virtual AudioClip Music { get => music; set => music = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual AudioClip VoiceSFX { get => voiceSFX; set => voiceSFX = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual List<AudioClip> SFXs => sfxs;

        /// <summary>
        /// 
        /// </summary>
        public virtual AudioClip EnvSFX { get => envSFX; set => envSFX = value; }
#endif
        /// <summary>
        /// 
        /// </summary>
        public virtual List<SceneEvent> Events => events;

        /// <summary>
        /// 
        /// </summary>
        public virtual float TimeToNextLine { get => timeToNextLine; set => timeToNextLine = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool AutomaticLine { get => automaticLine; set => automaticLine = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual int AliasNumber { get => aliasNumber; set => aliasNumber = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual List<IDialogueEvent> DialogueEvents => DiaEvents;

        /// <summary>
        /// 
        /// </summary>
        public virtual bool MusicChange { get => musicChange; set => musicChange = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool ShowOptions { get => showOptions; set => showOptions = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool DontPan { get => dontPan; set => dontPan = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool StopEnv { get => stopEnv; set => stopEnv = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool StopSFX { get => stopSFX; set => stopSFX = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool PanToChar { get => panToChar; set => panToChar = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual int CharToPanNum { get => charToPanNum; set => charToPanNum = value; }

        /// <summary>
        /// 
        /// </summary>
        public virtual Character CharToPan { get => charToPan; set => charToPan = value; }
#if UNITY_EDITOR
        /// <summary>
        /// 
        /// </summary>
        public virtual bool ShowDiaEvents { get => showDiaEvents; set => showDiaEvents = value; }
#endif

        public Line() { }

        public Line(Character Speaker, int SpeakerNumber) : base(Speaker, SpeakerNumber) { }
        
        public Line(string text) => this.text = text;

        public Line(Character Speaker, int SpeakerNumber, string Text) : base(Speaker, SpeakerNumber) => this.Text = Text;

        public Line(Character Speaker, int SpeakerNumber, Expression Expression, int ExpressionNumber) :
            base(Speaker, SpeakerNumber, Expression, ExpressionNumber) { }

        public Line(Character Speaker, int SpeakerNumber, Expression Expression, int ExpressionNumber, string text) :
            this(Speaker, SpeakerNumber, Expression, ExpressionNumber) => this.text = text;


        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public virtual bool ContainsEventType<T>() => DiaEvents.OfType<T>().Any();
#if FMOD_UNITY
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Music"></param>
        public virtual void SetMusic(string Music)
        {
            if (!string.IsNullOrEmpty(Music))
                MusicChange = true;

            this.Music = Music;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="VoiceSFX"></param>
        public virtual void SetVoice(string VoiceSFX) => this.VoiceSFX = VoiceSFX;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="EnvSFX"></param>
        public virtual void SetEnv(string EnvSFX) => this.EnvSFX = EnvSFX;
#else
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Music"></param>
        public virtual void SetMusic(AudioClip Music)
        {
            if (Music != null)
                MusicChange = true;

            this.Music = Music;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="VoiceSFX"></param>
        public virtual void SetVoice(AudioClip VoiceSFX) => this.VoiceSFX = VoiceSFX;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="EnvSFX"></param>
        public virtual void SetEnv(AudioClip EnvSFX) => this.EnvSFX = EnvSFX;
#endif
    }
}