using Suburb;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DesignPatterns.State
{
    public class Obj2_Level2_BladeBendFix_Question : IState
    {
        private Obj2_Level2_PlayerController player;
        public SimplePlayerController simplePlayerController;
        private MonoBehaviour mono;//playercontroller script reference
        private AudioLibrary audioLibrary_S3;//audioLibrary script reference

        public Camera animationCamera;
        public GameObject BentBlade1, BentBlade2, BentBlade3, BentBlade1Object, BentBlade2Object, BentBlade3Object, FixedBlade1, FixedBlade2, FixedBlade3, bendArrow, bendArrowDown;
        public TextMeshProUGUI blade1MeasurementText, blade2MeasurementText, blade3MeasurementText;
        public GameObject blade1MeasurementBG, blade2MeasurementBG, blade3MeasurementBG;
        public Button submitButton, handIconUIButton, handIconButton, handDownIconButton;
        public int pressCountHandIcon, attemptNumber;

        public GameObject SelectBentBlade, SelectFixedBlade, SelectBentBladeObject;
        public TextMeshProUGUI SelectbladeMeasurementText;
        public GameObject SelectbladeMeasurementBG;
        public GameObject HandButton;
        public TextMeshProUGUI blade3MeasurementStaticText;
        public GameObject CleaningClothMainToolBox;

        //public GameObject Blade1BentCollide, Blade2BentCollide, Blade3BentCollide;
        public GameObject Blade1RadioBtn, Blade2RadioBtn, Blade3RadioBtn;



        /// <summary>
        /// Constructor: Initializes the state with the player controller reference.
        /// </summary>
        public Obj2_Level2_BladeBendFix_Question(Obj2_Level2_PlayerController player)
        {
            this.player = player;
        }
        /// <summary>
        /// Called when entering this state. Sets up UI, event listeners, and initializes blade objects.
        /// </summary>
        public void Enter()
        {
            var findCustom = new FindCustom();

            findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan")?.SetActive(false);

            FindFirstGameObject("HandButton1").SetActive(true);


            blade1MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 1 Measurement Question")?.GetComponent<TextMeshProUGUI>();
            blade1MeasurementBG = findCustom.findFirstGameObjectFromActiveScene("Blade 1 MeasurementBG Question");
            blade2MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 2 Measurement Question")?.GetComponent<TextMeshProUGUI>();
            blade2MeasurementBG = findCustom.findFirstGameObjectFromActiveScene("Blade 2 MeasurementBG Question");
            blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question")?.GetComponent<TextMeshProUGUI>();
            blade3MeasurementBG = findCustom.findFirstGameObjectFromActiveScene("Blade 3 MeasurementBG Question");

            submitButton = findCustom.findFirstGameObjectFromActiveScene("SubmitButton_BladeBendFix")?.GetComponent<Button>();
            handIconButton = findCustom.findFirstGameObjectFromActiveScene("HandIconButton BladeBendFix")?.GetComponent<Button>();
            handDownIconButton = findCustom.findFirstGameObjectFromActiveScene("HandDownIconButton BladeBendFix")?.GetComponent<Button>();
            handIconUIButton = findCustom.findFirstGameObjectFromActiveScene("HandButton")?.GetComponent<Button>();

            BentBlade1 = findCustom.findFirstGameObjectFromActiveScene("pakha_01_Bend_Main");
            BentBlade2 = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
            BentBlade3 = findCustom.findFirstGameObjectFromActiveScene("pakha_03_Bend_Main");

            BentBlade1Object = findCustom.findFirstGameObjectFromActiveScene("pakha_01_Bend");
            BentBlade2Object = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend");
            BentBlade3Object = findCustom.findFirstGameObjectFromActiveScene("pakha_03_Bend");

            FixedBlade1 = findCustom.findFirstGameObjectFromActiveScene("pakha_01 BladeBendFixedCorrect");
            FixedBlade2 = findCustom.findFirstGameObjectFromActiveScene("pakha_02 BladeBendFixedCorrect");
            FixedBlade3 = findCustom.findFirstGameObjectFromActiveScene("pakha_03 BladeBendFixedCorrect");

            bendArrow = findCustom.findFirstGameObjectFromActiveScene("Arrow BladeBendFixed");
            bendArrowDown = findCustom.findFirstGameObjectFromActiveScene("ArrowDown BladeBendFixed");
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera")?.GetComponent<Camera>();
            findCustom.findFirstGameObjectFromActiveScene("Blade3Bent")?.SetActive(true);

            Blade1RadioBtn = findCustom.findFirstGameObjectFromActiveScene("BladeBent1Toggle");
            Blade2RadioBtn = findCustom.findFirstGameObjectFromActiveScene("BladeBent2Toggle");
            Blade3RadioBtn = findCustom.findFirstGameObjectFromActiveScene("BladeBent3Toggle");

            Blade1RadioBtn.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
            Blade1RadioBtn.GetComponent<Toggle>().onValueChanged.AddListener(OnBlade1ToggleChanged);

            Blade2RadioBtn.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
            Blade2RadioBtn.GetComponent<Toggle>().onValueChanged.AddListener(OnBlade2ToggleChanged);

            Blade3RadioBtn.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
            Blade3RadioBtn.GetComponent<Toggle>().onValueChanged.AddListener(OnBlade3ToggleChanged);

            Blade1RadioBtn.GetComponent<Toggle>().isOn = false;
            Blade2RadioBtn.GetComponent<Toggle>().isOn = false;
            Blade3RadioBtn.GetComponent<Toggle>().isOn = false;

            CleaningClothMainToolBox = findCustom.findFirstGameObjectFromActiveScene("Cleaning Cloth Main ToolBox");
            CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = true;

            blade3MeasurementStaticText = findCustom.findFirstGameObjectFromActiveScene("blade3MeasurementStaticText").GetComponent<TextMeshProUGUI>();


            handIconButton?.onClick.RemoveAllListeners();
            submitButton?.onClick.RemoveAllListeners();
            if (submitButton != null) submitButton.interactable = false;

            if (!player.checkRulermeasure && !findCustom.findFirstGameObjectFromActiveScene("RulerMeasurementNotePad_Ruler1_Question").activeSelf)
            {
                player.Rulermeasure = false;
                findCustom.findFirstGameObjectFromActiveScene("RulerMeasurementNotePadWithout_Ruler1_Question").SetActive(true);

                Blade1RadioBtn = findCustom.findFirstGameObjectFromActiveScene("BladeBentwithoutRuler1Toggle");
                Blade2RadioBtn = findCustom.findFirstGameObjectFromActiveScene("BladeBentwithoutRuler2Toggle");
                Blade3RadioBtn = findCustom.findFirstGameObjectFromActiveScene("BladeBentwithoutRuler3Toggle");

                Blade1RadioBtn.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
                Blade1RadioBtn.GetComponent<Toggle>().onValueChanged.AddListener(OnBlade1ToggleChanged);

                Blade2RadioBtn.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
                Blade2RadioBtn.GetComponent<Toggle>().onValueChanged.AddListener(OnBlade2ToggleChanged);

                Blade3RadioBtn.GetComponent<Toggle>().onValueChanged.RemoveAllListeners();
                Blade3RadioBtn.GetComponent<Toggle>().onValueChanged.AddListener(OnBlade3ToggleChanged);

                Blade1RadioBtn.GetComponent<Toggle>().isOn = false;
                Blade2RadioBtn.GetComponent<Toggle>().isOn = false;
                Blade3RadioBtn.GetComponent<Toggle>().isOn = false;

            }
            else
            {
                findCustom.findFirstGameObjectFromActiveScene("RulerMeasurementNotePad_Ruler1_Question").SetActive(true);
            }
            Blade1RadioBtn?.SetActive(true);
            Blade2RadioBtn?.SetActive(true);
            Blade3RadioBtn?.SetActive(true);

            blade1MeasurementText.color = Color.black;
            blade2MeasurementText.color = Color.black;
            blade3MeasurementText.color = Color.black;

            if (blade1MeasurementText.text != "20")
            {
                blade1MeasurementText.color = Color.red;
            }
            if (blade2MeasurementText.text != "20")
            {
                blade2MeasurementText.color = Color.red;
            }
            if (blade3MeasurementText.text != "20")
            {
                blade3MeasurementText.color = Color.red;
            }


            attemptNumber = 0;
            pressCountHandIcon = 0;
            Debug.Log("Entering Obj2_Level2_BladeBendFix_Question");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level2_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();


        }
        /// <summary>
        /// Main coroutine for state entry. Plays the correct animation and transitions state.
        /// </summary>
        IEnumerator stateProcess()
        {
            mono.StartCoroutine(playAnimation());
            yield return new WaitForSeconds(1);
        }
        /// <summary>
        /// Plays the introductory animation for blade fix and transitions to the next state.
        /// </summary>
        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level2_BentBladeFormativeBladeFixDisable", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeBladeFixDisable")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeBladeFixDisable", false);

            player.isbentbladeState = true;
            player.isusebentbladeState = true;

            player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeFanSwitchBoard_Question);

            //Exit();
        }
        /// <summary>
        /// Handler for Blade 1 toggle change event.
        /// </summary>
        private void OnBlade1ToggleChanged(bool isOn)
        {
            if (isOn)
            {
                if (!player.checkRulermeasure && !FindFirstGameObject("RulerMeasurementNotePad_Ruler1_Question").activeSelf)
                {
                    mono.StartCoroutine(BladeNotChangeVO());
                }
                else
                {
                    CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = false;
                    FindFirstGameObject("Ruler Main ToolBox").GetComponent<BoxCollider>().enabled = false;
                    pressCountHandIcon = 0;
                    SelectBentBlade = BentBlade1;
                    SelectFixedBlade = FixedBlade1;
                    SelectBentBladeObject = BentBlade1Object;
                    SelectbladeMeasurementText = blade1MeasurementText;
                    SelectbladeMeasurementBG = blade1MeasurementBG;

                    Debug.Log("Blade 1 Toggle ON: Mark blade as bent.");
                    // Example: set player.bentBlade = true;

                    mono.StartCoroutine(playAnimation("Obj2_Level2_BentBladeFormativeBlade1Fix"));
                }
                Blade2RadioBtn.GetComponent<Toggle>().isOn = false;
                Blade3RadioBtn.GetComponent<Toggle>().isOn = false;
            }
            else
            {
                Debug.Log("Blade 1 Toggle OFF: Mark blade as not bent.");

            }
        }
        /// <summary>
        /// Handler for Blade 2 toggle change event.
        /// </summary>
        private void OnBlade2ToggleChanged(bool isOn)
        {
            if (isOn)
            {
                if (!player.checkRulermeasure && !FindFirstGameObject("RulerMeasurementNotePad_Ruler1_Question").activeSelf)
                {
                    mono.StartCoroutine(BladeNotChangeVO());
                }
                else
                {
                    CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = false;
                    FindFirstGameObject("Ruler Main ToolBox").GetComponent<BoxCollider>().enabled = false;
                    pressCountHandIcon = 0;
                    SelectBentBlade = BentBlade2;
                    SelectFixedBlade = FixedBlade2;
                    SelectBentBladeObject = BentBlade2Object;
                    SelectbladeMeasurementText = blade2MeasurementText;
                    SelectbladeMeasurementBG = blade2MeasurementBG;

                    Debug.Log("Blade 1 Toggle ON: Mark blade as bent.");

                    mono.StartCoroutine(playAnimation("Obj2_Level2_BentBladeFormativeBlade2Fix"));
                }
                Blade1RadioBtn.GetComponent<Toggle>().isOn = false;
                Blade3RadioBtn.GetComponent<Toggle>().isOn = false;
            }
            else
            {
                Debug.Log("Blade 2 Toggle OFF: Mark blade as not bent.");
            }
        }
        /// <summary>
        /// Handler for Blade 3 toggle change event.
        /// </summary>
        private void OnBlade3ToggleChanged(bool isOn)
        {
            if (isOn)
            {
                if (!player.checkRulermeasure && !FindFirstGameObject("RulerMeasurementNotePad_Ruler1_Question").activeSelf)
                {
                    mono.StartCoroutine(BladeNotChangeVO());
                }
                else
                {
                    CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = false;
                    FindFirstGameObject("Ruler Main ToolBox").GetComponent<BoxCollider>().enabled = false;
                    pressCountHandIcon = 0;
                    SelectBentBlade = BentBlade3;
                    SelectFixedBlade = FixedBlade3;
                    SelectBentBladeObject = BentBlade3Object;
                    SelectbladeMeasurementText = blade3MeasurementText;
                    SelectbladeMeasurementBG = blade3MeasurementBG;

                    Debug.Log("Blade 1 Toggle ON: Mark blade as bent.");

                    mono.StartCoroutine(playAnimation("Obj2_Level2_BentBladeFormativeBlade3Fix"));
                }
                Blade1RadioBtn.GetComponent<Toggle>().isOn = false;
                Blade2RadioBtn.GetComponent<Toggle>().isOn = false;
            }
            else
            {
                Debug.Log("Blade 3 Toggle OFF: Mark blade as not bent.");

            }
        }

        /// <summary>
        /// Coroutine to play voice-over when blade cannot be changed.
        /// </summary>
        IEnumerator BladeNotChangeVO()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "You cannot realign the blade. You missed something.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("You cannot realign the blade. You missed something!", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "You cannot realign the blade. You missed something.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("ब्लेड सीधा नहीं कर सकते। आपने कुछ छोड़ा है।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "You cannot realign the blade. You missed something!")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("You cannot realign the blade. You missed something!", waitTime);
                yield return new WaitForSeconds(waitTime);
            }


            player.isbentbladeState = true;
            player.isusebentbladeState = true;
            if (Convert.ToSingle(blade1MeasurementText.text) == 20 && Convert.ToSingle(blade2MeasurementText.text) == 20 && Convert.ToSingle(blade3MeasurementText.text) == 20)
            {
                player.bentBlade = false;
            }
            else
            {
                player.bentBlade = true;
            }
            player.Rulerverify = false;
            player.checkRulermeasure = false;

            player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeFanSwitchBoard_Question);

        }
        /// <summary>
        /// Coroutine to animate blade bending and update measurement.
        /// </summary>
        private IEnumerator BladeBending(float angleDelta, float measurementDelta, GameObject arrow)
        {
            handIconButton.interactable = false;
            handDownIconButton.interactable = false;
            submitButton.interactable = false;

            GameObject.FindFirstObjectByType<Obj2_level2_AnimationEvents>().FanBladeCreakSound();

            if (arrow != null)
            {
                arrow.SetActive(false);
                arrow.SetActive(true);
            }

            float startRotation = SelectBentBlade.transform.localEulerAngles.z;
            float endRotation = startRotation + angleDelta;
            float duration = 1f;
            float t = 0.0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float rotation = Mathf.Lerp(startRotation, endRotation, t / duration);
                SelectBentBlade.transform.localEulerAngles = new Vector3(
                    SelectBentBlade.transform.localEulerAngles.x,
                    SelectBentBlade.transform.localEulerAngles.y,
                    rotation
                );
                yield return null;
            }

            float currentMeasurement = float.TryParse(SelectbladeMeasurementText.text, out var val) ? val : 0;
            SelectbladeMeasurementText.text = (currentMeasurement + measurementDelta).ToString();

            if (IsFloatOrInt(SelectbladeMeasurementText.text))
            {
                if (SelectbladeMeasurementText.gameObject.name == "Blade 1 Measurement Question")
                {
                    SelectbladeMeasurementText.gameObject.transform.parent.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Blade 1 =      cm";
                }
                else if (SelectbladeMeasurementText.gameObject.name == "Blade 2 Measurement Question")
                {
                    SelectbladeMeasurementText.gameObject.transform.parent.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Blade 2 =      cm";
                }
                else if (SelectbladeMeasurementText.gameObject.name == "Blade 3 Measurement Question")
                {
                    SelectbladeMeasurementText.gameObject.transform.parent.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Blade 3 =      cm";
                }
            }
            else
            {
                if (SelectbladeMeasurementText.gameObject.name == "Blade 1 Measurement Question")
                {
                    SelectbladeMeasurementText.gameObject.transform.parent.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Blade 1 =         cm";
                }
                else if (SelectbladeMeasurementText.gameObject.name == "Blade 2 Measurement Question")
                {
                    SelectbladeMeasurementText.gameObject.transform.parent.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Blade 2 =         cm";
                }
                else if (SelectbladeMeasurementText.gameObject.name == "Blade 3 Measurement Question")
                {
                    SelectbladeMeasurementText.gameObject.transform.parent.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Blade 3 =         cm";
                }

            }

            if (Convert.ToSingle(SelectbladeMeasurementText.text) == 20)
            {
                SelectbladeMeasurementText.color = Color.black;
                SelectFixedBlade.SetActive(true);
                SelectBentBladeObject.SetActive(false);
            }
            else
            {
                SelectbladeMeasurementText.color = Color.red;

                SelectBentBladeObject.SetActive(true);
                SelectFixedBlade.SetActive(false);
            }

            // Flash measurement BG
            for (int i = 0; i < 2; i++)
            {
                SelectbladeMeasurementBG.SetActive(false);
                yield return new WaitForSeconds(0.1f + 0.1f * i);
                SelectbladeMeasurementBG.SetActive(true);
                yield return new WaitForSeconds(0.2f);
            }
            SelectbladeMeasurementBG.SetActive(false);

            handIconButton.interactable = true;
            handDownIconButton.interactable = true;
            submitButton.interactable = true;
        }
        /// <summary>
        /// Handler for pressing the hand icon (up).
        /// </summary>
        private void pressedHandIcon()
        {
            Debug.Log("Pressed hand icon!");
            GameObject.FindFirstObjectByType<Obj2_level2_AnimationEvents>()?.ClickSound();

            //if (pressCountHandIcon == 0 || attemptNumber > 0)
            //    mono.StartCoroutine(showSubmitButton(true));

            mono.StartCoroutine(BladeBendingProcess());
        }
        /// <summary>
        /// Handler for pressing the hand down icon.
        /// </summary>
        private void pressedHandDownIcon()
        {
            Debug.Log("Pressed hand icon!");
            GameObject.FindFirstObjectByType<Obj2_level2_AnimationEvents>()?.ClickSound();

            //if (pressCountHandIcon == 8 || attemptNumber > 0)
            //    mono.StartCoroutine(showSubmitButton(true));

            mono.StartCoroutine(BladeDownBendingProcess());
        }
        /// <summary>
        /// Coroutine to process blade bending (up).
        /// </summary>
        private IEnumerator BladeBendingProcess()
        {
            //if (pressCountHandIcon == 8)
            //{
            //    //mono.StartCoroutine(ExcessBendVO());
            //    yield break;
            //}
            if (Convert.ToSingle(SelectbladeMeasurementText.text) > 18)
            {

                if (SelectBentBlade == BentBlade1)
                {
                    yield return BladeBending(-4f, -0.5f, bendArrow);
                }
                else
                {
                    yield return BladeBending(4f, -0.5f, bendArrow);
                }

            }
        }
        /// <summary>
        /// Coroutine to process blade bending (down).
        /// </summary>
        private IEnumerator BladeDownBendingProcess()
        {
            //if (pressCountHandIcon == 0)
            //{
            //    //mono.StartCoroutine(ExcessBendVO());
            //    yield break;
            //}
            if (Convert.ToSingle(SelectbladeMeasurementText.text) < 22)
            {
                pressCountHandIcon--;
                if (SelectBentBlade == BentBlade1)
                {
                    yield return BladeBending(4f, 0.5f, bendArrow);
                }
                else
                {
                    yield return BladeBending(-4f, 0.5f, bendArrowDown);
                }

            }
        }

        /// <summary>
        /// Handler for pressing the hand UI button (animation).
        /// </summary>
        public void pressedHandUIButton()
        {
            mono.StartCoroutine(pressedHandUIButtonCoroutine());
        }
        /// <summary>
        /// Coroutine to animate hand UI button press.
        /// </summary>
        public IEnumerator pressedHandUIButtonCoroutine()
        {
            yield return AnimateButtonScale(handDownIconButton, 1.2f, 0.2f);
            yield return AnimateButtonScale(handDownIconButton, 1f, 0.1f);
            yield return AnimateButtonScale(handIconButton, 1.2f, 0.2f);
            yield return AnimateButtonScale(handIconButton, 1f, 0.1f);

            handDownIconButton.interactable = true;
            handIconButton.interactable = true;
            handIconUIButton.interactable = false;
        }
        public bool IsFloatOrInt(string value)
        {
            int intValue;
            return Int32.TryParse(value, out intValue);
        }
        /// <summary>
        /// Coroutine to animate button scaling.
        /// </summary>
        private IEnumerator AnimateButtonScale(Button button, float targetScale, float duration)
        {
            if (button == null) yield break;
            var parent = button.transform.parent;
            float startScale = parent.transform.localScale.x;
            float t = 0.0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, targetScale, t / duration);
                parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }
        }
        /// <summary>
        /// Coroutine to show or hide the submit button.
        /// </summary>
        private IEnumerator showSubmitButton(bool show)
        {
            if (submitButton != null)
                submitButton.interactable = show;
            yield return null;
        }
        /// <summary>
        /// Coroutine to show or hide hand icon button.
        /// </summary>
        private IEnumerator showHandIconButtons(bool show)
        {
            if (handIconButton != null)
                handIconButton.interactable = show;
            yield return null;
        }
        /// <summary>
        /// Coroutine to show or hide hand down icon button.
        /// </summary>
        private IEnumerator showHandDownIconButtons(bool show)
        {
            if (handDownIconButton != null)
                handDownIconButton.interactable = show;
            yield return null;
        }
        /// <summary>
        /// Per-frame update logic. Handles raycast-based user interactions and state transitions.
        /// </summary>
        public void Update()
        {
            Ray ray2;
            RaycastHit hit2;
            ray2 = animationCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray2, out hit2) && Input.GetMouseButtonDown(0) && Time.timeScale == 1)
            {
                if (hit2.collider.name == "Ruler Main ToolBox")
                {
                    FindFirstGameObject("RulerMeasurementNotePadWithout_Ruler1_Question").SetActive(false);
                    audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                    player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeRuler_Question);
                }
                else if (hit2.collider.name == "Cleaning Cloth Main ToolBox")
                {
                    FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = false;
                    FindFirstGameObject("RulerMeasurementNotePad_Ruler1_Question").SetActive(false);
                    FindFirstGameObject("RulerMeasurementNotePadWithout_Ruler1_Question").SetActive(false);
                    FindFirstGameObject("Ruler Main ToolBox").GetComponent<BoxCollider>().enabled = true;
                    audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                    player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeCleaningCloth_Question);
                }
            }
        }
        /// <summary>
        /// Coroutine to play blade fix animation and enable submit button.
        /// </summary>
        IEnumerator playAnimation(string animationname)
        {
            handIconButton.onClick.RemoveAllListeners();
            handIconButton.onClick.AddListener(pressedHandIcon);

            handDownIconButton.onClick.RemoveAllListeners();
            handDownIconButton.onClick.AddListener(pressedHandDownIcon);

            //if (animationname == "Obj2_Level2_BentBladeFormativeBlade1Fix")
            //{
            //    handIconButton.onClick.RemoveAllListeners();
            //    handIconButton.onClick.AddListener(pressedHandDownIcon);

            //    handDownIconButton.onClick.RemoveAllListeners();
            //    handDownIconButton.onClick.AddListener(pressedHandIcon);
            //}


            handIconUIButton.onClick.RemoveAllListeners();
            handIconUIButton.onClick.AddListener(pressedHandUIButton);

            submitButton.onClick.RemoveAllListeners();
            submitButton.onClick.AddListener(pressedSubmit);
            submitButton.interactable = false;
            handIconUIButton.interactable = true;

            Blade1RadioBtn.GetComponent<Toggle>().enabled = false;
            Blade2RadioBtn.GetComponent<Toggle>().enabled = false;
            Blade3RadioBtn.GetComponent<Toggle>().enabled = false;

            Animator animator = FindFirstGameObject("Part_1")?.GetComponent<Animator>();
            if (animator == null) yield break;

            animator.SetBool(animationname, true);
            float waitAnimationTime = 0f;
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                if (clip.name == animationname) waitAnimationTime = clip.length;

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool(animationname, false);

            Blade1RadioBtn.GetComponent<Toggle>().enabled = true;
            Blade2RadioBtn.GetComponent<Toggle>().enabled = true;
            Blade3RadioBtn.GetComponent<Toggle>().enabled = true;
            mono.StartCoroutine(showSubmitButton(true));
            pressedHandUIButton();
        }
        /// <summary>
        /// Handler for pressing the submit button.
        /// </summary>
        private void pressedSubmit()
        {
            Debug.Log("Pressed Submit!");
            attemptNumber++;
            GameObject.FindFirstObjectByType<Obj2_level2_AnimationEvents>()?.ClickSound();
            mono.StartCoroutine(showSubmitButton(false));
            mono.StartCoroutine(showHandDownIconButtons(false));
            mono.StartCoroutine(showHandIconButtons(false));
            Correct();
        }
        /// <summary>
        /// Validates blade measurements and transitions state.
        /// </summary>
        private void Correct()
        {
            var findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("RulerMeasurementNotePadWithout_Ruler1_Question").SetActive(false);
            if (Convert.ToSingle(blade1MeasurementText.text) == 20 && Convert.ToSingle(blade2MeasurementText.text) == 20 && Convert.ToSingle(blade3MeasurementText.text) == 20)
            {
                player.bentBlade = false;
            }
            else
            {
                player.bentBlade = true;
            }
            player.Rulerverify = false;
            player.checkRulermeasure = false;
            CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = true;
            FindFirstGameObject("Ruler Main ToolBox").GetComponent<BoxCollider>().enabled = true;
            mono.StartCoroutine(stateProcess());

        }

        /// <summary>
        /// Coroutine to play excess bend voice-over.
        /// </summary>
        IEnumerator ExcessBendVO()
        {
            handDownIconButton.interactable = false;
            handIconButton.interactable = false;
            submitButton.interactable = false;

            var subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                audioClip = player.VoiceOverClips.Find(c => c.name == "Line40_Excess_1a_Obj2_Storyboard");
                waitTime = audioLibrary_S3?.playS3AudioClips(audioClip) ?? 0f;
                subtitles?.showSubtitle("The blade is excessively aligned, which may cause it to break. Adjust its alignment to match the distance of the other blades.", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "The blade is excessively aligned, which may cause it to break.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("ब्लेड ज़्यादा झुका है, जिससे यह टूट सकता है। इसे बाकी ब्लेड्स की दूरी के अनुसार समायोजित करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "The blade is excessively aligned, which may cause it to break.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles?.showSubtitle("The blade is excessively aligned, which may cause it to break. Adjust its alignment to match the distance of the other blades.", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }

            handDownIconButton.interactable = true;
            handIconButton.interactable = true;
            submitButton.interactable = true;
        }
        /// <summary>
        /// Called when exiting this state. Cleans up UI and resets flags.
        /// </summary>
        public void Exit()
        {
            var findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("RulerMeasurementNotePadWithout_Ruler1_Question").SetActive(false);
            mono.StartCoroutine(removeHandIcons());
            FindFirstGameObject("HandButton1").gameObject.SetActive(false);

            if (submitButton != null)
            {
                submitButton.GetComponent<Button>().enabled = true;
                submitButton.interactable = true;
            }
            Blade1RadioBtn?.SetActive(false);
            Blade2RadioBtn?.SetActive(false);
            Blade3RadioBtn?.SetActive(false);
            //Blade1name?.SetActive(false);
            //Blade2name?.SetActive(false);
            //Blade3name?.SetActive(false);
            Debug.Log("Exiting Obj2_Level2_BladeBendFix_Question");
        }
        /// <summary>
        /// Coroutine to remove hand icon buttons (scale down).
        /// </summary>
        IEnumerator removeHandIcons()
        {
            yield return AnimateButtonScale(handDownIconButton, 0f, 0.1f);
            yield return AnimateButtonScale(handIconButton, 0f, 0.1f);
        }
        /// <summary>
        /// Utility method to find a GameObject by name in the scene, including inactive objects.
        /// </summary>
        private GameObject FindFirstGameObject(string name)
        {
            foreach (var t in GameObject.FindObjectsOfType<Transform>(true))
                if (t.name == name) return t.gameObject;
            return null;
        }
    }
}
