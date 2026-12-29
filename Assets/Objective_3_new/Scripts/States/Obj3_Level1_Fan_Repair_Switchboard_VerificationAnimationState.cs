using Suburb;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

namespace DesignPatterns.State
{
    public class Obj3_Level1_Fan_Repair_Switchboard_VerificationAnimationState : IState
    {
        private Obj3_Level1_PlayerController player;
        MonoBehaviour mono;
        AudioLibrary audioLibrary_S3;

        // pass in any parameters you need in the constructors
        public Obj3_Level1_Fan_Repair_Switchboard_VerificationAnimationState(Obj3_Level1_PlayerController player)
        {
            this.player = player;
        }
        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_Fan_Repair_Animation1State");
            FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = true;
            mono = UnityEngine.Object.FindFirstObjectByType<Obj3_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            mono.StartCoroutine(stateProcess());
        }
        IEnumerator stateProcess()
        {            
            mono.StartCoroutine(playAnimation(player.AnimationName));
            mono.StartCoroutine(playVoiceOvers(player.AnimationName));
            yield return new WaitForSeconds(2f);
        }
        IEnumerator playAnimation(string AnimationName)
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitTime = 0f;
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == AnimationName)
                {
                    waitTime = clip.length;
                }
            }
            animator.SetBool(AnimationName, true);

            yield return new WaitForSeconds(waitTime);
            animator.SetBool(AnimationName, false);
            Exit();
        }
        IEnumerator playVoiceOvers(string AnimationName)
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (AnimationName == "Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation1")
            {
                //////CONDITION1
                yield return new WaitForSeconds(0.8f);
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Turn on the fan and observe its operation")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Turn on the fan and observe its operation:", waitTime);
                yield return new WaitForSeconds(waitTime);
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Listen for unusual noise or vibration")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Listen for unusual noise or vibration.", waitTime);
                yield return new WaitForSeconds(waitTime);
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Check if the fan wobbles excessively")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Check if the fan wobbles excessively.", waitTime);
                yield return new WaitForSeconds(waitTime);
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "There is no such issue right now. The fan is working fine")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("There is no such issue right now. The fan is working fine.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (AnimationName == "Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation2")
            {
                //////CONDITION2
                yield return new WaitForSeconds(2.5f);
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "With the power disconnected, let's confirm that no electricity is flowing.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("With the power disconnected, let's confirm that no electricity is flowing.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (AnimationName == "Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation3")
            {
                //////CONDITION3
                yield return new WaitForSeconds(2.5f);
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "We can see that the fan is making an unusual noise while rotating")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("We can see that the fan is making an unusual noise while rotating.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (AnimationName == "Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation4")
            {
                //////CONDITION4
                yield return new WaitForSeconds(2.5f);
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "We can see that the fan rotates slowly despite at a higher speed.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("We can see that the fan rotates slowly despite at a higher speed.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (AnimationName == "Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation5")
            {
                //////CONDITION5
                yield return new WaitForSeconds(2.5f);
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "We can see that the fan is making an unusual noise and rotating slowly despite at a higher speed.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("We can see that the fan is making an unusual noise and rotating slowly despite at a higher speed.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (AnimationName == "Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation6")
            {
                //////CONDITION6
                yield return new WaitForSeconds(0.8f);
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Turn on the fan and adjust the regulator to various levels. Observe its operation")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Turn on the fan and adjust the regulator to various levels. Observe its operation:", waitTime);
                yield return new WaitForSeconds(waitTime);
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Listen for unusual noise or vibration")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Listen for unusual noise or vibration.", waitTime);
                yield return new WaitForSeconds(waitTime);
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Check if the fan wobbles excessively")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Check if the fan wobbles excessively.", waitTime);
                yield return new WaitForSeconds(waitTime);
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "There is no such issue right now. The fan is working fine")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("There is no such issue right now. The fan is working fine.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (AnimationName == "Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation8")
            {
                //////CONDITION8
                yield return new WaitForSeconds(3.5f);
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "We can see that the fan continues to rotate slowly despite increasing the regulator to higher speeds.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("We can see that the fan continues to rotate slowly despite increasing the regulator to higher speeds.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (AnimationName == "Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation9")
            {
                //////CONDITION9
                yield return new WaitForSeconds(3.5f);
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "We can see that the fan is making an unusual noise and rotating slowly despite increasing the regulator to higher speeds.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("We can see that the fan is making an unusual noise and rotating slowly despite increasing the regulator to higher speeds.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
        }
        public void Update()
        {

        }

        public void Exit()
        {
            Debug.LogWarning("Exiting Obj3_Level1_Fan_Repair_Animation1State");
            player.playerStateMachine.Initialize(player.playerStateMachine.obj3_Level1_SafetyToolAnimation1State);
        }
        private GameObject FindFirstGameObject(string name)
        {
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            foreach (Transform t in transforms)
            {
                if (t.name == name)
                {
                    return t.gameObject;
                }
            }

            return null;
        }
    }
}