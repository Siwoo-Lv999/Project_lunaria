using Code.Systems.fsmSystem;
using UnityEngine;

namespace Code.Agent.Player.FSM
{
    public class AbstractPlayerState : AbstractState
    {
        protected PlayerController _player;

        protected const float Move_Threshold = 0.01f;
        
        public AbstractPlayerState(GameObject owner, StateSO stateData) : base(owner, stateData)
        {
            _player = owner.GetComponent<PlayerController>();
            Debug.Assert(_player != null, $"PlayerController is null");
        }

        public override void Enter()
        {
            //여기 애니메이션 실행.
        }
    }
}