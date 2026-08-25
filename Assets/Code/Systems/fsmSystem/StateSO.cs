using Code.Systems.HashDataSystem;
using UnityEngine;

namespace Code.Systems.fsmSystem
{
    [CreateAssetMenu(fileName = "new State", menuName = "FSM/State Data", order = 0)]
    public class StateSO : ScriptableObject
    {
        public string stateName;
        [Tooltip("예 Code.Agent.Player.FSM.State.PlayerIdleState, Assembly-CSharp")]
        public string className;
        public int stateIndex;
        public HashDataSO animHash;
    }
}