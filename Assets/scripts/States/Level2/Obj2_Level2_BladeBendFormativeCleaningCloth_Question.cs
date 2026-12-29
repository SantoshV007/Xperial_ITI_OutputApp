using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;


namespace DesignPatterns.State
{
    public class Obj2_Level2_BladeBendFormativeCleaningCloth_Question : IState
    {
        private Obj2_Level2_PlayerController player;
        MonoBehaviour mono;
        public Button RepairDoneButton;
        public Button HandButton;
        public GameObject RepairDonePopup;

        public GameObject CleaningClothMainToolBox;
        public GameObject RulerMainToolBox;
        AudioLibrary audioLibrary_S3;
        public bool isInteractionRunning = false;
        public GameObject ClothLable;
        public Camera animationCamera;

        public GameObject toolDropArea;

        /// <summary>
        /// Constructor: Initializes the state with the player controller reference.
        /// </summary>
        public Obj2_Level2_BladeBendFormativeCleaningCloth_Question(Obj2_Level2_PlayerController player)
        {
            this.player = player;
        }
        /// <summary>
        /// Called when entering this state. Sets up UI, event listeners, and starts the intro animation.
        /// </summary>
        public void Enter()
        {
            player.checkRulermeasure = false;
            player.Rulermeasure = false;
            player.isbentbladeState = false;
            FindCustom findCustom = new FindCustom();
            FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = true;
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera").GetComponent<Camera>();
            toolDropArea = findCustom.findFirstGameObjectFromActiveScene("FullDropAreaForCloth");
            RepairDoneButton = findCustom.findFirstGameObjectFromActiveScene("RepairDoneButton").GetComponent<Button>();

            RepairDoneButton.onClick.RemoveAllListeners();

            RepairDonePopup = findCustom.findFirstGameObjectFromActiveScene("RepairDonePopup");
            RepairDonePopup.transform.GetChild(0).GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
            RepairDonePopup.transform.GetChild(0).GetChild(2).GetComponent<Button>().onClick.AddListener(RepairDoneYesBtn);
            ClothLable = findCustom.findFirstGameObjectFromActiveScene("ToolBox_Main").transform.GetChild(0).GetChild(2).GetChild(1).gameObject;
            // findCustom.findFirstGameObjectFromActiveScene("fAN bENT").transform.eulerAngles = new Vector3(0f,180f,0f);

            Debug.Log("Entering Obj2_Level2_BladeBendFormativeCleaningCloth_Question");
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level2_PlayerController>(FindObjectsInactive.Include);

            CleaningClothMainToolBox = findCustom.findFirstGameObjectFromActiveScene("Cleaning Cloth Main ToolBox");
            CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = false;
            CleaningClothMainToolBox.transform.localScale = Vector3.one * 0.4f;

            RulerMainToolBox = findCustom.findFirstGameObjectFromActiveScene("Ruler Main ToolBox");
            RulerMainToolBox.GetComponent<BoxCollider>().enabled = false;

            isInteractionRunning = false;
            HandButton = findCustom.findFirstGameObjectFromActiveScene("HandButton").GetComponent<Button>();
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            HandButton.onClick.RemoveAllListeners();

            HandButton.onClick.AddListener(ClickHandBtn);
            RepairDoneButton.onClick.AddListener(RepairDoneBtn);
            RulerMainToolBox.GetComponent<BoxCollider>().enabled = true;

            mono.StartCoroutine(playAnimation());
        }
        /// <summary>
        /// Handler for the "Repair Done" button. Plays sound and shows the popup.
        /// </summary>
        public void RepairDoneBtn()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            RepairDonePopup.SetActive(true);
        }

        /// <summary>
        /// Handler for confirming repair completion. Updates UI, stores score, and transitions to next state.
        /// </summary>
        public void RepairDoneYesBtn()
        {
            CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = false;
            CleaningClothMainToolBox.transform.localScale = Vector3.one * 0.3f;
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            RepairDonePopup.SetActive(false);
            StoreScore();
            player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeFanSwitchBoard_Question);
        }
        /// <summary>
        /// Handler for the "Hand" button. Disables cloth interaction and transitions to the blade fix state.
        /// </summary>
        public void ClickHandBtn()
        {
            CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = false;
            CleaningClothMainToolBox.transform.localScale = Vector3.one * 0.3f;
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFix_Question);
        }
        /// <summary>
        /// Coroutine that animates the cleaning cloth and fades out dirt sprites on the fan blades.
        /// </summary>
        IEnumerator cleaningAnimation()
        {
            ClothLable.SetActive(false);
            FindCustom findCustom = new FindCustom();
            AudioSource soundEffectSource = findCustom.findFirstGameObjectFromActiveScene("CleanClothSoundEffectSource").GetComponent<AudioSource>();
           
            GameObject clothMain = findCustom.findFirstGameObjectFromActiveScene("Cleaning Cloth Main ToolBox");
            GameObject clothInstance = GameObject.Instantiate(clothMain);
            GameObject blade1Point1 = findCustom.findFirstGameObjectFromActiveScene("Blade1 Cleaning Cloth AnimationPoint1");
            GameObject blade1Point2 = findCustom.findFirstGameObjectFromActiveScene("Blade1 Cleaning Cloth AnimationPoint2");
            GameObject blade1Point3 = findCustom.findFirstGameObjectFromActiveScene("Blade1 Cleaning Cloth AnimationPoint3");
            GameObject blade1Point4 = findCustom.findFirstGameObjectFromActiveScene("Blade1 Cleaning Cloth AnimationPoint4");
            GameObject blade2Point1 = findCustom.findFirstGameObjectFromActiveScene("Blade2 Cleaning Cloth AnimationPoint1");
            GameObject blade2Point2 = findCustom.findFirstGameObjectFromActiveScene("Blade2 Cleaning Cloth AnimationPoint2");
            GameObject blade2Point3 = findCustom.findFirstGameObjectFromActiveScene("Blade2 Cleaning Cloth AnimationPoint3");
            GameObject blade2Point4 = findCustom.findFirstGameObjectFromActiveScene("Blade2 Cleaning Cloth AnimationPoint4");
            GameObject blade3Point1 = findCustom.findFirstGameObjectFromActiveScene("Blade3 Cleaning Cloth AnimationPoint1");
            GameObject blade3Point2 = findCustom.findFirstGameObjectFromActiveScene("Blade3 Cleaning Cloth AnimationPoint2");
            GameObject blade3Point3 = findCustom.findFirstGameObjectFromActiveScene("Blade3 Cleaning Cloth AnimationPoint3");
            GameObject blade3Point4 = findCustom.findFirstGameObjectFromActiveScene("Blade3 Cleaning Cloth AnimationPoint4");

            SpriteRenderer blade1Dirt1 = findCustom.findFirstGameObjectFromActiveScene("DirtParent1_Interactive").transform.Find("Dirt").gameObject.GetComponent<SpriteRenderer>();
            SpriteRenderer blade1Dirt2 = findCustom.findFirstGameObjectFromActiveScene("DirtParent1_Interactive").transform.Find("Dirt (1)").gameObject.GetComponent<SpriteRenderer>();
            SpriteRenderer blade2Dirt1 = findCustom.findFirstGameObjectFromActiveScene("DirtParent2_Interactive").transform.Find("Dirt").gameObject.GetComponent<SpriteRenderer>();
            SpriteRenderer blade2Dirt2 = findCustom.findFirstGameObjectFromActiveScene("DirtParent2_Interactive").transform.Find("Dirt (1)").gameObject.GetComponent<SpriteRenderer>();
            SpriteRenderer blade3Dirt1 = findCustom.findFirstGameObjectFromActiveScene("DirtParent3_Interactives").transform.Find("Dirt").gameObject.GetComponent<SpriteRenderer>();
            SpriteRenderer blade3Dirt2 = findCustom.findFirstGameObjectFromActiveScene("DirtParent3_Interactives").transform.Find("Dirt (1)").gameObject.GetComponent<SpriteRenderer>();

            clothInstance.transform.eulerAngles = clothMain.transform.eulerAngles;
            clothInstance.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            clothInstance.transform.GetChild(0).localPosition = new Vector3(0.044f, -0.153f, -0.116f);
            clothInstance.transform.GetChild(0).localPosition = new Vector3(0f, -0.098f, -0.055f);
            clothInstance.transform.GetChild(0).localEulerAngles = new Vector3(0f, 0f, 0f);

            Color tempColor1 = blade1Dirt1.color;
            tempColor1.a = 1f;
            blade1Dirt1.color = tempColor1;
            tempColor1 = blade1Dirt2.color;
            tempColor1.a = 1f;
            blade1Dirt2.color = tempColor1;

            tempColor1 = blade2Dirt1.color;
            tempColor1.a = 1f;
            blade2Dirt1.color = tempColor1;
            tempColor1 = blade2Dirt2.color;
            tempColor1.a = 1f;
            blade2Dirt2.color = tempColor1;

            tempColor1 = blade3Dirt1.color;
            tempColor1.a = 1f;
            blade3Dirt1.color = tempColor1;
            tempColor1 = blade3Dirt2.color;
            tempColor1.a = 1f;
            blade3Dirt2.color = tempColor1;


            clothInstance.SetActive(true);
            clothInstance.transform.GetChild(0).gameObject.SetActive(true);
            clothMain.transform.GetChild(0).gameObject.SetActive(false);

            float elapsedTime = 0f;
            float waitTime = 0.5f;
            Vector3 currentPos = clothInstance.transform.position;
            Vector3 Gotoposition = blade1Point1.transform.position;
            Vector3 currentRot = clothInstance.transform.eulerAngles;
            Vector3 GotoRotation = blade1Point1.transform.eulerAngles;
            float currentDirtAplha;
            float targetDirtAlpha;
            Color tempColor;
           
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }
            soundEffectSource.Play();
            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade1Point2.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade1Point2.transform.eulerAngles;
            currentDirtAplha = blade1Dirt1.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade1Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade1Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade1Point1.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade1Point1.transform.eulerAngles;
            currentDirtAplha = blade1Dirt1.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade1Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade1Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade1Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade1Point3.transform.eulerAngles;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade1Point4.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade1Point4.transform.eulerAngles;
            currentDirtAplha = blade1Dirt2.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade1Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade1Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade1Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade1Point3.transform.eulerAngles;
            currentDirtAplha = blade1Dirt2.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade1Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade1Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }


            ////////

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point1.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point1.transform.eulerAngles;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point2.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point2.transform.eulerAngles;
            currentDirtAplha = blade2Dirt1.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade2Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade2Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point1.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point1.transform.eulerAngles;
            currentDirtAplha = blade2Dirt1.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade2Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade2Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point3.transform.eulerAngles;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point4.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point4.transform.eulerAngles;
            currentDirtAplha = blade2Dirt2.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade2Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade2Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point3.transform.eulerAngles;
            currentDirtAplha = blade2Dirt2.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade2Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade2Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }


            ////////

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point1.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point1.transform.eulerAngles;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point2.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point2.transform.eulerAngles;
            currentDirtAplha = blade3Dirt1.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade3Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade3Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point1.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point1.transform.eulerAngles;
            currentDirtAplha = blade3Dirt1.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade3Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade3Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point3.transform.eulerAngles;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point4.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point4.transform.eulerAngles;
            currentDirtAplha = blade3Dirt2.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade3Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade3Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point3.transform.eulerAngles;
            currentDirtAplha = blade3Dirt2.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade3Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade3Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            soundEffectSource.Stop();
            clothInstance.SetActive(false);
            clothMain.transform.GetChild(0).gameObject.SetActive(true);

            GameObject.Destroy(clothInstance);
            ClothLable.SetActive(true);
            isInteractionRunning = true;
            //Exit();
            player.DirtClean = true;
            CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = true;
            CleaningClothMainToolBox.transform.localScale = Vector3.one * 0.3f;
            RulerMainToolBox.GetComponent<BoxCollider>().enabled = true;
            HandButton.onClick.RemoveAllListeners();
            HandButton.onClick.AddListener(ClickHandBtn);
            RepairDoneButton.onClick.RemoveAllListeners();
            RepairDoneButton.onClick.AddListener(RepairDoneBtn);
        }
        /// <summary>
        /// Coroutine that plays the initial animation for the cleaning cloth state.
        /// </summary>
        IEnumerator playAnimation()
        {
            if (player.DirtClean)
            {
                FindFirstGameObject("Part_1").gameObject.GetComponent<Obj2_level2_AnimationEvents>().DisableInteractiveDirtOnBentFan();
            }
            else
            {
                FindFirstGameObject("Part_1").gameObject.GetComponent<Obj2_level2_AnimationEvents>().EnableInteractiveDirtOnBentFan();
            }
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            float waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level2_BentBladeFormativeFanUIEnable", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeFanUIEnable")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeFanUIEnable", false);
            toolDropArea.SetActive(true);
            yield return null;
        }

        /// <summary>
        /// Per-frame update logic. Handles raycast-based user interactions and state transitions.
        /// </summary>
        public void Update()
        {
            Ray ray2;
            RaycastHit hit;
            ray2 = animationCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray2, out hit) && Input.GetMouseButtonDown(0)&& Time.timeScale==1)
            {
                switch (hit.collider.name)
                {
                    case "FullDropAreaForCloth":
                        pressedSubmit();
                        break;
                    case "Cleaning Cloth Main ToolBox":
                        audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                        player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeCleaningCloth_Question);
                        break;
                    case "Ruler Main ToolBox":
                        CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = false;
                        CleaningClothMainToolBox.transform.localScale = Vector3.one * 0.3f;
                        audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                        player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeRuler_Question);
                        break;
                }
            }
        }
        /// <summary>
        /// Called when the user submits the cleaning action. Disables UI, updates score, and starts cleaning animation.
        /// </summary>
        private void pressedSubmit()
        {
            RulerMainToolBox.GetComponent<BoxCollider>().enabled = false;
            RepairDoneButton.onClick.RemoveAllListeners();
            HandButton.onClick.RemoveAllListeners();
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            toolDropArea.SetActive(false);
            player.ScoreStep("Step3",10);
            player.ScoreStep("Step1", 0);
            player.ScoreStep("Step2", 0);
            mono.StartCoroutine(cleaningAnimation());
        }
        /// <summary>
        /// Updates the player's score based on their actions in this state.
        /// </summary>
        public void StoreScore()
        {
            player.ScoreStep("Step1", 0);
            player.ScoreStep("Step2", 0);
            player.ScoreStep("Step3", 0);
            if (player.Rulermeasure)
            {
                player.ScoreStep("Step4", 10);
            }
            if (!player.bentBlade)
            {
                player.ScoreStep("Step5", 10);
            }
            if (player.Rulerverify)
            {
                player.ScoreStep("Step6", 10);
            }
        }
        /// <summary>
        /// Called when exiting this state. Cleans up UI and resets interaction flags.
        /// </summary>
        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level2_BladeBendFormativeCleaningCloth_Question");
            toolDropArea.SetActive(false);
            isInteractionRunning = false;
            //player.DirtClean = true;
        }
        /// <summary>
        /// Utility method to find a GameObject by name in the scene, including inactive objects.
        /// </summary>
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
