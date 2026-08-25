using Code.Systems.fsmSystem;
using UnityEngine;

namespace Code.Agent.Player.FSM.State
{
    public class PlayerMoveState : ActionablePlayerState
    {
        public PlayerMoveState(GameObject owner, StateSO stateData) : base(owner, stateData)
        {
        }

        protected override bool OnUpdate()
        {
            Vector2 direction = _player.PlayerInput.InputDirection;

            if (direction.magnitude <= Move_Threshold)
            {
                _player.ChangeState(PlayerState.Idle);
                return false;
            }
            
            _player.Mover.SetMoveDir(direction);
            
            return true;
        }

        public override void Exit()
        {
            _player.Mover.StopImmediately();
            base.Exit();
        }
    }
}