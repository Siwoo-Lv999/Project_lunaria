using Code.Agent.Player.Weapons;
using Code.Systems.ModuleSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Agent.Player.Modules
{
    public class PlayerAttack : MonoModule
    {
        public AbstractWeapon Weapon { get; private set; }
        
        private PlayerInputSO _input;

        public UnityEvent<Vector2> OnBasicAttack;
        public UnityEvent<Vector2> OnSkill1Attack;
        public UnityEvent<Vector2> OnSkill2Attack;
        public UnityEvent<Vector2> OnSkill3Attack;

        private float[] _lastAttack = { 0, 0, 0, 0 };
        
        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _input = owner.GetComponent<PlayerController>().PlayerInput;
            Weapon = GetComponentInChildren<AbstractWeapon>();
            
            _input.OnAttackKeyPressed += HandleAttack;
        }

        private void HandleAttack(int index)
        {
            Vector2 direction = _input.GetMousePosition() - Owner.transform.position;
            direction.Normalize();
            
            switch (index)
            {
                case 0:
                    if (Time.time >= _lastAttack[index] + Weapon.Data.basicAttack.coolTime)
                    {
                        OnBasicAttack?.Invoke(direction);
                        _lastAttack[index] = Time.time;
                    }
                    break;
                case 1:
                    if (Time.time >= _lastAttack[index] + Weapon.Data.skill1.coolTime)
                    {
                        OnSkill1Attack?.Invoke(direction);
                        _lastAttack[index] = Time.time;
                    }
                    break;
                case 2:
                    if (Time.time >= _lastAttack[index] + Weapon.Data.skill2.coolTime)
                    {
                        OnSkill2Attack?.Invoke(direction);
                        _lastAttack[index] = Time.time;
                    }
                    break;
                case 3:
                    if (Time.time >= _lastAttack[index] + Weapon.Data.skill3.coolTime)
                    {
                        OnSkill3Attack?.Invoke(direction);
                        _lastAttack[index] = Time.time;
                    }
                    break;
            }
        }
    }
}