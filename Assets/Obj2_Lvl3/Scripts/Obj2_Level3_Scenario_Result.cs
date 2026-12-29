using DG.Tweening; // Using the DG.Tweening library for animations.
using Suburb; // Using the Suburb namespace.
using System; // Using the System namespace.
using System.Collections; // Using the System.Collections namespace for Coroutines.
using System.Collections.Generic; // Using the System.Collections.Generic namespace.
using System.Threading.Tasks; // Using the System.Threading.Tasks namespace for async operations.
using TMPro; // Using the TextMesh Pro namespace for UI text.
using UnityEngine; // Using the UnityEngine namespace for core Unity functionalities.
using UnityEngine.Networking; // Using the UnityEngine.Networking namespace.
using UnityEngine.Playables; // Using the UnityEngine.Playables namespace.
using UnityEngine.UI; // Using the UnityEngine.UI namespace for UI components.
using UnityEngine.Video; // Using the UnityEngine.Video namespace for video playback.


namespace DesignPatterns.State // Defining the namespace for the State design pattern.
{
    public class Obj2_Level3_Scenario_Result : IState // Declaring the Obj2_Level3_Scenario_Result class, which implements the IState interface.
    {
        private Obj2_Level3_PlayerController player; // Reference to the player controller.
        public GameObject Intro_UIScreen; // Reference to the intro UI screen GameObject.
        public GameObject IntroVideo; // Reference to the intro video GameObject.
        public SimplePlayerController simplePlayerController; // Reference to the simple player controller.
        //public AudioSource audioSource; // Commented out reference to an AudioSource.
        public GameObject Intro_BtnClick; // Reference to the intro button click GameObject.
        MonoBehaviour mono; // Reference to a MonoBehaviour to start coroutines.
        private VideoPlayer videoPlayer; // Reference to the VideoPlayer component.
        public GameObject TransitionAnimation; // Reference to the transition animation GameObject.
        public GameObject Intro_Transations; // Reference to the intro transitions GameObject.
        //Leve1TemplateData TemplateData; // Commented out reference to Leve1TemplateData.
        private Camera fpsCamera; // Reference to the FPS camera.
        AudioLibrary audioLibrary_S3; // Reference to the AudioLibrary.
        public AudioClip IntroproblemstatementVO; // Reference to the intro problem statement audio clip.

        public Button PlayButton; // Reference to the Play button.
        public Button NextButton; // Reference to the Next button.
        public Button AllClearButton; // Reference to the All Clear button.
        public Button FanPreviewButton; // Reference to the Fan Preview button.
        public Button BackButton; // Reference to the Back button.
        public Button SubmitButton; // Reference to the Submit button.

        public GameObject mcqOptionsParent; // Reference to the parent GameObject of the MCQ options.
        public Button mcqOptionA_Button; // Reference to the MCQ Option A button.
        public Button mcqOptionB_Button; // Reference to the MCQ Option B button.
        public Button mcqOptionC_Button; // Reference to the MCQ Option C button.
        public Button mcqOptionD_Button; // Reference to the MCQ Option D button.
        public Button mcqOptionE_Button; // Reference to the MCQ Option E button.
        public Button mcqOptionF_Button; // Reference to the MCQ Option F button.
        public GameObject UI_Options_Visible_Position; // Reference to the visible position of the UI options.
        public GameObject UI_Options_Hide_Position; // Reference to the hidden position of the UI options.

        public GameObject EdgeUI_BG; // Reference to the Edge UI background.
        public GameObject RightSideUI_BG; // Reference to the Right Side UI background.
        public GameObject UI_BG_Visible_Position; // Reference to the visible position of the UI background.
        public GameObject UI_BG_Hide_Position; // Reference to the hidden position of the UI background.

        public GameObject QuestionPanel; // Reference to the Question Panel.
        public GameObject QuestionText; // Reference to the Question Text.

        public GameObject RadioButtonsParent; // Reference to the parent GameObject of the radio buttons.
        public Toggle RadioButton1; // Reference to Radio Button 1.
        public Toggle RadioButton2; // Reference to Radio Button 2.
        public Toggle RadioButton3; // Reference to Radio Button 3.
        public Toggle RadioButton4; // Reference to Radio Button 4.
        public Toggle RadioButton5; // Reference to Radio Button 5.
        public Toggle RadioButton6; // Reference to Radio Button 6.

        public GameObject TransitionImage; // Reference to the transition image.
        public GameObject TransitionFullCoverPoint; // Reference to the full cover point for the transition.
        public GameObject TransitionFullUncoverPoint; // Reference to the full uncover point for the transition.

        public GameObject ResultPage; // Reference to the Result Page.
        public GameObject Scenario_1_ResultText; // Reference to the result text for Scenario 1.
        public GameObject Scenario_2_ResultText; // Reference to the result text for Scenario 2.

        // pass in any parameters you need in the constructors
        public Obj2_Level3_Scenario_Result(Obj2_Level3_PlayerController player) // Constructor for the class.
        {
            this.player = player; // Assigning the player controller reference.
        }

        public void Enter() // The Enter method, called when the state is entered.
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario_Result"); // Logging the state entry.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include); // Finding and assigning the SimplePlayerController.
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include); // Finding and assigning the MonoBehaviour for coroutines.
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>(); // Finding and assigning the AudioLibrary.

            FindCustom findCustom = new FindCustom(); // Creating a new instance of FindCustom.

            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>(); // Finding and assigning the Play button.
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>(); // Finding and assigning the Next button.
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>(); // Finding and assigning the All Clear button.
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>(); // Finding and assigning the Fan Preview button.
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>(); // Finding and assigning the Back button.
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>(); // Finding and assigning the Submit button.

            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas"); // Finding and assigning the MCQ options parent.
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>(); // Finding and assigning MCQ Option A button.
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>(); // Finding and assigning MCQ Option B button.
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>(); // Finding and assigning MCQ Option C button.
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>(); // Finding and assigning MCQ Option D button.
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>(); // Finding and assigning MCQ Option E button.
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>(); // Finding and assigning MCQ Option F button.

            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point"); // Finding and assigning the visible position for options.
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point"); // Finding and assigning the hide position for options.

            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point"); // Finding and assigning the visible position for UI background.
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point"); // Finding and assigning the hide position for UI background.

            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG"); // Finding and assigning the Edge UI background.
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG"); // Finding and assigning the Right Side UI background.

            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI"); // Finding and assigning the Question Panel.
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)"); // Finding and assigning the Question Text.

            //EdgeUI_BG.SetActive(true); // Commented out code to set EdgeUI_BG active.
            //RightSideUI_BG.SetActive(false); // Commented out code to set RightSideUI_BG inactive.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f); // Immediately moving the Edge UI background to the visible position.

            //mcqOptionsParent.SetActive(false); // Commented out code to set MCQ options parent inactive.

            //PlayButton.gameObject.transform.parent.gameObject.SetActive(false); // Commented out code to set Play button parent inactive.
            //NextButton.gameObject.transform.parent.gameObject.SetActive(true); // Commented out code to set Next button parent active.
            //AllClearButton.gameObject.transform.parent.gameObject.SetActive(true); // Commented out code to set All Clear button parent active.
            //FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true); // Commented out code to set Fan Preview button parent active.
            //BackButton.gameObject.transform.parent.gameObject.SetActive(false); // Commented out code to set Back button parent inactive.
            //SubmitButton.gameObject.transform.parent.gameObject.SetActive(false); // Commented out code to set Submit button parent inactive.

            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas"); // Finding and assigning the radio buttons parent.
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>(); // Finding and assigning Radio Button 1.
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>(); // Finding and assigning Radio Button 2.
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>(); // Finding and assigning Radio Button 3.
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>(); // Finding and assigning Radio Button 4.
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>(); // Finding and assigning Radio Button 5.
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>(); // Finding and assigning Radio Button 6.

            //RadioButtonsParent.SetActive(true); // Commented out code to set Radio buttons parent active.


            TransitionImage = findCustom.findFirstGameObjectFromActiveScene("TransitionScreen"); // Finding and assigning the transition image.
            TransitionFullCoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullCover_Point"); // Finding and assigning the transition full cover point.
            TransitionFullUncoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullUncover_Point"); // Finding and assigning the transition full uncover point.

            ResultPage = findCustom.findFirstGameObjectFromActiveScene("Result_UI"); // Finding and assigning the Result Page.
            Scenario_1_ResultText = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_Result_Text"); // Finding and assigning the Scenario 1 result text.
            Scenario_2_ResultText = findCustom.findFirstGameObjectFromActiveScene("Scenario_2_Result_Text"); // Finding and assigning the Scenario 2 result text.

            mono.StartCoroutine(stateProcess()); // Starting the stateProcess coroutine.


            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false; // Disabling the SimplePlayerController.
#if PLATFORM_ANDROID && !UNITY_EDITOR // Preprocessor directive for Android platform and not in the Unity editor.
            simplePlayerController.AndroidArrowObj.SetActive(false); // Disabling the Android arrow object.
           Debug.Log("Android Controls Off!"); // Logging that Android controls are off.
#endif

        }

        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText) // Coroutine to reveal text character by character.
        {
            text.text = ""; // Clearing the text initially.

            String[] originalString = originalText.Split(" "); // Splitting the original text into an array of words.
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length; // Calculating the time to wait between revealing each word.
            var numCharsRevealed = 0; // Initializing the counter for revealed words.
            while (numCharsRevealed < originalString.Length) // Looping until all words are revealed.
            {
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/; // Appending the next word to the text.
                ++numCharsRevealed; // Incrementing the counter.
                yield return new WaitForSeconds(revealTimerPerCharacter); // Waiting for the calculated duration.
            }

        }

        IEnumerator stateProcess() // Coroutine for the main state process.
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>(); // Finding the Animator component on "Part_1".


            QuestionText.GetComponent<TextMeshProUGUI>().text = "Identify and select any part(s) of the fan that appear to be damaged or out of place. If everything looks fine, click on 'All Clear'."; // Setting the question text.

            Scenario_1_ResultText.GetComponent<TextMeshProUGUI>().text = "Scenario 1 : "; // Initializing the result text for Scenario 1.
            Scenario_2_ResultText.GetComponent<TextMeshProUGUI>().text = "Scenario 2 : "; // Initializing the result text for Scenario 2.

            if (player.Scenario_1_Answer_MCQOptionA == false && // Checking if all MCQ options for Scenario 1 are false.
               player.Scenario_1_Answer_MCQOptionB == false &&
       player.Scenario_1_Answer_MCQOptionC == false &&
       player.Scenario_1_Answer_MCQOptionD == false &&
       player.Scenario_1_Answer_MCQOptionE == false &&
       player.Scenario_1_Answer_MCQOptionF == false &&
       player.Scenario_1_Answer_RadioButton1 == false && // Checking if all radio buttons for Scenario 1 are false.
               player.Scenario_1_Answer_RadioButton2 == false &&
       player.Scenario_1_Answer_RadioButton3 == false &&
       player.Scenario_1_Answer_RadioButton4 == false &&
       player.Scenario_1_Answer_RadioButton5 == false &&
       player.Scenario_1_Answer_RadioButton6 == false)
            {
                Scenario_1_ResultText.GetComponent<TextMeshProUGUI>().text += "Correct"; // If all are false, the answer is "Correct".
            }
            else
            {
                Scenario_1_ResultText.GetComponent<TextMeshProUGUI>().text += "Wrong"; // Otherwise, the answer is "Wrong".
            }

            if (player.Scenario_2_Answer_MCQOptionA == true && // Checking if MCQ Option A for Scenario 2 is true.
                     player.Scenario_2_Answer_MCQOptionB == false && // Checking if MCQ Option B for Scenario 2 is false.
                     player.Scenario_2_Answer_MCQOptionC == false && // Checking if MCQ Option C for Scenario 2 is false.
                     player.Scenario_2_Answer_MCQOptionD == false && // Checking if MCQ Option D for Scenario 2 is false.
                     player.Scenario_2_Answer_MCQOptionE == true && // Checking if MCQ Option E for Scenario 2 is true.
                     player.Scenario_2_Answer_MCQOptionF == false && // Checking if MCQ Option F for Scenario 2 is false.
                     player.Scenario_2_Answer_RadioButton1 == false && // Checking if Radio Button 1 for Scenario 2 is false.
                     player.Scenario_2_Answer_RadioButton2 == true && // Checking if Radio Button 2 for Scenario 2 is true.
                     player.Scenario_2_Answer_RadioButton3 == true && // Checking if Radio Button 3 for Scenario 2 is true.
                     player.Scenario_2_Answer_RadioButton4 == false && // Checking if Radio Button 4 for Scenario 2 is false.
                     player.Scenario_2_Answer_RadioButton5 == false && // Checking if Radio Button 5 for Scenario 2 is false.
                     player.Scenario_2_Answer_RadioButton6 == false) // Checking if Radio Button 6 for Scenario 2 is false.
            {
                Scenario_2_ResultText.GetComponent<TextMeshProUGUI>().text += "Correct"; // If the specific combination of answers is correct, set the result to "Correct".
            }
            else
            {
                Scenario_2_ResultText.GetComponent<TextMeshProUGUI>().text += "Wrong"; // Otherwise, set the result to "Wrong".
            }

            ResultPage.SetActive(true); // Activating the Result Page.

            yield return null; // Waiting for the next frame.
        }

        IEnumerator startFanPreviewAnimation() // Coroutine to handle the fan preview animation.
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>(); // Finding the Animator component on "Part_1".

            disableRadioButtonsInteraction(); // Disabling interaction with the radio buttons.
            RadioButtonsParent.SetActive(false); // Hiding the radio buttons parent.

            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.InOutBounce); // Animating the Fan Preview button to scale down to zero.
            yield return new WaitForSeconds(0.5f); // Waiting for the animation to finish.
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false); // Hiding the Fan Preview button parent.

            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f); // Animating the Edge UI background to the hide position.
            yield return new WaitForSeconds(0.5f); // Waiting for the animation to finish.


            AudioClip audioClip = null; // Declaring an audio clip variable.
            float waitAnimationTime = 0f; // Declaring a variable for animation wait time.
            float waitTime = 0f; // Declaring a general wait time variable.

            animator.SetBool("Obj2_Lvl3_FanP1toPreview", true); // Setting the "Obj2_Lvl3_FanP1toPreview" boolean in the animator to true.

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips) // Looping through all animation clips in the animator.
            {
                if (clip.name == "Obj2_Lvl3_FanP1toPreview") // Checking for the specific animation clip.
                {
                    waitAnimationTime = clip.length; // Getting the length of the animation clip.
                }
            }

            yield return new WaitForSeconds(waitAnimationTime); // Waiting for the duration of the animation.
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", false); // Setting the boolean back to false.


            EdgeUI_BG.SetActive(false); // Hiding the Edge UI background.
            RightSideUI_BG.SetActive(false); // Hiding the Right Side UI background.


            audioClip = null; // Resetting the audio clip variable.
            waitAnimationTime = 0f; // Resetting the animation wait time.
            waitTime = 0f; // Resetting the general wait time.

            animator.SetBool("Obj2_Lvl3_FanPreview", true); // Setting the "Obj2_Lvl3_FanPreview" boolean to true.

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips) // Looping through animation clips.
            {
                if (clip.name == "Obj2_Lvl3_FanPreview") // Checking for the fan preview animation clip.
                {
                    waitAnimationTime = clip.length; // Getting the length of the animation.
                }
            }

            yield return new WaitForSeconds(waitAnimationTime); // Waiting for the animation to finish.
            animator.SetBool("Obj2_Lvl3_FanPreview", false); // Setting the boolean back to false.




            audioClip = null; // Resetting the audio clip.
            waitAnimationTime = 0f; // Resetting the animation wait time.
            waitTime = 0f; // Resetting the general wait time.

            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", true); // Setting the "Obj2_Lvl3_FanPreviewToP1" boolean to true.

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips) // Looping through animation clips.
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewToP1") // Checking for the preview to P1 animation clip.
                {
                    waitAnimationTime = clip.length; // Getting the length of the animation.
                }
            }

            yield return new WaitForSeconds(waitAnimationTime); // Waiting for the animation to finish.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", false); // Setting the boolean back to false.

            EdgeUI_BG.SetActive(true); // Activating the Edge UI background.
            RightSideUI_BG.SetActive(false); // Deactivating the Right Side UI background.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f); // Animating the Edge UI background to the visible position.
            yield return new WaitForSeconds(0.5f); // Waiting for the animation to finish.

            RadioButtonsParent.SetActive(true); // Activating the radio buttons parent.


            FanPreviewButton.onClick.RemoveAllListeners(); // Removing all listeners from the Fan Preview button.

            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true); // Activating the Fan Preview button parent.
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InOutBounce); // Animating the Fan Preview button to scale up to its original size.
            yield return new WaitForSeconds(0.5f); // Waiting for the animation to finish.

            FanPreviewButton.onClick.AddListener(() => // Adding a new listener to the Fan Preview button.
            {
                mono.StartCoroutine(startFanPreviewAnimation()); // Starting the coroutine again when the button is clicked.
            });


            RadioButtonsParent.SetActive(true); // Activating the radio buttons parent again.
            enableRadioButtonsInteraction(); // Enabling interaction with the radio buttons.
        }

        public void gotoNextScenario() // Method to transition to the next scenario.
        {
            //player.playerStateMachine.TransitionTo(player.playerStateMachine.introductionState); // Commented out code to transition to another state.
        }

        public void enableRadioButtonsInteraction() // Method to enable interaction for all radio buttons.
        {
            RadioButton1.interactable = true; // Making Radio Button 1 interactable.
            RadioButton2.interactable = true; // Making Radio Button 2 interactable.
            RadioButton3.interactable = true; // Making Radio Button 3 interactable.
            RadioButton4.interactable = true; // Making Radio Button 4 interactable.
            RadioButton5.interactable = true; // Making Radio Button 5 interactable.
            RadioButton6.interactable = true; // Making Radio Button 6 interactable.
        }

        public void disableRadioButtonsInteraction() // Method to disable interaction for all radio buttons.
        {
            RadioButton1.interactable = false; // Making Radio Button 1 non-interactable.
            RadioButton2.interactable = false; // Making Radio Button 2 non-interactable.
            RadioButton3.interactable = false; // Making Radio Button 3 non-interactable.
            RadioButton4.interactable = false; // Making Radio Button 4 non-interactable.
            RadioButton5.interactable = false; // Making Radio Button 5 non-interactable.
            RadioButton6.interactable = false; // Making Radio Button 6 non-interactable.
        }

        public void resetRadioButtons() // Method to reset all radio button toggles to off.
        {
            RadioButton1.isOn = false; // Setting Radio Button 1 state to off.
            RadioButton2.isOn = false; // Setting Radio Button 2 state to off.
            RadioButton3.isOn = false; // Setting Radio Button 3 state to off.
            RadioButton4.isOn = false; // Setting Radio Button 4 state to off.
            RadioButton5.isOn = false; // Setting Radio Button 5 state to off.
            RadioButton6.isOn = false; // Setting Radio Button 6 state to off.
        }

        // per-frame logic, include condition to transition to a new state
        public void Update() // The Update method, called every frame.
        {

            if (RadioButton1.isOn || RadioButton2.isOn || RadioButton3.isOn || RadioButton4.isOn || // Checking if any of the radio buttons are on.
                     RadioButton5.isOn || RadioButton6.isOn)
            {
                NextButton.gameObject.transform.parent.gameObject.SetActive(true); // If any are on, activate the Next button.
            }
            else
            {
                NextButton.gameObject.transform.parent.gameObject.SetActive(false); // Otherwise, deactivate the Next button.
            }

        }

        public void Exit() // The Exit method, called when the state is exited.
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario_Result"); // Logging the state exit.

            player.playerStateMachine.Initialize(player.playerStateMachine.scenario2Phase2State); // Transitioning to the scenario2Phase2State.

        }



        private GameObject FindFirstGameObject(string name) // Helper method to find the first GameObject with a given name.
        {
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true); // Finding all transforms, including inactive ones.

            foreach (Transform t in transforms) // Looping through all found transforms.
            {
                if (t.name == name) // Checking if the transform's name matches the given name.
                {
                    return t.gameObject; // Returning the GameObject if a match is found.
                }
            }

            return null; // Returning null if no GameObject is found.
        }
    }
}