using UnityEngine;

namespace Code.Agent.Player.Weapons
{
    public interface IWeapon
    {
        void BasicAttack(Vector2 direction);
        void Skill1(Vector2 direction);
        void Skill2(Vector2 direction);
        void Skill3(Vector2 direction);
    }
}