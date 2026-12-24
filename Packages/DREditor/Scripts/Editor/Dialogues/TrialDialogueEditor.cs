//Original Author: SeleniumSoul
//Completely Reworked Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
#if UNITY_EDITOR
using DREditor.Cameras;
using DREditor.Characters;
using DREditor.Dialogues;
using DREditor.Editor.Utility;
using DREditor.EventObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;

namespace DREditor.Editor.Dialogues
{
    using Debug = UnityEngine.Debug;
    [CustomEditor(typeof(TrialDialogue))]
    public class TrialDialogueEditor : DialogueEditorBase<TrialLine>
    {
        protected readonly TCOEditor tcoEditor = new();

        protected readonly TrialDialogueDebugToolEditor<TrialLine> debugTool = new();

        protected readonly TrialLineEditor<TrialLine> lineEditor = new();

        //protected readonly EndEventEditor<TrialLine> endEventEditor = new();


        protected override LineEditorBase LineEditor { get => lineEditor; }

        protected override DialogueDebugToolEditorBase DebugTool { get => debugTool; }


		public virtual void OnEnable()
        {
            SetDialogue(target as TrialDialogue);

            lineEditor.Initialize((TrialDialogue)dia, serializedObject, this);
        }

        protected override void EditPanels()
        {
            base.EditPanels();

            if (LineEditor.TestLine == -1 && dia is ITrialSequenceSkippable trialDialogue)
                trialDialogue.Skip = HandyFields.IntField("Skip:", trialDialogue.Skip, 20);
        }

        //protected override void DisplayFooter()
        //{
        //    endEventEditor.DisplayEndEvents((TrialDialogue)dia);

        //    base.DisplayFooter();

        //    endEventEditor.DisplayEndEventsButtons();

        //    GUILayout.Space(30);
        //}
    }
    [Serializable]
    public class TrialLineEditor<T> : LineEditor<T> where T : TrialLine, new()
    {
        protected readonly float DropdownArrowPadding = 25f;

        protected DRTrialCamera cam;

        protected TrialCameraAnimDatabase cameraAnimDatabase;

        protected readonly TCOEditor tcoEditor = new();

        protected readonly bool displayText = true;

        public TrialLineEditor() { }

        public TrialLineEditor(bool displayText) => this.displayText = displayText;

        protected override void DisplayLowerLine()
        {
            CustomLayoutUtility.DisplayHorizontal(AnimButton, EditCamAnim);

            EditTCO();

            base.DisplayLowerLine();
        }

        protected void EditCamAnim()
        {
            if (cameraAnimDatabase == null && !DatabaseUtility
                .InitializeDatabase(cameraAnimDatabase, out cameraAnimDatabase))
                return;

            HandyFields.Label("Cam:");

            string[] animNames = cameraAnimDatabase.AnimationNames.ToArray();

            Lines[i].CamAnimIdx = EditorGUILayout.IntPopup(Lines[i].CamAnimIdx,
                animNames, ContainerUtil.Iota(cameraAnimDatabase.Animations.Count),
                HandyFields.CalculateWidthOption(animNames[Lines[i].CamAnimIdx], DropdownArrowPadding));
        }

        protected virtual void AnimButton()
        {
            if (GUILayout.Button("Anim", GUILayout.Width(50)))
            {
                if (!cam)
                    cam = UnityEngine.Object.FindAnyObjectByType<DRTrialCamera>();
                if (cam != null)
                {
                    TestCameraAnim(Lines[i], false);
                }
                else
                    Debug.Log("Unsuccessful");
            }
        }

        protected void TestCameraAnim(TrialLine line, bool gameTest)
        {
            if (!Application.isPlaying)
            {
                EditorUtility.DisplayDialog("Must be in Play Mode",
                    "You must be in play mode with a DRTrialCamera to test lines!", "Ok");
                return;
            }
            if (gameTest)
            {
                //cam.InvokeTestLine(line);
                DialogueCore.InvokeDebugLine(dia, line);
            }
            else
            {
                if (line.TCOData == null && line.Speaker.TrialPosition < 16)
                    cam.SeatFocus = line.Speaker.TrialPosition;

                if (line.TCOData != null)
                    cam.ApplyOverrides(line.TCOData.Height, line.TCOData.Distance, line.TCOData.SeatFocus, line.DontPan);

                cam.TriggerAnimation(cameraAnimDatabase.AnimationNames[line.CamAnimIdx]);
            }
        }

        
        protected virtual void EditTCO()
        {
            if (Lines[i] is not ITrialLine cameraLine)
                return;

            using (new EditorGUILayout.VerticalScope())
            {
                if (cameraLine.TCOData != null)
                    tcoEditor.EditTCO(propLines.GetArrayElementAtIndex(i).FindPropertyRelative("tcoData"), cameraLine.TCOData);
                else if (cameraLine.TCOData == null && HandyFields.Button("Add Camera Override"))
                {
                    float seatFocus = Lines[i].Speaker != null ? Lines[i].Speaker.TrialPosition : 0;

                    float height = Lines[i].Speaker != null ? Lines[i].Speaker.TrialHeight : 0;

                    float distance = 8.11f;

                    cameraLine.TCOData = new TCO(seatFocus, height, distance);
                }
            }
        }

        protected override bool SkipDisplayingText() => base.SkipDisplayingText() && !displayText;
    }

    [Serializable]
    public class TrialDialogueDebugToolEditor<T> : DialogueDebugToolEditor<T> where T : TrialLine, new()
	{
        protected readonly TCOEditor tcoEditor = new();
        protected TrialCameraAnimDatabase cameraAnimDatabase;

        public override bool DebugMode(DialogueCore dia) //*
        {
            base.DebugMode(dia);

            if (GUILayout.Button("Randomize Camera Anims"))
                CheckRandomizeCamAnim();

            DebugApplyTCOToChar();

            return exitDebugMode;
        }



        #region Apply TCO to all lines with this character
        protected bool applytcoDebug = false;
        protected TCO coDebug;
        protected Character debugSpeaker = null;
        protected int SpeakerNumber = 0;
        protected SerializedObject serializedObject;
        protected CharacterDatabase speakers = null;
        protected virtual void DebugApplyTCOToChar()
        {
            if (!applytcoDebug && GUILayout.Button("Apply TCO to All of a Character", GUILayout.Width(200)))
                applytcoDebug = true;

            if (!applytcoDebug)
                return;

            if (GUILayout.Button("Exit", GUILayout.MaxWidth(50)))
                applytcoDebug = false;

            if (!DatabaseUtility.InitializeDatabase(speakers, out speakers))
                return;

            DisplayDebugTCO();

            if (GUILayout.Button("Apply", GUILayout.MaxWidth(50)))
                DebugSetTCOToChar();
        }

        protected virtual void DisplayDebugTCO()
        {
            var prependedArray = ContainerUtil.PrependedList(speakers.GetNames(), "<No Character>");

            SpeakerNumber = EditorGUILayout.IntPopup(
                SpeakerNumber, prependedArray, ContainerUtil.Iota(prependedArray.Length, -1), GUILayout.Width(130));

            debugSpeaker = SpeakerNumber == -1 ? null : speakers.Characters[SpeakerNumber];

            serializedObject ??= new(dia);

            coDebug ??= new TCO();

            if (dia.GetLines<LineBase>()[0] is not ITrialLine cameraLine)
                return;

            if (cameraLine.TCOData != null)
                tcoEditor.EditTCO(serializedObject.FindProperty("lines").GetArrayElementAtIndex(0).FindPropertyRelative("tcoData"), cameraLine.TCOData);
            else if (HandyFields.Button("Add Camera Override"))
            {
                float seatFocus = debugSpeaker != null ? debugSpeaker.TrialPosition : 0;

                float height = debugSpeaker != null ? debugSpeaker.TrialHeight : 0;

                float distance = 8.11f;

                cameraLine.TCOData = new TCO(seatFocus, height, distance);
            }
        }

        protected virtual void DebugSetTCOToChar()
        {
            foreach (TrialLine l in dia.GetLines<T>())
                if (l.Speaker == debugSpeaker)
                    l.TCOData = coDebug;

            ExitDebugMode();
        }
        #endregion

        protected virtual void CheckRandomizeCamAnim()
        {
            if (cameraAnimDatabase == null && !DatabaseUtility
                .InitializeDatabase(cameraAnimDatabase, out cameraAnimDatabase))
                return;

            if (EditorUtility.DisplayDialog("Randomize Cam Anims?",
                        "WARNING!: This will overwrite ALL Camera Animations on every line in the asset! " +
                        "Are you sure you want to continue?", "Yes", "No"))
            {
                RandomizeCamAnims();

                ExitDebugMode();
            }

        }

        protected virtual void RandomizeCamAnims()
        {
            for (int i = 0; i < dia.LineCount; i++)
                dia.GetLines<T>()[i].CamAnimIdx = UnityEngine.Random.Range(0, cameraAnimDatabase.Animations.Count);
        }
    }

    #region Trial Camera Overrides
    [System.Serializable]
    public class TCOEditor
    {
        TCODatabase presetbase;

        int presetNum = 0;

        string presetName;

        protected ITCOData o;

        protected readonly InterfaceEditor<ITCOData> TCOInterfaceEditor = new();

        public void EditTCO(SerializedProperty tcoProp,  ITCOData o)
        {
            this.o = o;

            using (new EditorGUILayout.HorizontalScope())
            {
                TCOInterfaceEditor.DisplayInterfaceInstance(tcoProp);

                DisplayTCOPresets(tcoProp);

                if (GUILayout.Button("X", GUILayout.Width(20)))
                    tcoProp.managedReferenceValue = null;
            }
        }



        protected virtual void DisplayTCOPresets(SerializedProperty tcoProp)
        {
            using (new GUILayout.VerticalScope("Box"))
            {
                using (new GUILayout.HorizontalScope())
                {
                    GUILayout.Label("Preset Base:", GUILayout.MaxWidth(100));

                    presetbase = HandyFields.UnityField(presetbase, 170, 20);
                }

                if (presetbase == null)
                    return;

                if (presetbase.Presets.Count != 0)
                {
                    presetNum = EditorGUILayout.IntPopup(presetNum,
                        presetbase.Presets.Select(preset => preset.PresetName).ToArray(),
                        presetbase.Presets.GetInts());

                    if (GUILayout.Button("Apply") && presetbase.Presets[presetNum].Preset is TCO validPreset)
                        tcoProp.managedReferenceValue = validPreset;
                }

                using (new GUILayout.HorizontalScope())
                {
                    GUILayout.Label("New Preset Name:", GUILayout.MaxWidth(125));

                    presetName = EditorGUILayout.TextField(presetName);
                }

                if (GUILayout.Button("Create New Preset", GUILayout.MaxWidth(150)))
                    presetbase.Presets.Add(new TCOPreset(presetName, o));
            }
        }


    }
    
    #endregion
}
#endif