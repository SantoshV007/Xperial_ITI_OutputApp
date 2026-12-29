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
    public class Obj3_Level1_StateMachine
    {
        public IState CurrentState { get; private set; }

        // reference to the state objects       
        public Obj3_Level1_IntroductionState introductionState;
        public Obj3_Level1_ToolAnimation1State obj3_Level1_ToolAnimation1State;
        public Obj3_Level1_SelectObjectState obj3_Level1_SelectObjectState;
        public Obj3_Level1_EnterHouseState obj3_Level1_EnterHouseState;
        public Obj3_Level1_BurnmarkAnimationState obj3_Level1_BurnmarkAnimationState;
        public Obj3_Level1_Fan_Repair_Switchboard_VerificationAnimationState obj3_Level1_Fan_Repair_Switchboard_VerificationAnimationState;
        public Obj3_Level1_safety_measure_breakerAnimationState obj3_Level1_Safety_Measure_BreakerAnimationState;
        public Obj3_Level1_Technician_IntroductionState Obj3_Level1_Technician_IntroductionState;
        public Obj3_Level1_safetyToolAnimation1State obj3_Level1_SafetyToolAnimation1State;
        public Obj3_Level1_MotorFixing_TechnicianState obj3_Level1_MotorFixing_TechnicianState;
        public Obj3_Level1_MotorFixing_TechniciantraversalState obj3_Level1_MotorFixing_TechniciantraversalState;
        public Obj3_Level1_FanDismantle obj3_Level1_FanDismantle;

        // event to notify other objects of the state change 
        public event Action<IState> stateChanged;

        // pass in necessary parameters into constructor 
        public Obj3_Level1_StateMachine(Obj3_Level1_PlayerController player)
        {
            this.introductionState = new Obj3_Level1_IntroductionState(player);
            this.obj3_Level1_ToolAnimation1State = new Obj3_Level1_ToolAnimation1State(player);
            this.obj3_Level1_SelectObjectState = new Obj3_Level1_SelectObjectState(player);
            this.obj3_Level1_EnterHouseState = new Obj3_Level1_EnterHouseState(player);
            this.obj3_Level1_BurnmarkAnimationState = new Obj3_Level1_BurnmarkAnimationState(player);
            this.obj3_Level1_Fan_Repair_Switchboard_VerificationAnimationState = new Obj3_Level1_Fan_Repair_Switchboard_VerificationAnimationState(player);
            this.obj3_Level1_Safety_Measure_BreakerAnimationState = new Obj3_Level1_safety_measure_breakerAnimationState(player);
            this.Obj3_Level1_Technician_IntroductionState = new Obj3_Level1_Technician_IntroductionState(player);
            this.obj3_Level1_SafetyToolAnimation1State = new Obj3_Level1_safetyToolAnimation1State(player);
            this.obj3_Level1_MotorFixing_TechnicianState = new Obj3_Level1_MotorFixing_TechnicianState(player);
            this.obj3_Level1_MotorFixing_TechniciantraversalState = new Obj3_Level1_MotorFixing_TechniciantraversalState(player);
            this.obj3_Level1_FanDismantle = new Obj3_Level1_FanDismantle(player);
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
