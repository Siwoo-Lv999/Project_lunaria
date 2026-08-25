using UnityEngine;

namespace Code.Systems.fsmSystem
{
    [CreateAssetMenu(fileName = "State List", menuName = "FSM/State List", order = 0)]
    public class StateListSO : ScriptableObject
    {
        public StateSO[] states;
    }
}