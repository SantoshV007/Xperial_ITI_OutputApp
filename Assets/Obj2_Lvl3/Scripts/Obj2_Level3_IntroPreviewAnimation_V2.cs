using DG.Tweening; // Import the DG.Tweening library for animated object movements.
using Suburb; // Import the Suburb namespace.
using System; // Import the System namespace.
using System.Collections; // Import the System.Collections namespace for coroutines.
using System.Collections.Generic; // Import the System.Collections.Generic namespace.
using System.Threading.Tasks; // Import the System.Threading.Tasks namespace for asynchronous operations.
using TMPro; // Import the TextMeshPro namespace for UI text.
using UnityEngine; // Import the core Unity namespace.
using UnityEngine.Networking; // Import the Unity.Networking namespace.
using UnityEngine.Playables; // Import the Unity.Playables namespace.
using UnityEngine.UI; // Import the Unity.UI namespace for UI elements.
using UnityEngine.Video; // Import the Unity.Video namespace for video playback.
using IndianFontCorrector.ConvertLanguage;


namespace DesignPatterns.State
{
    // Defines a state for the introduction and preview animation of Level 3, Object 2.
    public class Obj2_Level3_IntroPreviewAnimation_V2 : IState
    {
        private Obj2_Level3_PlayerController player; // Reference to the player controller.
        public GameObject Intro_UIScreen; // Reference to the intro UI screen.
        public GameObject IntroVideo; // Reference to the intro video game object.
        public SimplePlayerController simplePlayerController; // Reference to the simple player controller.
        //public AudioSource audioSource; // Audio source reference (commented out).
        public GameObject Intro_BtnClick; // Reference to the intro button click game object.
        MonoBehaviour mono; // Reference to a MonoBehaviour for starting coroutines.
        private VideoPlayer videoPlayer; // Reference to the video player component.
        public GameObject TransitionAnimation; // Reference to the transition animation game object.
        public GameObject Intro_Transations; // Reference to the intro transitions game object.
        //Leve1TemplateData TemplateData; // Template data reference (commented out).
        private Camera fpsCamera; // Reference to the first-person camera.
        AudioLibrary audioLibrary_S3; // Reference to the AudioLibrary script.
        public AudioClip IntroproblemstatementVO; // Reference to the intro voice-over audio clip.

        public Button PlayButton; // Play button UI component.
        public Button NextButton; // Next button UI component.
        public Button AllClearButton; // "All Clear" button UI component.
        public Button FanPreviewButton; // Fan preview button UI component.
        public Button BackButton; // Back button UI component.
        public Button SubmitButton; // Submit button UI component.
        public Button HandIconButton; // Hand icon button UI component.

        public GameObject mcqOptionsParent; // Parent game object for MCQ options.
        public Button mcqOptionA_Button; // MCQ option A button.
        public Button mcqOptionB_Button; // MCQ option B button.
        public Button mcqOptionC_Button; // MCQ option C button.
        public Button mcqOptionD_Button; // MCQ option D button.
        public Button mcqOptionE_Button; // MCQ option E button.
        public Button mcqOptionF_Button; // MCQ option F button.
        public GameObject UI_Options_Visible_Position; // The position where UI options are visible.
        public GameObject UI_Options_Hide_Position; // The position where UI options are hidden.

        public GameObject EdgeUI_BG; // Background for the edge UI.
        public GameObject RightSideUI_BG; // Background for the right side UI.
        public GameObject UI_BG_Visible_Position; // The position where UI backgrounds are visible.
        public GameObject UI_BG_Hide_Position; // The position where UI backgrounds are hidden.

        public GameObject QuestionPanel; // The question panel game object.
        public GameObject QuestionText; // The text component for the question.
        public GameObject introQuestionText; // The text component for the intro question.

        public GameObject RadioButtonsParent; // Parent game object for radio buttons.

        public GameObject Scenario_1_fan; // Game object for fan in Scenario 1.
        public GameObject Scenario_2_fan; // Game object for fan in Scenario 2.
        public GameObject Scenario_3_fan; // Game object for fan in Scenario 3.

        public GameObject BlurScreens; // Game object for blur screens.

        public GameObject Page1; // Page 1 game object.
        public GameObject Page2; // Page 2 game object.

        public DismantleMechanics dismantleMechanics; // Reference to the DismantleMechanics script.

        public Button EyeViewButton; // Eye view button game object.
        public GameObject eyeViewButton_Group_Parent; // Parent game object for the eye view button.
        public Button eyeViewButton_1; // Eye view button 1.
        public Button eyeViewButton_2; // Eye view button 2.
        public Button eyeViewButton_3; // Eye view button 3.
        public Button eyeViewButton_4; // Eye view button 4.
        private List<Vector3> eyeViewPositionsList = new List<Vector3>(); // List to store eye view positions.
        private List<Vector3> eyeViewRotationsList = new List<Vector3>(); // List to store eye view rotations.
        private GameObject animationCamera;

        public Obj2_Level3_PlayerController.QuestionType currentQuestionType; // Current question type.

        // Constructor to initialize the state with a player controller reference.
        public Obj2_Level3_IntroPreviewAnimation_V2(Obj2_Level3_PlayerController player)
        {
            this.player = player;
            currentQuestionType = Obj2_Level3_PlayerController.QuestionType.PartSelectionAndMCQ;
            Obj2_Level3_PlayerController.QuestionStartStates.Add(this); // Add this state to the list of question start states.
        }

        // Method called when entering this state.
        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_IntroPreviewAnimation_V2");
            // Find and assign references to various game objects and components.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("MCQ_UI_V2_Canvas").SetActive(true);
            findCustom.findFirstGameObjectFromActiveScene("UI_BG_Canvas").SetActive(false);
            findCustom.findFirstGameObjectFromActiveScene("UI_BG_Canvas_Design3").SetActive(false);

            // Find and assign all button components.
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();
            HandIconButton = findCustom.findFirstGameObjectFromActiveScene("Hand_Button_V2").GetComponent<Button>();
            HandIconButton.interactable = false;

            BlurScreens = findCustom.findFirstGameObjectFromActiveScene("Fan Blur Canvas");
            Page1 = findCustom.findFirstGameObjectFromActiveScene("Page_1");
            Page2 = findCustom.findFirstGameObjectFromActiveScene("Page_2");

            // Find and assign MCQ UI elements.
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            // Find and assign UI position objects.
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");
            introQuestionText = findCustom.findFirstGameObjectFromActiveScene("MCQ_UI_V2_Canvas").transform.Find("Question_V2").transform.Find("BG_Image").transform.Find("Text (TMP)").gameObject;

            // Set initial active states and positions for UI elements.
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);
            //EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f); // Move UI to visible position instantly.

            mcqOptionsParent.SetActive(false); // Hide MCQ options.

            BlurScreens.SetActive(false); // Hide blur screens.
            Page1.SetActive(true); // Show Page 1.
            findCustom.findFirstGameObjectFromActiveScene("MCQ_UI_V2_Canvas").transform.Find("Question_V2").gameObject.SetActive(true);
            Page2.SetActive(false); // Hide Page 2.

            EyeViewButton = findCustom.findFirstGameObjectFromActiveScene("MultiViewEye_Button_V2_Page1").GetComponent<Button>();
            eyeViewButton_Group_Parent = findCustom.findFirstGameObjectFromActiveScene("EyeViewButtons_Group_Parent");
            eyeViewButton_1 = findCustom.findFirstGameObjectFromActiveScene("EyeViewButton_1").GetComponent<Button>();
            eyeViewButton_2 = findCustom.findFirstGameObjectFromActiveScene("EyeViewButton_2").GetComponent<Button>();
            eyeViewButton_3 = findCustom.findFirstGameObjectFromActiveScene("EyeViewButton_3").GetComponent<Button>();
            eyeViewButton_4 = findCustom.findFirstGameObjectFromActiveScene("EyeViewButton_4").GetComponent<Button>();
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera");
            eyeViewPositionsList.Clear();
            eyeViewRotationsList.Clear();
            eyeViewPositionsList.Add(new Vector3(36.691f, 2.041f, 9.171f)); // Eye View Position 1
            eyeViewRotationsList.Add(new Vector3(-45f, 0f, 0f)); // Eye View Rotation 1
            eyeViewPositionsList.Add(new Vector3(36.691f, 3.033f, 8.866f)); // Eye View Position 2
            eyeViewRotationsList.Add(new Vector3(-10f, 0f, 0f)); // Eye View Rotation 2
            eyeViewPositionsList.Add(new Vector3(36.825f, 3.46f, 9.909f)); // Eye View Position 3
            eyeViewRotationsList.Add(new Vector3(49f, -22.5f, 0f)); // Eye View Rotation 3
            eyeViewPositionsList.Add(new Vector3(36.691f, 4.22f, 9.171f)); // Eye View Position 4
            eyeViewRotationsList.Add(new Vector3(49f, 0f, 0f)); // Eye View Rotation 4
            EyeViewButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);

            // Hide all action buttons.
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Find and hide the radio buttons.
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButtonsParent.SetActive(false);

            // Find and set the active fan scenario.
            Scenario_1_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Normal");
            Scenario_2_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Bent Crack");
            Scenario_3_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Loose Screw");
            Scenario_1_fan.SetActive(true); // Activate the first fan scenario.
            Scenario_2_fan.SetActive(false); // Deactivate other fan scenarios.
            Scenario_3_fan.SetActive(false);

            dismantleMechanics = GameObject.FindFirstObjectByType<DismantleMechanics>();
            dismantleMechanics.MarkedPartsNames.Clear(); // Clear the list of marked parts.



            mono.StartCoroutine(stateProcess()); // Start the main coroutine for this state.


            // Disable player movement controls.
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false); // Hide Android controls.
           Debug.Log("Android Controls Off!");
#endif

        }

        // Coroutine to reveal text word by word with a delay.
        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            text.text = ""; // Clear the text initially.

            String[] originalString = originalText.Split(" "); // Split the text into words.
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length; // Calculate delay per word.
            var numCharsRevealed = 0;
            while (numCharsRevealed < originalString.Length)
            {
                text.text += " " + originalString[numCharsRevealed]; // Add the next word.
                ++numCharsRevealed; // Increment the count of revealed words.
                yield return new WaitForSeconds(revealTimerPerCharacter); // Wait for the calculated duration.
            }

        }

        // The main coroutine that handles the state's process.
        IEnumerator stateProcess()
        {
            // Find the animator component on the "Part_1" game object.
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();
            animator.enabled = true;

            HandIconButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Set the question text.
            QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";

            if (CommonScript.Languagesstr == "Hindi")
            {
                string HindiText = "पंखे के उन सभी हिस्सों की पहचान करें और उन्हें चुनें जो खराब या अपनी जगह से हटे हुए लग रहे हैं। यदि सब कुछ ठीक लगे, तो All Clear पर क्लिक करें।";
                introQuestionText.GetComponent<TextMeshProUGUI>().font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
                ConvertLang.SetLanguage(Language.Hindi);
                introQuestionText.GetComponent<TextMeshProUGUI>().text = ConvertLang.Convert(HindiText);
            }

            float waitAnimationTime = 0f;

            // Trigger the camera animation to the fan preview position.
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition_V2", true);

            // Get the length of the animation clip to wait for its completion.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewCameraPosition_V2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime); // Wait for the animation to finish.
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition_V2", false); // Stop the animation.

            HandIconButton.onClick.RemoveAllListeners();

            EyeViewButton.onClick.RemoveAllListeners();
            eyeViewButton_1.onClick.RemoveAllListeners();
            eyeViewButton_2.onClick.RemoveAllListeners();
            eyeViewButton_3.onClick.RemoveAllListeners();
            eyeViewButton_4.onClick.RemoveAllListeners();

            HandIconButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                moveToPage2();
            });
            //HandIconButton.gameObject.transform.parent.gameObject.SetActive(true);



            AudioClip audioClip = null;
            float waitTime = 0f;
            // Check the language setting to play the correct voice-over.
            if (CommonScript.Languagesstr == "english")
            {
                // Find and play the English audio clip.
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Scenarios_Question1")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                // Find and play the English audio clip.
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Scenarios_Question1_Hindi")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                // Find and play the English audio clip.
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Scenarios_Question1_Telugu")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }

            yield return new WaitForSeconds(waitTime); // Wait for the voice-over to finish.


            HandIconButton.interactable = true;

            EyeViewButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                eyeViewChange();
            });

            eyeViewButton_1.onClick.AddListener(() =>
            {
                playButtonClickSound();
                eyeViewChange(0);
            });
            eyeViewButton_2.onClick.AddListener(() =>
            {
                playButtonClickSound();
                eyeViewChange(1);
            });
            eyeViewButton_3.onClick.AddListener(() =>
            {
                playButtonClickSound();
                eyeViewChange(2);
            });
            eyeViewButton_4.onClick.AddListener(() =>
            {
                playButtonClickSound();
                eyeViewChange(3);
            });

            Exit();

            yield break;

            EyeViewButton.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.25f).SetEase(Ease.InOutBounce);
            animator.enabled = false;






            //             PlayButton.onClick.RemoveAllListeners(); // Clear previous button listeners.
            //             // Add a new listener to the play button to start the fan preview animation.
            //             PlayButton.onClick.AddListener(() =>
            //             {
            //                 playButtonClickSound(); // Play button click sound.
            //                 mono.StartCoroutine(startFanPreviewAnimation()); // Start the fan preview coroutine.
            //             });

            //             PlayButton.gameObject.transform.parent.gameObject.SetActive(true); // Make the play button visible.

            //Exit(); // Exit the state (commented out).
        }

        private void eyeViewChange()
        {
            // Vector3 currentPosition = new Vector3((float)Math.Round(animationCamera.transform.position.x, 3), (float)Math.Round(animationCamera.transform.position.y, 3), (float)Math.Round(animationCamera.transform.position.z, 3));
            // Vector3 currentRotation = animationCamera.transform.eulerAngles;
            // Vector3 targetPosition = default;
            // Vector3 targetRotation = default;
            // float animationTime = 0.5f;
            // for (int i = 0; i < eyeViewPositionsList.Count; i++)
            // {
            //     if (currentPosition == eyeViewPositionsList[i])
            //     {
            //         if (i == eyeViewPositionsList.Count - 1)
            //         {
            //             targetPosition = eyeViewPositionsList[0];
            //             targetRotation = eyeViewRotationsList[0];
            //         }
            //         else
            //         {
            //             targetPosition = eyeViewPositionsList[i + 1];
            //             targetRotation = eyeViewRotationsList[i + 1];
            //         }
            //     }
            // }

            // if (targetPosition != default && targetRotation != default)
            // {
            //     animationCamera.transform.DOMove(targetPosition, animationTime).SetEase(Ease.InOutSine);
            //     animationCamera.transform.DORotate(targetRotation, animationTime).SetEase(Ease.InOutSine);
            // }

            if (eyeViewButton_Group_Parent.activeSelf)
            {
                eyeViewButton_Group_Parent.SetActive(false);
            }
            else
            {
                eyeViewButton_Group_Parent.SetActive(true);
            }

        }

        private void eyeViewChange(int viewNumber)
        {
            Vector3 currentPosition = new Vector3((float)Math.Round(animationCamera.transform.position.x, 3), (float)Math.Round(animationCamera.transform.position.y, 3), (float)Math.Round(animationCamera.transform.position.z, 3));
            Vector3 currentRotation = animationCamera.transform.eulerAngles;
            Vector3 targetPosition = default;
            Vector3 targetRotation = default;
            float animationTime = 0.5f;

            targetPosition = eyeViewPositionsList[viewNumber];
            targetRotation = eyeViewRotationsList[viewNumber];


            if (targetPosition != default && targetRotation != default)
            {
                animationCamera.transform.DOMove(targetPosition, animationTime).SetEase(Ease.InOutSine);
                animationCamera.transform.DORotate(targetRotation, animationTime).SetEase(Ease.InOutSine);
            }

        }

        private IEnumerator eyeViewResetEnd()
        {
            animationCamera.transform.DOMove(eyeViewPositionsList[0], 0.5f).SetEase(Ease.InOutSine);
            animationCamera.transform.DORotate(eyeViewRotationsList[0], 0.5f).SetEase(Ease.InOutSine);

            yield return new WaitForSeconds(0.5f);

            FindCustom.Get("Part_1").gameObject.GetComponent<Animator>().enabled = true;

            // Transition to the next state: scenario1Phase1State.
            player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level3_Scenario1_Phase1_V2);

        }

        private void moveToPage2()
        {
            Page1.SetActive(false);
            //HandIconButton.gameObject.transform.parent.gameObject.SetActive(false);
            Exit();
        }

        // Coroutine to handle the fan preview animation sequence.
        IEnumerator startFanPreviewAnimation()
        {
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Check the language setting to play the correct voice-over.
            if (CommonScript.Languagesstr == "english")
            {
                // Find and play the English audio clip.
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Scenario_Question_Fan_Animation_VO")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                // Find and play the Hindi audio clip.
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Take a close look at the fan. Identify any areas that appear damaged or out of place.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
                //yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                // Find and play the Hindi audio clip.
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Scenario_Question_Fan_Animation_VO_Telugu")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
                //yield return new WaitForSeconds(waitTime);
            }

            // Find the animator for the fan.
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();

            PlayButton.gameObject.transform.parent.gameObject.SetActive(false); // Hide the play button.

            // Animate the UI background to hide.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f); // Wait for the animation to finish.


            audioClip = null;
            float waitAnimationTime = 0f;
            waitTime = 0f;

            // Trigger the animation to transition from point 1 to preview.
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", true);

            // Get the length of the animation clip to wait.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP1toPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime); // Wait for the animation to finish.
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", false); // Stop the animation.


            EdgeUI_BG.SetActive(false); // Hide the edge UI background.
            RightSideUI_BG.SetActive(false); // Hide the right side UI background.


            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Trigger the fan preview animation.
            animator.SetBool("Obj2_Lvl3_FanPreview", true);

            // Get the length of the animation clip to wait.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime); // Wait for the animation to finish.
            animator.SetBool("Obj2_Lvl3_FanPreview", false); // Stop the animation.




            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Trigger the animation to transition from preview back to point 1.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", true);

            // Get the length of the animation clip to wait.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewToP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime); // Wait for the animation to finish.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", false); // Stop the animation.


            // Show the appropriate buttons for the next phase.
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);

            // Animate the UI background to become visible.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f); // Wait for the animation to finish.



            Exit(); // Exit the current state.
        }

        // Coroutine to play a series of voice-overs with subtitles.
        private IEnumerator playVOinSeries()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Check language for English voice-overs.
            if (CommonScript.Languagesstr == "english")
            {
                // Play first English audio clip and show subtitle.
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("In the last module, we observed the following issues while doing visual inspection.", waitTime);
                yield return new WaitForSeconds(waitTime);

                // Play second English audio clip and show subtitle.
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5b_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Burn - This could be seen as discoloration, melted component or scorch marks.", waitTime);
                yield return new WaitForSeconds(waitTime);

                // Play third English audio clip and show subtitle.
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5c_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Crack - This is identified by visible fractures or splits on the fan blades or housing.", waitTime);
                yield return new WaitForSeconds(waitTime);

                // Play fourth English audio clip and show subtitle.
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5d_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Bend - Visibly deformation of the fan blade or structure.", waitTime);
                yield return new WaitForSeconds(waitTime);

            }
            // Check language for Hindi voice-overs.
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                // Play first Hindi audio clip and show subtitle.
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "In the last module, we observed the following issues while doing visual inspection")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("पिछले मॉड्यूल में, जब हमने पंखे को देखकर जाँच की, तो हमें ये समस्याएँ दिखीं।", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);

                // Play second Hindi audio clip and show subtitle.
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Burn - This could be seen as discoloration, melted component or scorch marks.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("जलना - यह रंग बदलने, हिस्सों के पिघलने या जलने के निशान से समझा जा सकता है।", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);

                // Play third Hindi audio clip and show subtitle.
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Crack - This is identified by visible fractures or splits on the fan blades or housing.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("दरार - यह पंखे की ब्लेड या बॉडी पर साफ दिखाई देने वाली टूट-फूट या दरार से पहचानी जाती है। ", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);

                // Play fourth Hindi audio clip and show subtitle.
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Bend - Visibly deformation of the fan blade or structure.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("टेढ़ापन - जब ब्लेड या पंखे का ढाँचा मुड़ा या टेढ़ा दिखे।", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);
            }


        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {


        }

        // Method called when exiting this state.
        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_IntroPreviewAnimation_V2");
            eyeViewButton_Group_Parent.SetActive(false);

            mono.StartCoroutine(eyeViewResetEnd());



        }

        // Method to play the button click sound.
        public void playButtonClickSound()
        {
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        // Asynchronous coroutine to play a button click sound and wait for it to finish.
        IEnumerator playButtonClickSoundAsync()
        {
            if (player.ButtonClickSound != null)
            {
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound); // Play the sound.
                yield return new WaitForSeconds(player.ButtonClickSound.length); // Wait for the sound to finish.
            }
            else
            {
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }

    }
}