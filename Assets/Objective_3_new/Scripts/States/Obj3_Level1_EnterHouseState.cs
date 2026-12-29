using Suburb;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace DesignPatterns.State
{
    public class Obj3_Level1_EnterHouseState : IState
    {
        private Obj3_Level1_PlayerController player;
        MonoBehaviour mono;
        private Camera fpsCamera;
        public GameObject AnimationCamera;
        AudioLibrary audioLibrary_S3;
        public GameObject NextStateBtn;
        public SimplePlayerController simplePlayerController;

        // pass in any parameters you need in the constructors
        public Obj3_Level1_EnterHouseState(Obj3_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            Debug.Log("Entering Obj3_Level1_EnterHouseState");
            mono = UnityEngine.Object.FindFirstObjectByType<Obj3_Level1_PlayerController>(FindObjectsInactive.Include);
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            AnimationCamera = FindFirstGameObject("AnimationCamera");
            fpsCamera.gameObject.SetActive(true);
            AnimationCamera.SetActive(false);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            NextStateBtn = FindFirstGameObject("NextStateBtn");
            NextStateBtn.SetActive(false);
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            simplePlayerController.enabled = true;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(true);
           Debug.Log("Android Controls On!");
#endif
            mono.StartCoroutine(playLetsStartVO());


        }
        IEnumerator playLetsStartVO()
        {
            yield return new WaitForSeconds(0.5f);
            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            var items = (from a in player.getAudioandTextDatas
                         where a.text_key == "Line4_Obj2_Storyboard"
                         select a).ToList();
            if (items.Count > 0)
            {
                audioClip = items[0].audiofile;
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);               
                Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
                subtitles.showSubtitle(items[0].text_value, waitTime);
            }
        }
        public void Update()
        {
            //Actions related to this state to be done here
            RaycastHit hit;
            if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.TransformDirection(Vector3.down), out hit, 2.3f))
            {
                if (hit.collider.gameObject.name == "FootPrint1"/*GetLevelTemplateDataScript.IntroColliderName*/)
                {
                    hit.collider.gameObject.SetActive(false);
                    Exit();

                }
            }
        }
        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj3_Level1_EnterHouseState");
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
           Debug.Log("Android Controls On!");
#endif
            player.playerStateMachine.Initialize(player.playerStateMachine.obj3_Level1_ToolAnimation1State);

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