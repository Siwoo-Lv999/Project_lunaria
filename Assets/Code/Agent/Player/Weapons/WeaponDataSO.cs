using Code.Agent.Player.Weapons.Skill;
using UnityEngine;

namespace Code.Agent.Player.Weapons
{
    public enum WeaponType
    {
        Sword,
        Axe,
        Spear,
        Bow,
        BigSword
    }

    [CreateAssetMenu(fileName = "Weapon data", menuName = "SO/Weapon/Data", order = 0)]
    public class WeaponDataSO : ScriptableObject
    {
        public WeaponType weaponType;
        public Sprite sprite;
        public WeaponSkillSO basicAttack;
        public WeaponSkillSO skill1;
        public WeaponSkillSO skill2;
        public WeaponSkillSO skill3;
    }
}
