using System;
using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
//using static UnityEditorInternal.VersionControl.ListControl;

namespace DesignPatterns.State
{
    // handles
    [Serializable]
    public class Obj2_Level2_StateMachine
    {
        public IState CurrentState { get; private set; }

        // reference to the state objects

        public UploadDataState uploadDataState;

        public Obj2_Level2_IntroductionState introductionState;
        //public Obj2_Level2_BladeBendFormativeCircuitPanel_Question obj2_Level2_BladeBendFormativeCircuitPanel_Question;
        public Obj2_Level2_BladeBendFormativeFanSwitchBoard_Question obj2_Level2_BladeBendFormativeFanSwitchBoard_Question;
        public Obj2_Level2_BladeBendFormativeCleaningCloth_Question obj2_Level2_BladeBendFormativeCleaningCloth_Question;
        public Obj2_Level2_BladeBendFormativeRuler_Question obj2_Level2_BladeBendFormativeRuler_Question;
        public Obj2_Level2_BladeBendFix_Question obj2_Level2_BladeBendFix_Question;

        // event to notify other objects of the state change 
        public event Action<IState> stateChanged;

        // pass in necessary parameters into constructor 
        public Obj2_Level2_StateMachine(Obj2_Level2_PlayerController player)
        {
            this.introductionState = new Obj2_Level2_IntroductionState(player);
            //this.obj2_Level2_BladeBendFormativeCircuitPanel_Question = new Obj2_Level2_BladeBendFormativeCircuitPanel_Question(player);
            this.obj2_Level2_BladeBendFormativeFanSwitchBoard_Question = new Obj2_Level2_BladeBendFormativeFanSwitchBoard_Question(player);
            this.obj2_Level2_BladeBendFormativeCleaningCloth_Question = new Obj2_Level2_BladeBendFormativeCleaningCloth_Question(player);
            this.obj2_Level2_BladeBendFormativeRuler_Question = new Obj2_Level2_BladeBendFormativeRuler_Question(player);
            this.obj2_Level2_BladeBendFix_Question = new Obj2_Level2_BladeBendFix_Question(player);
        }

        // set the starting state
        public void Initialize(IState state)
        {
            CurrentState = state;
            state.Enter();

            // notify other objects that state has changed
            stateChanged?.Invoke(state);
        }

        // exit this state and enter another
        public void TransitionTo(IState nextState)
        {
            CurrentState.Exit();
            CurrentState = nextState;
            nextState.Enter();

            // notify other objects that state has changed
            stateChanged?.Invoke(nextState);
        }

        // allow the StateMachine to update this state
        public void Update()
        {
            if (CurrentState != null)
            {
                CurrentState.Update();
            }
        }
    }
}
