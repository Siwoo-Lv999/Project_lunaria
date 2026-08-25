using UnityEngine;

namespace Code.Agent.Player
{
    [CreateAssetMenu(fileName = "PlayerData", menuName = "SO/Player/Data", order = 0)]
    public class PlayerDataSO : ScriptableObject
    {
        [Header("Player Dash Stat")]
        public float DashCooldown;
        public float DashPower;
        public float DashDuration;
    }
}