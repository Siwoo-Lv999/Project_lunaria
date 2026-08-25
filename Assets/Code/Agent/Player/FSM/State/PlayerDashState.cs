using Code.Agent.Player.Modules;
using Code.Systems.fsmSystem;
using UnityEngine;

namespace Code.Agent.Player.FSM.State
{
    public class PlayerDashState : AbstractPlayerState
    {
        private IDashCharger _charger;
        
        public PlayerDashState(GameObject owner, StateSO stateData) : base(owner, stateData)
        {
        }

        public override void Enter()
        {
            base.Enter();

            _charger = _player.GetModule<IDashCharger>();
            _player.Mover.OnDashEnd += HandleDashEnd;

            Vector2 inputDir = _player.PlayerInput.InputDirection;
            _player.Mover.Dash(inputDir, _player.PlayerData.DashPower, _player.PlayerData.DashDuration);
        }

        public override void Exit()
        {
            _player.Mover.OnDashEnd -= HandleDashEnd;
            _charger.StartDashCooldown();
            
            base.Exit();
        }

        private void HandleDashEnd()
        {
            _player.ChangeState(PlayerState.Idle);
        }
    }
}