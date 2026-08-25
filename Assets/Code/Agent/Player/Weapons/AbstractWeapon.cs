using Code.Agent.Player.Weapons.Skill;
using UnityEngine;

namespace Code.Agent.Player.Weapons
{
    public abstract class AbstractWeapon : MonoBehaviour, IWeapon
    {
        [SerializeField] private WeaponDataSO weaponData;
        
        public WeaponDataSO Data => weaponData;

        public virtual void BasicAttack(Vector2 direction)
        {
            
        }

        public virtual void Skill1(Vector2 direction)
        {
            
        }

        public virtual void Skill2(Vector2 direction)
        {
            
        }

        public virtual void Skill3(Vector2 direction)
        {
            
        }
    }
}
