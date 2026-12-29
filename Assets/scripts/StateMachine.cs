using System;
using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
//using static UnityEditorInternal.VersionControl.ListControl;

namespace DesignPatterns.State
{
    // This class implements a State Machine design pattern.
    [Serializable]
    public class StateMachine
    {
        // The current state of the state machine.
        public IState CurrentState { get; private set; }

        // A reference to the state objects.
       
        // A public field for the UploadDataState object.
        public UploadDataState uploadDataState;


        // A public field for the IntroductionState object.
        public IntroductionState introductionState;
        //public InspectionState_1 inspectionState_1;
        //public InspectionState_2 inspectionState_2;
        //public InspectionState_3 inspectionState_3;
        //public InspectionState_4 inspectionState_4;
        //public DummyState dummyState;
        //public PowerConnection_1 powerConnection_1;
        //public PowerConnection_2 powerConnection_2;
        //public PowerConnection_3 powerConnection_3;
        //public PowerConnection_4 powerConnection_4;
        //public CircuitBreaker_1 circuitBreaker_1;
        //public CircuitBreaker_2 circuitBreaker_2;
        //public CircuitBreaker_3 circuitBreaker_3;
        //public CircuitBreaker_4 circuitBreaker_4;
        //public CircuitBreaker_5 circuitBreaker_5;
        //public CircuitBreaker_6 circuitBreaker_6;
        //public CircuitBreaker_7 circuitBreaker_7;

        // An event to notify other objects when the state changes.
        public event Action<IState> stateChanged;

        // The constructor for the StateMachine class.
        public StateMachine(PlayerController player)
        {
           
            //this.uploadDataState = new UploadDataState(player);


            // Initializes the IntroductionState object.
            this.introductionState = new IntroductionState(player);
            //this.inspectionState_1 = new InspectionState_1(player);
            //this.inspectionState_2 = new InspectionState_2(player);
            //this.inspectionState_3 = new InspectionState_3(player);
            //this.inspectionState_4 = new InspectionState_4(player);
            //this.powerConnection_1 = new PowerConnection_1(player);
            //this.powerConnection_2 = new PowerConnection_2(player);
            //this.powerConnection_3 = new PowerConnection_3(player);
            //this.powerConnection_4 = new PowerConnection_4(player);
            //this.circuitBreaker_1 = new CircuitBreaker_1(player);
            //this.circuitBreaker_2 = new CircuitBreaker_2(player);
            //this.circuitBreaker_3 = new CircuitBreaker_3(player);
            //this.circuitBreaker_4 = new CircuitBreaker_4(player);
            //this.circuitBreaker_5 = new CircuitBreaker_5(player);
            //this.circuitBreaker_6 = new CircuitBreaker_6(player);
            //this.circuitBreaker_7 = new CircuitBreaker_7(player);


        }

        // Sets the initial state of the state machine.
        public void Initialize(IState state)
        {
            // Sets the current state.
            CurrentState = state;
            // Calls the Enter method of the new state.
            state.Enter();

            // Notifies subscribers that the state has changed.
            stateChanged?.Invoke(state);
        }

        // Transitions from the current state to a new state.
        public void TransitionTo(IState nextState)
        {
            // Calls the Exit method of the current state.
            CurrentState.Exit();
            // Updates the current state to the new state.
            CurrentState = nextState;
            // Calls the Enter method of the new state.
            nextState.Enter();

            // Notifies subscribers that the state has changed.
            stateChanged?.Invoke(nextState);
        }

        // Calls the Update method of the current state.
        public void Update()
        {
            // Checks if a current state exists.
            if (CurrentState != null)
            {
                // Calls the Update method of the current state.
                CurrentState.Update();
            }
        }
    }
}