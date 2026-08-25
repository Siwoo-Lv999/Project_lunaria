using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Systems.fsmSystem
{
    public class StateMachine
    {
        public AbstractState CurrentState { get; private set; }

        private Dictionary<int, AbstractState> _stateDict;

        public StateMachine(GameObject owner, StateSO[] stateList)
        {
            _stateDict = new Dictionary<int, AbstractState>();

            foreach (StateSO state in stateList)
            {
                Type type = Type.GetType(state.className);
                Debug.Assert(type != null, $"{state.stateName}에 해당하는 클래스가 없습니다. {state.className}");
                AbstractState agentState = Activator.CreateInstance(type, owner, state) as AbstractState;
                
                _stateDict.Add(state.stateIndex, agentState);
            }
        }

        public void ChangeState(int stateIndex)
        {
            CurrentState?.Exit();
            AbstractState newState = _stateDict.GetValueOrDefault(stateIndex);
            Debug.Assert(newState != null, $"State is null. {stateIndex}");

            CurrentState = newState;
            CurrentState.Enter();
        }

        public void UpdateMachine() => CurrentState?.Update();
    }
}