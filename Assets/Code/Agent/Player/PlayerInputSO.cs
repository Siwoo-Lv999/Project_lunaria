using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Agent.Player
{
    public enum SkillType
    {
        Basic = 0,
        Skill1 = 1,
        SKill2 = 2,
        Skill3 = 3
    }
    
    [CreateAssetMenu(fileName = "PlayerInput", menuName = "SO/PlayerInput", order = 0)]
    public class PlayerInputSO : ScriptableObject, Controls.IPlayerActions
    {
        private Controls _controls;

        public event Action OnDashKeyPressed;

        public event Action<int> OnAttackKeyPressed;
        
        public Vector2 InputDirection { get; private set; }

        private Vector2 _mousePosition;
        private Camera _mainCamera;

        public void SetEnable()
        {
            if (_controls == null)
            {
                _controls = new Controls();
                _controls.Player.SetCallbacks(this);
            }
            _controls.Player.Enable();
        }

        public void SetDisable()
        {
            if (_controls != null)
            {
                _controls.Player.Disable();
                _controls = null;
            }
        }
        
        public void OnMove(InputAction.CallbackContext context)
        {
            InputDirection = context.ReadValue<Vector2>();
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            _mousePosition = context.ReadValue<Vector2>();
        }

        public void OnDash(InputAction.CallbackContext context)
        {
            if(context.performed)
                OnDashKeyPressed?.Invoke();
        }

        public void OnBasicAttack(InputAction.CallbackContext context)
        {
            OnAttackKeyPressed?.Invoke((int)SkillType.Basic);
        }

        public void OnSkill1(InputAction.CallbackContext context)
        {
            OnAttackKeyPressed?.Invoke((int)SkillType.Skill1);
        }

        public void OnSkill2(InputAction.CallbackContext context)
        {
            OnAttackKeyPressed?.Invoke((int)SkillType.SKill2);
        }

        public void OnSkill3(InputAction.CallbackContext context)
        {
            OnAttackKeyPressed?.Invoke((int)SkillType.Skill3);
        }

        public Vector3 GetMousePosition()
        {
            if (_mainCamera == null)
                _mainCamera = Camera.main;
            Vector3 worldPosition = _mainCamera!.ScreenToWorldPoint(_mousePosition);
            worldPosition.z = 0;
            return worldPosition;
        }
    }
}