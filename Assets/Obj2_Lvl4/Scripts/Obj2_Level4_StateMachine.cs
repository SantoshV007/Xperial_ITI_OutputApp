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
    public class Obj2_Level4_StateMachine
    {
        public IState CurrentState { get; private set; }   // Tracks the currently active state

        // References to the state objects
        public UploadDataState uploadDataState;                           // Handles data upload state

        public Obj2_Level4_IntroductionState introductionState;           // Introduction state




        // Event to notify other objects whenever a state change occurs
        public event Action<IState> stateChanged;

        // Constructor initializes all states with the player reference
        public Obj2_Level4_StateMachine(Obj2_Level4_PlayerController player)
        {
            this.introductionState = new Obj2_Level4_IntroductionState(player);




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
