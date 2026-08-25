using Code.Systems.fsmSystem;
using UnityEngine;

namespace Code.Agent.Player.FSM.State
{
    public class PlayerIdleState : ActionablePlayerState
    {
        public PlayerIdleState(GameObject owner, StateSO stateData) : base(owner, stateData)
        {
        }

        protected override bool OnUpdate()
        {
            Vector2 direction = _player.PlayerInput.InputDirection;

            if (direction.magnitude > Move_Threshold)
            {
                _player.ChangeState(PlayerState.Move);
                return false;
            }

            return true;
        }
    }
}