//Original Author: KHeartz
//Trial Camera Animation Database Editor for DREditor
#if UNITY_EDITOR
using DREditor.Dialogues;
using DREditor.Editor.Utility;
using UnityEditor;
using UnityEngine;

namespace DREditor.Editor.Dialogues
{
    [CustomEditor(typeof(TrialCameraAnimDatabase))]
    public class TrialCameraAnimDatabaseEditor : UnityEditor.Editor
    {
        private TrialCameraAnimDatabase cdb;

        private void OnEnable() => cdb = target as TrialCameraAnimDatabase;

        public override void OnInspectorGUI()
        {
            CreateForm();
            EditorUtility.SetDirty(cdb);
        }
        private void CreateForm()
        {
            EditHeader();
            

            if (cdb.Animations == null)
            {
                return;
            }
            if (cdb.AnimationNames.Count != cdb.Animations.Count)
            {
                foreach (AnimationClip clip in cdb.Animations)
                {
                    cdb.AnimationNames.Add(clip.name);
                }
            }
            EditVFXs();
            EditAddButton();
        }
        private void EditHeader()
        {
            HandyFields.Label("Trial Camera Animation Database");

            EditorGUILayout.Space(30);

            using (new EditorGUILayout.HorizontalScope())
                DisplayAnimatorController();

            EditorGUILayout.Space(30);
        }

        protected virtual void DisplayAnimatorController()
        {
            HandyFields.Label("Trial Camera Animator Controller");

            cdb.Controller = HandyFields.UnityField(cdb.Controller, 200, 20);

            if (cdb.Controller != null && GUILayout.Button("Import Animation Clips") &&
                ConfirmResetClips())
            {
                ClearAll();

                foreach (var clip in cdb.Controller.animationClips)
                    Add(clip);
            }
        }

        protected virtual bool ConfirmResetClips() =>
            cdb.Animations.Count == 0 ||
            EditorUtility.DisplayDialog("Reset Database", 
                "ALERT: \nThis will reset bindings and can potentially mess up currently assigned camera animations on ALL trial dialogues, " +
                "\nare you sure?", 
                "Confirm", "Cancel");

        private void EditAddButton()
        {
            if (GUILayout.Button("Add New Camera Animation"))
            {
                Add();
            }
        }
        private void EditVFXs()
        {
            for (int i = 0; i < cdb.Animations.Count; i++)
            {
                var camAnim = cdb.Animations[i];
                if (camAnim == null && cdb.AnimationNames[i] == "")
                {
                    continue;
                }
                using (new EditorGUILayout.HorizontalScope("Box"))
                {
                    EditAnim(camAnim, i);
                    GUILayout.FlexibleSpace();
                }
            }
        }
        private void EditAnim(AnimationClip camAnim, int idx)
        {
            GUIStyle expr = new();

            EditorGUILayout.LabelField(GUIContent.none, expr, GUILayout.Width(100), GUILayout.Height(25));

            using (new EditorGUILayout.HorizontalScope("Box"))
            {
                cdb.Animations[idx] = HandyFields.UnityField(camAnim, 170, 20);

                if (cdb.Animations[idx] != null)
                {
                    cdb.AnimationNames[idx] = cdb.Animations[idx].name;
                }


                if (GUILayout.Button("Remove", GUILayout.Width(100)))
                {
                    cdb.Animations.Remove(camAnim);

                    cdb.AnimationNames.Remove(cdb.AnimationNames[idx]);
                }
            }
        }

        private void ClearAll()
        {
            cdb.Animations.Clear();

            cdb.AnimationNames.Clear();
        }

        private void Add(AnimationClip clip = null)
        {
            clip = clip == null ? new() : clip;

            cdb.Animations.Add(clip);

            cdb.AnimationNames.Add("");
        }


    }
}
#endif