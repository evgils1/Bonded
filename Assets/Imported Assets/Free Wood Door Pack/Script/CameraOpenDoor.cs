using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CameraDoorScript
{
    public class CameraOpenDoor : MonoBehaviour
    {
        public GameObject text;

        private bool playerDetection;
        public GameObject target;
        public Quaternion openRotation;
        public Quaternion closeRotation;

        private bool open;
        public AudioSource openSound;
        public AudioSource closeSound;
        //public DoorScript DoorScript;


        // Use this for initialization
        void Start()
        {
            text.SetActive(false);
        }

        private void Update()
        {
            if (playerDetection)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    text.SetActive(false);
                    if (open ==  false)
                    {
                        OpenDoor();
                    }
                    else
                    {
                        CloseDoor();
                    }
                }

            }
        }

        public void OpenDoor()
        {
            open = true;
            target.transform.rotation = openRotation;
            openSound.Play();
        }
        public void CloseDoor()
        {
            open = false;
            target.transform.rotation = closeRotation;
            Debug.Log(target.transform.rotation);
            closeSound.Play();
        }
        private void OnTriggerEnter(Collider other)
        {
            if (other.name == "Player")
            {
                playerDetection = true;
                text.SetActive(true);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.name == "Player")
            {
                playerDetection = false;
                text.SetActive(false);
            }
        }
    }
}
