using System;
using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
//using static UnityEditorInternal.VersionControl.ListControl;

namespace DesignPatterns.State
{
    // State machine that manages all states in Level 3
    [Serializable]
    public class Obj2_Level3_StateMachine
    {
        public IState CurrentState { get; private set; }   // Tracks the currently active state

        // References to the state objects
        public UploadDataState uploadDataState;                           // Handles data upload state

        public Obj2_Level3_IntroductionState introductionState;           // Introduction state
        public Obj2_Level3_IntroPreviewAnimation introPreviewAnimation;   // Preview animation for intro        
        public Obj2_Level3_Scenario1_Phase1 scenario1Phase1State;         // Scenario 1 - Phase 1
        public Obj2_Level3_Scenario1_Phase2 scenario1Phase2State;         // Scenario 1 - Phase 2
        public Obj2_Level3_Scenario2_PreviewAnimation scenario2PreviewAnimationState; // Scenario 2 preview animation
        public Obj2_Level3_Scenario2_Phase1 scenario2Phase1State;         // Scenario 2 - Phase 1
        public Obj2_Level3_Scenario2_Phase2 scenario2Phase2State;         // Scenario 2 - Phase 2
        public Obj2_Level3_Scenario_Result scenarioResultState;           // Handles scenario results
        public Obj2_Level3_Scenario_1_Feedback scenario1FeedbackState;    // Feedback state for Scenario 1
        public Obj2_Level3_Scenario_2_Feedback scenario2FeedbackState;    // Feedback state for Scenario 2
        public Obj2_Level3_Scenario2_IntroPreviewAnimation scenario2_IntroPreviewAnimation; // Intro preview for Scenario 2
        public Obj2_Level3_Scenario3_IntroPreviewAnimation scenario3_IntroPreviewAnimation; // Intro preview for Scenario 3
        public Obj2_Level3_Scenario3_Phase1 scenario3Phase1State;         // Scenario 3 - Phase 1
        public Obj2_Level3_Scenario3_Phase2 scenario3Phase2State;         // Scenario 3 - Phase 2
        public Obj2_Level3_Scenario_3_Feedback scenario3FeedbackState;    // Feedback state for Scenario 3
        public Obj2_Level3_MCQ_1 MCQ_1;                                   // MCQ state 1
        public Obj2_Level3_MCQ_2 MCQ_2;                                   // MCQ state 2
        public Obj2_Level3_MCQ_3 MCQ_3;                                   // MCQ state 3




        public Obj2_Level3_Scenario_Design3_LevelComplete Scenario_Design3_LevelComplete; // Level complete state
        public Obj2_Level3_Scenario_Design3_Phase1 ScenarioDesign3_Phase1; // Design 3 Phase 1 state
        public Obj2_Level3_Scenario_Design3_Phase2 ScenarioDesign3_Phase2; // Design 3 Phase 2 state
        public Obj2_Level3_Scenario_Design3_Phase3 ScenarioDesign3_Phase3; // Design 3 Feedback state
        public Obj2_Level3_Scenario_Design3_Q1_Feedback Scenario_Design3_Q1_Feedback; // Design 3 Q1 Feedback state
        public Obj2_Level3_Scenario_Design3_Q2_Feedback Scenario_Design3_Q2_Feedback; // Design 3 Q2 Feedback state
        public Obj2_Level3_Scenario_Design3_Q3_Feedback Scenario_Design3_Q3_Feedback; // Design 3 Q2 Feedback state





        public Obj2_Level3_IntroPreviewAnimation_V2 introPreviewAnimation_V2; // Alternate preview animation for intro
        public Obj2_Level3_Scenario1_Phase1_V2 obj2_Level3_Scenario1_Phase1_V2; // Alternate Scenario 1 - Phase 1
        public Obj2_Level3_Scenario1_Phase2_V2 obj2_Level3_Scenario1_Phase2_V2; // Alternate Scenario 1 - Phase 2
        public Obj2_Level3_Scenario_1_Feedback_V2 obj2_Level3_Scenario_1_Feedback_V2;
        public Obj2_Level3_Scenario2_PreviewAnimation_V2 obj2_Level3_Scenario2_PreviewAnimation_V2;
        public Obj2_Level3_Scenario2_Phase1_V2 obj2_Level3_Scenario2_Phase1_V2;
        public Obj2_Level3_Scenario2_Phase2_V2 obj2_Level3_Scenario2_Phase2_V2;
        public Obj2_Level3_Scenario_2_Feedback_V2 obj2_Level3_Scenario_2_Feedback_V2;
        public Obj2_Level3_Scenario3_PreviewAnimation_V2 obj2_Level3_Scenario3_PreviewAnimation_V2;
        public Obj2_Level3_Scenario3_Phase1_V2 obj2_Level3_Scenario3_Phase1_V2;
        public Obj2_Level3_Scenario3_Phase2_V2 obj2_Level3_Scenario3_Phase2_V2;
        public Obj2_Level3_Scenario_3_Feedback_V2 obj2_Level3_Scenario_3_Feedback_V2;
        public Obj2_Level3_Scenario4_Phase1_V2 obj2_Level3_Scenario4_Phase1_V2;
        public Obj2_Level3_Scenario4_Phase2_V2 obj2_Level3_Scenario4_Phase2_V2;
        public Obj2_Level3_Scenario_4_Feedback_V2 obj2_Level3_Scenario_4_Feedback_V2;
        public Obj2_Level3_Scenario5_Phase1_V2 obj2_Level3_Scenario5_Phase1_V2;
        public Obj2_Level3_Scenario5_Phase2_V2 obj2_Level3_Scenario5_Phase2_V2;
        public Obj2_Level3_Scenario_5_Feedback_V2 obj2_Level3_Scenario_5_Feedback_V2;
        public Obj2_Level3_TraversalReturn obj2_Level3_TraversalReturn; // Traversal page state





        // Event to notify other objects whenever a state change occurs
        public event Action<IState> stateChanged;

        // Constructor initializes all states with the player reference
        public Obj2_Level3_StateMachine(Obj2_Level3_PlayerController player)
        {
            this.introductionState = new Obj2_Level3_IntroductionState(player);
            this.introPreviewAnimation = new Obj2_Level3_IntroPreviewAnimation(player);
            this.scenario1Phase1State = new Obj2_Level3_Scenario1_Phase1(player);
            this.scenario1Phase2State = new Obj2_Level3_Scenario1_Phase2(player);
            this.scenario2PreviewAnimationState = new Obj2_Level3_Scenario2_PreviewAnimation(player);
            this.scenario2Phase1State = new Obj2_Level3_Scenario2_Phase1(player);
            this.scenario2Phase2State = new Obj2_Level3_Scenario2_Phase2(player);
            this.scenarioResultState = new Obj2_Level3_Scenario_Result(player);
            this.scenario1FeedbackState = new Obj2_Level3_Scenario_1_Feedback(player);
            this.scenario2FeedbackState = new Obj2_Level3_Scenario_2_Feedback(player);
            this.scenario2_IntroPreviewAnimation = new Obj2_Level3_Scenario2_IntroPreviewAnimation(player);
            this.scenario3_IntroPreviewAnimation = new Obj2_Level3_Scenario3_IntroPreviewAnimation(player);
            this.scenario3Phase1State = new Obj2_Level3_Scenario3_Phase1(player);
            this.scenario3Phase2State = new Obj2_Level3_Scenario3_Phase2(player);
            this.scenario3FeedbackState = new Obj2_Level3_Scenario_3_Feedback(player);

            this.MCQ_1 = new Obj2_Level3_MCQ_1(player);
            this.MCQ_2 = new Obj2_Level3_MCQ_2(player);
            this.MCQ_3 = new Obj2_Level3_MCQ_3(player);

            this.Scenario_Design3_LevelComplete = new Obj2_Level3_Scenario_Design3_LevelComplete(player);
            this.ScenarioDesign3_Phase1 = new Obj2_Level3_Scenario_Design3_Phase1(player);
            this.ScenarioDesign3_Phase2 = new Obj2_Level3_Scenario_Design3_Phase2(player);
            this.ScenarioDesign3_Phase3 = new Obj2_Level3_Scenario_Design3_Phase3(player);
            this.Scenario_Design3_Q1_Feedback = new Obj2_Level3_Scenario_Design3_Q1_Feedback(player);
            this.Scenario_Design3_Q2_Feedback = new Obj2_Level3_Scenario_Design3_Q2_Feedback(player);
            this.Scenario_Design3_Q3_Feedback = new Obj2_Level3_Scenario_Design3_Q3_Feedback(player);


            this.introPreviewAnimation_V2 = new Obj2_Level3_IntroPreviewAnimation_V2(player);
            this.obj2_Level3_Scenario1_Phase1_V2 = new Obj2_Level3_Scenario1_Phase1_V2(player);
            this.obj2_Level3_Scenario1_Phase2_V2 = new Obj2_Level3_Scenario1_Phase2_V2(player);
            this.obj2_Level3_Scenario_1_Feedback_V2 = new Obj2_Level3_Scenario_1_Feedback_V2(player);
            this.obj2_Level3_Scenario2_PreviewAnimation_V2 = new Obj2_Level3_Scenario2_PreviewAnimation_V2(player);
            this.obj2_Level3_Scenario2_Phase1_V2 = new Obj2_Level3_Scenario2_Phase1_V2(player);
            this.obj2_Level3_Scenario2_Phase2_V2 = new Obj2_Level3_Scenario2_Phase2_V2(player);
            this.obj2_Level3_Scenario_2_Feedback_V2 = new Obj2_Level3_Scenario_2_Feedback_V2(player);
            this.obj2_Level3_Scenario3_PreviewAnimation_V2 = new Obj2_Level3_Scenario3_PreviewAnimation_V2(player);
            this.obj2_Level3_Scenario3_Phase1_V2 = new Obj2_Level3_Scenario3_Phase1_V2(player);
            this.obj2_Level3_Scenario3_Phase2_V2 = new Obj2_Level3_Scenario3_Phase2_V2(player);
            this.obj2_Level3_Scenario_3_Feedback_V2 = new Obj2_Level3_Scenario_3_Feedback_V2(player);
            this.obj2_Level3_Scenario4_Phase1_V2 = new Obj2_Level3_Scenario4_Phase1_V2(player);
            this.obj2_Level3_Scenario4_Phase2_V2 = new Obj2_Level3_Scenario4_Phase2_V2(player);
            this.obj2_Level3_Scenario_4_Feedback_V2 = new Obj2_Level3_Scenario_4_Feedback_V2(player);
            this.obj2_Level3_Scenario5_Phase1_V2 = new Obj2_Level3_Scenario5_Phase1_V2(player);
            this.obj2_Level3_Scenario5_Phase2_V2 = new Obj2_Level3_Scenario5_Phase2_V2(player);
            this.obj2_Level3_Scenario_5_Feedback_V2 = new Obj2_Level3_Scenario_5_Feedback_V2(player);
            this.obj2_Level3_TraversalReturn = new Obj2_Level3_TraversalReturn(player);



        }

        // Sets the starting state of the state machine
        public void Initialize(IState state)
        {
            if (state == null)
            {
                return; // Exit if no state provided
            }

            CurrentState = state;   // Set current state
            state.Enter();          // Call Enter on the new state

            // Notify subscribers that the state has changed
            stateChanged?.Invoke(state);
        }

        // Exit the current state and enter the next one
        public void TransitionTo(IState nextState)
        {
            CurrentState.Exit();    // Call Exit on current state
            CurrentState = nextState; // Switch to next state
            nextState.Enter();      // Call Enter on next state

            // Notify subscribers about the state transition
            stateChanged?.Invoke(nextState);
        }

        // Updates the active state every frame
        public void Update()
        {
            if (CurrentState != null)
            {
                CurrentState.Update(); // Delegate update call to current state
            }
        }
    }
}
