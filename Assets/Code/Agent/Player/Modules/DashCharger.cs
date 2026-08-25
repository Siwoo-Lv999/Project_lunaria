using Code.Systems.ModuleSystem;
using UnityEngine;

namespace Code.Agent.Player.Modules
{
    public class DashCharger : MonoModule, IDashCharger
    {
        public bool CanDash { get; private set; }

        private float _lastDashTime = 0f;

        private PlayerDataSO _playerData;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _playerData = owner.GetComponent<PlayerController>().PlayerData;
            CanDash = true;
        }

        public void StartDashCooldown()
        {
            _lastDashTime = Time.time;
            CanDash = false;
        }

        private void Update()
        {
            if (_lastDashTime + _playerData.DashCooldown > Time.time) return;
            
            if (_lastDashTime + _playerData.DashCooldown <= Time.time)
            {
                CanDash = true;
            }
        }
    }
}