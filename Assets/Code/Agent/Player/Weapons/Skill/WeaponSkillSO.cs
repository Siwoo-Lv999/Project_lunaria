using UnityEngine;

namespace Code.Agent.Player.Weapons.Skill
{
    [CreateAssetMenu(fileName = "skill data", menuName = "SO/Weapon/Skill", order = 0)]
    public class WeaponSkillSO : ScriptableObject
    {
        public string skillName;
        public float damage;
        public float coolTime;
    }
}