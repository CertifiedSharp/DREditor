//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using System.Collections;
using UnityEngine;

namespace DREditor.Cameras
{
    public class InitializePosition : MonoBehaviour
    {
        public TransformWithEvent TransformWithEvent;
        public Transform Camera;

        void Start()
        {
            StartCoroutine(WaitAFrameBeforeMoving());
        }

        IEnumerator WaitAFrameBeforeMoving()
        {
            yield return new WaitForSeconds(0.2f);
            MovePlayer();
        }

        public void MovePlayer()
        {
            transform.position = TransformWithEvent.Value.Pos;

            transform.eulerAngles = new Vector3(transform.eulerAngles.x, TransformWithEvent.Value.Rot.eulerAngles.y, transform.eulerAngles.z);

            Camera.rotation = TransformWithEvent.Value.Rot;
        }
    }
}