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
using IndianFontCorrector.ConvertLanguage;


namespace DesignPatterns.State
{
    public class Obj2_Level3_Scenario_Design3_Phase2 : IState
    {
        // Reference to the main player controller
        private Obj2_Level3_PlayerController player;

        // MonoBehaviour reference for coroutines
        MonoBehaviour mono;

        // Audio library for scenario 3
        AudioLibrary audioLibrary_S3;

        // Button to indicate everything is clear
        public Button AllClearButton;

        // Button to submit the answer
        public Button SubmitButton;
        // Button for MCQ option A
        public Button mcqOptionA_Button;
        // Button for MCQ option B
        public Button mcqOptionB_Button;
        // Button for MCQ option C
        public Button mcqOptionC_Button;
        // Button for MCQ option D
        public Button mcqOptionD_Button;

        // Game object for the question text
        public GameObject QuestionText;


        public GameObject Scenario_Design3Question1_UI;
        public GameObject Scenario_Design3_MCQOptions_UI;
        public Obj2_Level3_PlayerController.QuestionType currentQuestionType; // Current question type.

        // Constructor to initialize the state with a player reference
        public Obj2_Level3_Scenario_Design3_Phase2(Obj2_Level3_PlayerController player)
        {
            this.player = player;
            currentQuestionType = Obj2_Level3_PlayerController.QuestionType.MCQOnly;
            Obj2_Level3_PlayerController.QuestionStartStates.Add(this); // Add this state to the list of question start states.
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario_Design3_Phase2");

            // Find the Obj2_Level3_PlayerController in the scene, including inactive objects, and cast to MonoBehaviour
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Find the AudioLibrary in the scene
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            this.player.Scenario_Design3_Answer_MCQOptionA = false;
            this.player.Scenario_Design3_Answer_MCQOptionB = false;
            this.player.Scenario_Design3_Answer_MCQOptionC = false;
            this.player.Scenario_Design3_Answer_MCQOptionD = false;


            // Instantiate a custom finder object
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("MCQ_UI_V2_Canvas").SetActive(false);
            findCustom.findFirstGameObjectFromActiveScene("UI_BG_Canvas_Design3").SetActive(true);
            findCustom.findFirstGameObjectFromActiveScene("UI_BG_Canvas").SetActive(false);

            // Find and assign all button components from the active scene
            Scenario_Design3Question1_UI = findCustom.findFirstGameObjectFromActiveScene("Scenario_Design3Question1_UI");
            Scenario_Design3_MCQOptions_UI = findCustom.findFirstGameObjectFromActiveScene("Scenario_Design3_MCQ2Options_UI");


            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("Design3ScenarioNoMistakesButton").GetComponent<Button>();

            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("Design3ScenarioSubmitButton").GetComponent<Button>();

            Scenario_Design3_MCQOptions_UI.SetActive(true);
            Scenario_Design3Question1_UI.SetActive(true);
            AllClearButton.gameObject.SetActive(true);
            SubmitButton.gameObject.SetActive(true);

            // Find and assign all MCQ option button components
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_Design3_MCQ2_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_Design3_MCQ2_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_Design3_MCQ2_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_Design3_MCQ2_D_Button").GetComponent<Button>();


            mcqOptionA_Button.transform.GetChild(0).gameObject.SetActive(false);
            mcqOptionB_Button.transform.GetChild(0).gameObject.SetActive(false);
            mcqOptionC_Button.transform.GetChild(0).gameObject.SetActive(false);
            mcqOptionD_Button.transform.GetChild(0).gameObject.SetActive(false);

            mcqOptionA_Button.interactable = false;
            mcqOptionB_Button.interactable = false;
            mcqOptionC_Button.interactable = false;
            mcqOptionD_Button.interactable = false;
            // Find and assign question panel and text game objects

            QuestionText = findCustom.findFirstGameObjectFromActiveScene("Design3ScenarioQuestion_Text (TMP)");


            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);

            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            AllClearButton.interactable = false;
            SubmitButton.interactable = false;
            mcqOptionA_Button.gameObject.transform.localScale = Vector3.one;
            mcqOptionB_Button.gameObject.transform.localScale = Vector3.one;
            mcqOptionC_Button.gameObject.transform.localScale = Vector3.one;
            mcqOptionD_Button.gameObject.transform.localScale = Vector3.one;

            // Start the main coroutine for state process
            mono.StartCoroutine(stateProcess());


            // Disable the SimplePlayerController
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
            // Disable Android-specific controls if the platform is Android


        }

        // Main coroutine for the state's process flow
        IEnumerator stateProcess()
        {
            // Remove all listeners from all buttons to prevent multiple subscriptions


            AllClearButton.onClick.RemoveAllListeners();
            SubmitButton.onClick.RemoveAllListeners();
            mcqOptionA_Button.onClick.RemoveAllListeners();
            mcqOptionB_Button.onClick.RemoveAllListeners();
            mcqOptionC_Button.onClick.RemoveAllListeners();
            mcqOptionD_Button.onClick.RemoveAllListeners();

            // Wait for the animation to finish
            yield return new WaitForSeconds(0.5f);

            // Deactivate Edge UI, activate RightSide UI, and set button states

            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            if (CommonScript.Languagesstr == "Hindi")
            {
                string HindiText = "मुड़े हुए ब्लेड की मरम्मत में होने वाली सभी गलतियों को पहचानें। यदि सब कुछ ठीक लगे, तो No Mistakes पर टैप करें।";
                QuestionText.GetComponent<TextMeshProUGUI>().font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
                ConvertLang.SetLanguage(Language.Hindi);
                QuestionText.GetComponent<TextMeshProUGUI>().text = ConvertLang.Convert(HindiText);
            }
            else
            {
                // Update the question text
                QuestionText.GetComponent<TextMeshProUGUI>().text = "Spot all mistakes in this bent blade repair! Tap “No Mistakes” if all looks fine.";
            }
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(true);




            // Declare variables for audio clip and wait time
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Check the current language and load the appropriate audio clip
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "ScenarioDesign3Q1_VO")
                    {
                        audioClip = c;
                    }
                }
                // Play the English audio clip
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "ScenarioDesign3Q1_VO_Hindi")
                    {
                        audioClip = c;
                    }
                }
                // Play the English audio clip
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "ScenarioDesign3Q1_VO_Telugu")
                    {
                        audioClip = c;
                    }
                }
                // Play the English audio clip
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            yield return new WaitForSeconds(waitTime);
            mcqOptionA_Button.interactable = true;
            mcqOptionB_Button.interactable = true;
            mcqOptionC_Button.interactable = true;
            mcqOptionD_Button.interactable = true;
            AllClearButton.interactable = true;
            //else if (CommonScript.Languagesstr == "Hindi")
            //{
            //    audioClip = null;
            //    waitTime = 0f;
            //    foreach (AudioClip c in player.HindiVoiceOverClips)
            //    {
            //        if (c.name == "Select the appropriate solution to fix the issue. You may choose more than one if needed.")
            //        {
            //            audioClip = c;
            //        }
            //    }
            //    // Play the Hindi audio clip
            //    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //    //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
            //    // Wait for the audio to finish
            //    yield return new WaitForSeconds(waitTime);
            //}

            AllClearButton.onClick.AddListener(() =>
            {
                // Play a click sound and start the coroutine to submit the answer
                playButtonClickSound();
                mono.StartCoroutine(AllClearButtonClick());
            });

            SubmitButton.onClick.AddListener(() =>
            {
                // Play a click sound and start the coroutine to submit the answer
                playButtonClickSound();
                mono.StartCoroutine(submit());
            });
            // Add listeners to all MCQ option buttons
            mcqOptionA_Button.onClick.AddListener(() =>
            {
                // Play a click sound and call the click handler for option A
                playButtonClickSound();
                mcqOptionA_Click();
            });
            mcqOptionB_Button.onClick.AddListener(() =>
            {
                // Play a click sound and call the click handler for option B
                playButtonClickSound();
                mcqOptionB_Click();
            });
            mcqOptionC_Button.onClick.AddListener(() =>
            {
                // Play a click sound and call the click handler for option C
                playButtonClickSound();
                mcqOptionC_Click();
            });
            mcqOptionD_Button.onClick.AddListener(() =>
            {
                // Play a click sound and call the click handler for option D
                playButtonClickSound();
                mcqOptionD_Click();
            });


            //Exit();
        }


        // Method to transition to the next scenario


        // Coroutine to go back to the previous phase (Phase 1)
        public IEnumerator AllClearButtonClick()
        {
            audioLibrary_S3.stops3AudioClip();
            AllClearButton.onClick.RemoveAllListeners();
            SubmitButton.onClick.RemoveAllListeners();
            mcqOptionA_Button.onClick.RemoveAllListeners();
            mcqOptionB_Button.onClick.RemoveAllListeners();
            mcqOptionC_Button.onClick.RemoveAllListeners();
            mcqOptionD_Button.onClick.RemoveAllListeners();
            Scenario_Design3_MCQOptions_UI.SetActive(false);
            Scenario_Design3Question1_UI.SetActive(false);
            player.playerStateMachine.Initialize(player.playerStateMachine.Scenario_Design3_Q2_Feedback);

            yield return null;
        }

        // Method to enable interaction for radio buttons


        // Coroutine to handle the submission of answers
        public IEnumerator submit()
        {
            // Check all answers selected and store them.
            // storing answer for first scenario

            // Stop any currently playing audio clip
            audioLibrary_S3.stops3AudioClip();

            // Check the local scale of each MCQ button to determine if it was selected and store the result
            //if (mcqOptionA_Button.transform.localScale.x > 1f)
            //{
            //    player.Scenario_1_Answer_MCQOptionA = true;
            //}
            //else
            //{
            //    player.Scenario_1_Answer_MCQOptionA = false;
            //}

            //if (mcqOptionB_Button.transform.localScale.x > 1f)
            //{
            //    player.Scenario_1_Answer_MCQOptionB = true;
            //}
            //else
            //{
            //    player.Scenario_1_Answer_MCQOptionB = false;
            //}

            //if (mcqOptionC_Button.transform.localScale.x > 1f)
            //{
            //    player.Scenario_1_Answer_MCQOptionC = true;
            //}
            //else
            //{
            //    player.Scenario_1_Answer_MCQOptionC = false;
            //}

            //if (mcqOptionD_Button.transform.localScale.x > 1f)
            //{
            //    player.Scenario_1_Answer_MCQOptionD = true;
            //}
            //else
            //{
            //    player.Scenario_1_Answer_MCQOptionD = false;
            //}


            //// Remove all listeners from all buttons

            AllClearButton.onClick.RemoveAllListeners();


            SubmitButton.onClick.RemoveAllListeners();
            Scenario_Design3_MCQOptions_UI.SetActive(false);
            Scenario_Design3Question1_UI.SetActive(false);
            mcqOptionA_Button.onClick.RemoveAllListeners();
            mcqOptionB_Button.onClick.RemoveAllListeners();
            mcqOptionC_Button.onClick.RemoveAllListeners();
            mcqOptionD_Button.onClick.RemoveAllListeners();
            player.playerStateMachine.Initialize(player.playerStateMachine.Scenario_Design3_Q2_Feedback);

            // Return null to end the coroutine
            yield return null;
        }

        // Click handler for MCQ option A
        public void mcqOptionA_Click()
        {
            // Disable the button to prevent multiple clicks
            mcqOptionA_Button.interactable = false;

            // Check the current scale to determine if it should be scaled up or down
            if (!mcqOptionA_Button.transform.GetChild(0).gameObject.activeSelf)
            {
                this.player.Scenario_Design3_Answer_MCQOptionA = true;
                // Scale up the button and change its color with a bounce effect
                mcqOptionA_Button.transform.GetChild(0).gameObject.SetActive(true);
            }
            else
            {
                this.player.Scenario_Design3_Answer_MCQOptionA = false;
                mcqOptionA_Button.transform.GetChild(0).gameObject.SetActive(false);
            }

            // Re-enable the button
            mcqOptionA_Button.interactable = true;
            CheckSubmtBtnEnable();
        }

        // Click handler for MCQ option B
        public void mcqOptionB_Click()
        {
            // Disable the button to prevent multiple clicks
            mcqOptionB_Button.interactable = false;

            // Check the current scale to determine if it should be scaled up or down
            if (!mcqOptionB_Button.transform.GetChild(0).gameObject.activeSelf)
            {
                this.player.Scenario_Design3_Answer_MCQOptionB = true;
                mcqOptionB_Button.transform.GetChild(0).gameObject.SetActive(true);
            }
            else
            {
                this.player.Scenario_Design3_Answer_MCQOptionB = false;
                mcqOptionB_Button.transform.GetChild(0).gameObject.SetActive(false);
            }

            // Re-enable the button
            mcqOptionB_Button.interactable = true;
            CheckSubmtBtnEnable();
        }

        // Click handler for MCQ option C
        public void mcqOptionC_Click()
        {
            // Disable the button to prevent multiple clicks
            mcqOptionC_Button.interactable = false;

            // Check the current scale to determine if it should be scaled up or down
            if (!mcqOptionC_Button.transform.GetChild(0).gameObject.activeSelf)
            {
                this.player.Scenario_Design3_Answer_MCQOptionC = true;
                mcqOptionC_Button.transform.GetChild(0).gameObject.SetActive(true);
            }
            else
            {
                this.player.Scenario_Design3_Answer_MCQOptionC = false;
                mcqOptionC_Button.transform.GetChild(0).gameObject.SetActive(false);
            }

            // Re-enable the button
            mcqOptionC_Button.interactable = true;
            CheckSubmtBtnEnable();
        }

        // Click handler for MCQ option D
        public void mcqOptionD_Click()
        {
            // Disable the button to prevent multiple clicks
            mcqOptionD_Button.interactable = false;
            // Check the current scale to determine if it should be scaled up or down
            if (!mcqOptionD_Button.transform.GetChild(0).gameObject.activeSelf)
            {
                this.player.Scenario_Design3_Answer_MCQOptionD = true;
                mcqOptionD_Button.transform.GetChild(0).gameObject.SetActive(true);
            }
            else
            {
                this.player.Scenario_Design3_Answer_MCQOptionD = false;
                mcqOptionD_Button.transform.GetChild(0).gameObject.SetActive(false);
            }
            // Re-enable the button
            mcqOptionD_Button.interactable = true;
            CheckSubmtBtnEnable();
        }

        public void CheckSubmtBtnEnable()
        {
            if (!this.player.Scenario_Design3_Answer_MCQOptionA && !this.player.Scenario_Design3_Answer_MCQOptionB && !this.player.Scenario_Design3_Answer_MCQOptionC && !this.player.Scenario_Design3_Answer_MCQOptionD)
            {
                SubmitButton.interactable = false;
                AllClearButton.interactable = true;
            }
            else
            {
                SubmitButton.interactable = true;
                AllClearButton.interactable = false;
            }
        }


        public void resetMCQOptions()
        {
            // Resets the scale of MCQ option A button to its default size
            mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option A button to white
            mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option B button to its default size
            mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option B button to white
            mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option C button to its default size
            mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option C button to white
            mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option D button to its default size
            mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option D button to white
            mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {


        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario_Design3_Phase2");

            //player.playerStateMachine.Initialize(player.playerStateMachine.scenario2PreviewAnimationState);

        }
        public void playButtonClickSound()
        {
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        IEnumerator playButtonClickSoundAsync()
        {
            if (player.ButtonClickSound != null)
            {
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound);
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }
    }
}
