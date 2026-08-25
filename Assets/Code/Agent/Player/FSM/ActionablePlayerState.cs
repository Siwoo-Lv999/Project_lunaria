using Code.Agent.Player.Modules;
using Code.Systems.fsmSystem;
using UnityEngine;

namespace Code.Agent.Player.FSM
{
    public abstract class ActionablePlayerState :AbstractPlayerState
    {
        protected ActionablePlayerState(GameObject owner, StateSO stateData) : base(owner, stateData)
        {
        }

        private IDashCharger _dashCharger;
        
        public override void Enter()
        {
            base.Enter();
            _dashCharger = _player.GetModule<IDashCharger>();
            
            _player.PlayerInput.OnDashKeyPressed += HandleDashKey;
        }

        public override void Exit()
        {
            _player.PlayerInput.OnDashKeyPressed -= HandleDashKey;
            base.Exit();
        }

        private void HandleDashKey()
        {
            if (!_dashCharger.CanDash)
            {
                Debug.Log("Cooldown not yet");
                return;
            }
            _player.ChangeState(PlayerState.Dash);
        }
    }
}