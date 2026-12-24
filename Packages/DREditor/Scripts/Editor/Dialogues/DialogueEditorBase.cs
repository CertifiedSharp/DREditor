//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
#if UNITY_EDITOR
using DREditor.Characters;
using DREditor.Dialogues;
using DREditor.Editor.Utility;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DREditor.Editor.Dialogues
{
    public abstract class DialogueEditorBase<T> : UnityEditor.Editor, INestedEditorCacheable where T : new()
    {
        /// <summary>
        /// 
        /// </summary>
        protected bool debugMode;

        /// <summary>
        /// 
        /// </summary>
        protected DialogueBase<T> dia;

        /// <summary>
        /// 
        /// </summary>
        protected CharacterDatabase speakers;

        /// <summary>
        ///
        /// </summary>
        protected Dictionary<object, bool> visibilityCaches = new();

        /// <summary>
        ///
        /// </summary>
        protected Dictionary<object, int> indexCaches = new();

        /// <summary>
        ///
        /// </summary>
        protected List<object> dataCaches = new();


        /// <summary>
        /// 
        /// </summary>
        protected abstract LineEditorBase LineEditor { get; }

        /// <summary>
        /// 
        /// </summary>
        protected abstract DialogueDebugToolEditorBase DebugTool { get; }


        /// <inheritdoc/>
        public virtual Dictionary<object, bool> VisibilityCaches => visibilityCaches;

        /// <inheritdoc/>
        public virtual Dictionary<object, int> IndexCaches => indexCaches;


        /// <inheritdoc/>
        public virtual void AddData(object obj) => dataCaches.Add(obj);

        /// <inheritdoc/>
        public virtual bool TryGetData<T2>(out T2 data)
        {
            data = dataCaches.OfType<T2>().FirstOrDefault();

            return data != null;
        }


        protected virtual void SetDialogue(DialogueBase<T> dia) => this.dia = dia;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            CreateForm();

            EditorUtility.SetDirty(dia);

            serializedObject.ApplyModifiedProperties();
        }

        protected virtual void CreateForm()
        {
            if (!DatabasesAreValid() || DisplayDebugTool())
                return;

            DisplayDialogueOptions();

            SetWordWrappingColor();

            EditPanels();

            EditFooter();
        }

        protected virtual bool DatabasesAreValid() =>
            DatabaseUtility.InitializeDatabase(speakers, out speakers) && speakers.IsValid();

        protected virtual bool DisplayDebugTool()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                debugMode = HandyFields.Option("Debug Mode: ", debugMode);

                EditorGUILayout.LabelField(dia.name, EditorStyles.boldLabel);
            }

            if (debugMode && DebugTool.DebugMode(dia))
                debugMode = false;

            return debugMode;
        }

        protected virtual void SetWordWrappingColor()
        {
            EditorStyles.textArea.wordWrap = true;

            EditorStyles.textField.wordWrap = true;

            GUI.backgroundColor = Color.white;
        }



        protected virtual void DisplayDialogueOptions()
        {
            if (dia is IInstantAbleDialogue instantableDialogue)
                using (new EditorGUILayout.HorizontalScope())
                    instantableDialogue.IsInstant = HandyFields.Option("Is Instant: ", instantableDialogue.IsInstant);
        }

        protected virtual void EditPanels()
        {
            LineEditor.EditTestLine(dia.LineCount);

            if (dia.Lines == null)
                return;

            if (LineEditor.TestLine != -1)
                EditLine(LineEditor.TestLine);
            else
                for (int i = 0; i < dia.LineCount; i++)
                    EditLine(i);
        }

        protected virtual void EditLine(int i) => LineEditor.EditLine(i);

        protected virtual void EditFooter()
        {
            if (LineEditor.TestLine == -1)
                DisplayFooter();

            LineEditor.DrawHoverSprite();
        }

        protected virtual void DisplayFooter()
        {
            NewLineButton();

            DisplayEndEvents();
        }

        protected virtual void NewLineButton()
        {
            using (new EditorGUILayout.HorizontalScope())
                if (GUILayout.Button("New " + ObjectNames.NicifyVariableName(typeof(T).Name), GUILayout.Width(100)))
                    dia.Lines.Add(new T());
        }

        protected readonly InterfacesEditor<IEndEvent> EndEventEditor = new();

        protected bool showEndEvents = true;

        protected int endEventIndex;


        protected virtual void DisplayEndEvents()
        {
            GUILayout.Space(30);

            if (dia.LineCount == 0)
                return;

            EndEventEditor.Initialize(this, dia.EndEvents, showEndEvents, endEventIndex);

            SerializedProperty endEventProperty = serializedObject.FindProperty("endEvents");

            EndEventEditor.DisplayInterfaceInstances(endEventProperty, this, endEventProperty, EndEventEditor);

            showEndEvents = EndEventEditor.showDiaEvents;

            endEventIndex = EndEventEditor.currentlyPickedIndex;

            GUILayout.Space(30);
        }
    }
}
#endif