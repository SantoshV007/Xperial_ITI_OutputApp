// Import necessary Unity and other libraries.
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
//using static UnityEditorInternal.VersionControl.ListControl;

namespace DesignPatterns.State
{
    // The main state machine class for Level 1, handling transitions between different game states.
    [Serializable]
    public class Obj2_Level1_StateMachine
    {
        // Property to get the current state of the state machine.
        public IState CurrentState { get; private set; }

        // Reference variables for various state objects.

        // State for uploading data.
        public UploadDataState uploadDataState;

        // States related to dismantling and reassembling the fan.
        public Obj2_Level1_Dismantle1_1_Animation1State Dismantle1_1Animation1;
        public Obj2_Level1_FanPart_Dismantle1_1State Fanpart_Dismantle1_1;
        public Obj2_Level1_reassembleFan_Animation1State ReassembleFan_Animation1;
        public Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimationState Fan_Repair_Animation1;
        public Obj2_Level1_safety_measure_breakerAnimation1State Safety_Measure_BreakerAnimation1;

        // States for different parts of the level's flow.
        public Obj2_Level1_IntroductionState introductionState;
        public Obj2_Level1_Animation1State animation1; /// Animatino of Line 5 from Xperial obj 2 storyboard.
        public Obj2_Level1_Animation2State animation2; /// Animatino of Line 6 to line 11 from Xperial obj 2 storyboard.
        public Obj2_Level1_Animation3State animation3; /// Animatino of Line 12 from Xperial obj 2 storyboard.
        public Obj2_Level1_Animation4State animation4; /// Animatino of Line 13 and 14 from Xperial obj 2 storyboard.
        public Obj2_Level1_Animation5State animation5; /// Animatino of Line 15 to 17 from Xperial obj 2 storyboard.
        public Obj2_Level1_BladeBendFix bladeBendFix; /// Animatino of Line 19 and 20 interaction from Xperial obj 2 storyboard.
        public Obj2_Level1_BladeBendFix_Animation1State bladeBendFixAnimation1; /// Animatino of Line 21 to 24 interaction from Xperial obj 2 storyboard.
        public Obj2_Level1_BladeBendFormativeIntro_Animation bladeBendFixFormativeIntroAnimation; /// Animatino of Line 24 from Xperial obj 2 storyboard.

        // States for formative assessment questions related to blade bend fixing.
        public Obj2_Level1_BladeBendFormativeCircuitPanel_Question bladeBendFixFormativeBreakerOff;
        public Obj2_Level1_BladeBendFormativeCleaningCloth_Question bladeBendFixCleaningClothQuestion;
        public Obj2_Level1_BladeBendFormativeRuler_Question bladeBendFixRulerQuestion;
        public Obj2_Level1_BladeBendFix_Question bladeBendFixQuestion;
        public Obj2_Level1_BladeBendFormativeRulerFix_Question bladeBendFixRulerFixQuestion;
        public Obj2_Level1_BladeBendFormativeCircuitPanelON_Question bladeBendFixFormativeBreakerOn;
        public Obj2_Level1_BladeBendFormativeFanWorkingCheck_Question bladeBendFixFanWorkingCheckQuestion;


        // States for crack fixing.
        public Obj2_Level1_CrackFixIntroduction crackFix_Introduction;
        public Obj2_Level1_CrackFix_Animation1 crackFix_Animation1;
        public Obj2_Level1_CrackFix_ToolSelection_Question crackFix_ToolSelection_Question;
        public Obj2_Level1_CrackFix_Animation2 crackFix_Animation2;
        public Obj2_Level1_CrackFix_Animation3 crackFix_Animation3;
        public Obj2_Level1_CrackFixRecapVideo crackFix_RecapVideo;
        public Obj2_Level1_CrackFix_Question crackFix_Question;
        public Obj2_Level1_CrackFix_Question_Banner crackFix_Question_Banner;

        // State for transitioning to the next level.
        public Obj2_Level1_TransitionTo_Level2 level1_transitionTo_Level2;

        // Event to notify other objects when the state has changed.
        public event Action<IState> stateChanged;

        // Constructor to initialize the state machine with a player controller reference.
        public Obj2_Level1_StateMachine(Obj2_Level1_PlayerController player)
        {
            // Initializes all the state objects.
            //this.uploadDataState = new UploadDataState(player);
            this.Dismantle1_1Animation1 = new Obj2_Level1_Dismantle1_1_Animation1State(player);
            this.Fanpart_Dismantle1_1 = new Obj2_Level1_FanPart_Dismantle1_1State(player);
            this.ReassembleFan_Animation1 = new Obj2_Level1_reassembleFan_Animation1State(player);
            this.Fan_Repair_Animation1 = new Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimationState(player);
            this.Safety_Measure_BreakerAnimation1 = new Obj2_Level1_safety_measure_breakerAnimation1State(player);
            this.introductionState = new Obj2_Level1_IntroductionState(player);
            this.animation1 = new Obj2_Level1_Animation1State(player);
            this.animation2 = new Obj2_Level1_Animation2State(player);
            this.animation3 = new Obj2_Level1_Animation3State(player);
            this.animation4 = new Obj2_Level1_Animation4State(player);
            this.animation5 = new Obj2_Level1_Animation5State(player);
            this.bladeBendFix = new Obj2_Level1_BladeBendFix(player);
            this.bladeBendFixAnimation1 = new Obj2_Level1_BladeBendFix_Animation1State(player);
            this.bladeBendFixFormativeIntroAnimation = new Obj2_Level1_BladeBendFormativeIntro_Animation(player);
            this.bladeBendFixFormativeBreakerOff = new Obj2_Level1_BladeBendFormativeCircuitPanel_Question(player);
            this.bladeBendFixCleaningClothQuestion = new Obj2_Level1_BladeBendFormativeCleaningCloth_Question(player);
            this.bladeBendFixRulerQuestion = new Obj2_Level1_BladeBendFormativeRuler_Question(player);
            this.bladeBendFixQuestion = new Obj2_Level1_BladeBendFix_Question(player);
            this.bladeBendFixRulerFixQuestion = new Obj2_Level1_BladeBendFormativeRulerFix_Question(player);
            this.bladeBendFixFormativeBreakerOn = new Obj2_Level1_BladeBendFormativeCircuitPanelON_Question(player);
            this.bladeBendFixFanWorkingCheckQuestion= new Obj2_Level1_BladeBendFormativeFanWorkingCheck_Question(player);
            this.crackFix_Introduction = new Obj2_Level1_CrackFixIntroduction(player);
            this.crackFix_Animation1 = new Obj2_Level1_CrackFix_Animation1(player);
            this.crackFix_ToolSelection_Question = new Obj2_Level1_CrackFix_ToolSelection_Question(player);
            this.crackFix_Animation2 = new Obj2_Level1_CrackFix_Animation2(player);
            this.crackFix_Animation3 = new Obj2_Level1_CrackFix_Animation3(player);
            this.crackFix_RecapVideo = new Obj2_Level1_CrackFixRecapVideo(player);
            this.crackFix_Question = new Obj2_Level1_CrackFix_Question(player);
            this.crackFix_Question_Banner = new Obj2_Level1_CrackFix_Question_Banner(player);
            this.level1_transitionTo_Level2 = new Obj2_Level1_TransitionTo_Level2(player);

        }

        // Sets the starting state of the state machine.
        public void Initialize(IState state)
        {
            CurrentState = state;
            state.Enter();

            // Invokes the stateChanged event to notify other objects.
            stateChanged?.Invoke(state);
        }

        // Exits the current state and transitions to a new state.
        public void TransitionTo(IState nextState)
        {
            CurrentState.Exit();
            CurrentState = nextState;
            nextState.Enter();

            // Invokes the stateChanged event to notify other objects.
            stateChanged?.Invoke(nextState);
        }

        // Allows the state machine to update the current state every frame.
        public void Update()
        {
            if (CurrentState != null)
            {
                CurrentState.Update();
            }
        }
    }
}