using DG.Tweening;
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
using UnityEngine.Video;


namespace DesignPatterns.State
{
    public class Obj2_Level3_Scenario2_PreviewAnimation : IState
    {
        private Obj2_Level3_PlayerController player;
        public GameObject Intro_UIScreen;
        public GameObject IntroVideo;
        public SimplePlayerController simplePlayerController;
        //public AudioSource audioSource;
        public GameObject Intro_BtnClick;
        MonoBehaviour mono;
        private VideoPlayer videoPlayer;
        public GameObject TransitionAnimation;
        public GameObject Intro_Transations;
        //Leve1TemplateData TemplateData;
        private Camera fpsCamera;
        AudioLibrary audioLibrary_S3;
        public AudioClip IntroproblemstatementVO;

        public Button PlayButton;
        public Button NextButton;
        public Button AllClearButton;
        public Button FanPreviewButton;
        public Button BackButton;
        public Button SubmitButton;

        public GameObject mcqOptionsParent;
        public Button mcqOptionA_Button;
        public Button mcqOptionB_Button;
        public Button mcqOptionC_Button;
        public Button mcqOptionD_Button;
        public Button mcqOptionE_Button;
        public Button mcqOptionF_Button;
        public GameObject UI_Options_Visible_Position;
        public GameObject UI_Options_Hide_Position;

        public GameObject EdgeUI_BG;
        public GameObject RightSideUI_BG;
        public GameObject UI_BG_Visible_Position;
        public GameObject UI_BG_Hide_Position;

        public GameObject QuestionPanel;
        public GameObject QuestionText;

        public GameObject RadioButtonsParent;
        public Toggle RadioButton1;
        public Toggle RadioButton2;
        public Toggle RadioButton3;
        public Toggle RadioButton4;
        public Toggle RadioButton5;
        public Toggle RadioButton6;

        // pass in any parameters you need in the constructors
        public Obj2_Level3_Scenario2_PreviewAnimation(Obj2_Level3_PlayerController player)
        {
            // Assigns the player controller instance to the local variable
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            // Logs a message when the state is entered
            Debug.Log("Entering Obj2_Level3_Scenario2_PreviewAnimation");
            // Finds the SimplePlayerController component, including inactive objects
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds the Obj2_Level3_PlayerController component, including inactive objects, and assigns it to the MonoBehaviour variable
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds the AudioLibrary component
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            // Creates a new instance of FindCustom to find game objects
            FindCustom findCustom = new FindCustom();

            // Finds and assigns the Play button
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            // Finds and assigns the Next button
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            // Finds and assigns the All Clear button
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            // Finds and assigns the Fan Preview button
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            // Finds and assigns the Back button
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            // Finds and assigns the Submit button
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();

            // Finds and assigns the parent object for MCQ options
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            // Finds and assigns MCQ option A button
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            // Finds and assigns MCQ option B button
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            // Finds and assigns MCQ option C button
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            // Finds and assigns MCQ option D button
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            // Finds and assigns MCQ option E button
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            // Finds and assigns MCQ option F button
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            // Finds and assigns the visible position for UI options
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            // Finds and assigns the hidden position for UI options
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            // Finds and assigns the visible position for UI backgrounds
            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            // Finds and assigns the hidden position for UI backgrounds
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            // Finds and assigns the Edge UI background
            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            // Finds and assigns the Right Side UI background
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            // Finds and assigns the Question Panel
            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            // Finds and assigns the Question Text
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");

            // Activates the Edge UI background
            EdgeUI_BG.SetActive(true);
            // Deactivates the Right Side UI background
            RightSideUI_BG.SetActive(false);
            // Immediately moves the Edge UI background to the visible position
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            // Deactivates the MCQ options parent object
            mcqOptionsParent.SetActive(false);

            // Deactivates the parent object of the Play button
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Deactivates the parent object of the Next button
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Deactivates the parent object of the All Clear button
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Deactivates the parent object of the Fan Preview button
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Deactivates the parent object of the Back button
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Deactivates the parent object of the Submit button
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Finds and assigns the Radio Buttons parent object
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            // Finds and assigns Radio Button 1
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>();
            // Finds and assigns Radio Button 2
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>();
            // Finds and assigns Radio Button 3
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>();
            // Finds and assigns Radio Button 4
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>();
            // Finds and assigns Radio Button 5
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>();
            // Finds and assigns Radio Button 6
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>();


            // Starts the state process coroutine
            mono.StartCoroutine(stateProcess());


            // Disables the SimplePlayerController component
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Deactivates Android-specific controls
            simplePlayerController.AndroidArrowObj.SetActive(false);
            // Logs a message indicating Android controls are off
           Debug.Log("Android Controls Off!");
#endif

        }

        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            // Clears the text field
            text.text = "";

            // Splits the original string into an array of words
            String[] originalString = originalText.Split(" ");
            // Calculates the time to wait before revealing each word
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            // Initializes a counter for revealed characters
            var numCharsRevealed = 0;
            // Loop that continues until all words have been revealed
            while (numCharsRevealed < originalString.Length)
            {
                // Appends the next word to the text field with a space
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                // Increments the counter
                ++numCharsRevealed;
                // Waits for the calculated duration before the next word is revealed
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }
            
        }

        IEnumerator stateProcess()
        {
            //Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            //QuestionText.GetComponent<TextMeshProUGUI>().text = "Identify and select any part(s) of the fan that appear to be damaged or out of place. If everything looks fine, click on 'All Clear'.";

            //AudioClip audioClip = null;
            //float waitAnimationTime = 0f;
            //float waitTime = 0f;

            //animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", true);
            
            //foreach(AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            //{
            //    if(clip.name == "Obj2_Lvl3_FanPreviewCameraPosition")
            //    {
            //        waitAnimationTime = clip.length;
            //    }
            //}

            //yield return new WaitForSeconds(waitAnimationTime);
            //animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", false);


            //PlayButton.onClick.RemoveAllListeners();
            //PlayButton.onClick.AddListener(() =>
            //{
                // Starts the fan preview animation coroutine
                mono.StartCoroutine(startFanPreviewAnimation());
            //});

            //PlayButton.gameObject.transform.parent.gameObject.SetActive(true);

            // Returns control for a single frame
            yield return null;

            //Exit();
        }

        IEnumerator startFanPreviewAnimation()
        {
            // Finds the animator component on the "Part_1" game object
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            // Disables interaction with the radio buttons
            disableRadioButtonsInteraction();
            // Deactivates the parent object of the radio buttons
            RadioButtonsParent.SetActive(false);

            // Deactivates the parent object of the Play button
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Moves the Edge UI background to a hidden position over 0.5 seconds
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // Waits for 0.5 seconds
            yield return new WaitForSeconds(0.5f);
                        

            // Initializes variables for audio and animation timing
            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Sets the animator boolean to start the fan preview animation from position 1
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", true);

            // Finds the length of the "Obj2_Lvl3_FanP1toPreview" animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP1toPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the duration of the animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", false);


            // Deactivates the Edge UI background
            EdgeUI_BG.SetActive(false);
            // Deactivates the Right Side UI background
            RightSideUI_BG.SetActive(false);


            // Re-initializes variables
            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Sets the animator boolean to start the main fan preview animation
            animator.SetBool("Obj2_Lvl3_FanPreview", true);

            // Finds the length of the "Obj2_Lvl3_FanPreview" animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the duration of the animation
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean
            animator.SetBool("Obj2_Lvl3_FanPreview", false);




            // Re-initializes variables
            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Sets the animator boolean to start the animation to return to position 1
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", true);

            // Finds the length of the "Obj2_Lvl3_FanPreviewToP1" animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewToP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the duration of the animation
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", false);


            // Deactivates the parent of the Next button
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Activates the parent of the All Clear button
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            // Activates the parent of the Fan Preview button
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);

            

            // Activates the Edge UI background
            EdgeUI_BG.SetActive(true);
            // Deactivates the Right Side UI background
            RightSideUI_BG.SetActive(false);
            // Moves the Edge UI background to the visible position over 0.5 seconds
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            // Waits for 0.5 seconds
            yield return new WaitForSeconds(0.5f);

            // Activates the radio buttons parent object
            RadioButtonsParent.SetActive(true);

            // Enables interaction with the radio buttons
            enableRadioButtonsInteraction();

            // Calls the Exit method to transition to the next state
            Exit();
        }

        public void enableRadioButtonsInteraction()
        {
            // Enables interaction for RadioButton1
            RadioButton1.interactable = true;
            // Enables interaction for RadioButton2
            RadioButton2.interactable = true;
            // Enables interaction for RadioButton3
            RadioButton3.interactable = true;
            // Enables interaction for RadioButton4
            RadioButton4.interactable = true;
            // Enables interaction for RadioButton5
            RadioButton5.interactable = true;
            // Enables interaction for RadioButton6
            RadioButton6.interactable = true;
        }

        public void disableRadioButtonsInteraction()
        {
            // Disables interaction for RadioButton1
            RadioButton1.interactable = false;
            // Disables interaction for RadioButton2
            RadioButton2.interactable = false;
            // Disables interaction for RadioButton3
            RadioButton3.interactable = false;
            // Disables interaction for RadioButton4
            RadioButton4.interactable = false;
            // Disables interaction for RadioButton5
            RadioButton5.interactable = false;
            // Disables interaction for RadioButton6
            RadioButton6.interactable = false;
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            

        }

        public void Exit()
        {
            // code that runs when we exit the state
            // Logs a message when the state is exited
            Debug.Log("Exiting Obj2_Level3_Scenario2_PreviewAnimation");

            // Initializes the player's state machine to the next state, scenario2Phase1State
            player.playerStateMachine.Initialize(player.playerStateMachine.scenario2Phase1State);

        }
        
        
        
        private GameObject FindFirstGameObject(string name)
        {
            // Finds all Transform components in the scene, including inactive objects
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            // Iterates through all found transforms
            foreach (Transform t in transforms)
            {
                // Checks if the transform's game object name matches the provided name
                if (t.name == name)
                {
                    // Returns the game object if a match is found
                    return t.gameObject;
                }
            }

            // Returns null if no game object with the specified name is found
            return null;
        }
    }
}