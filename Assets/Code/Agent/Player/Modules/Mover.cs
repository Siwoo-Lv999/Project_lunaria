using System;
using Code.Systems.ModuleSystem;
using UnityEngine;

namespace Code.Agent.Player.Modules
{
    public class Mover : MonoModule, IMover
    {
        public event Action<Vector2> OnMoveDirChanged;
        public event Action OnDashEnd;
        
        [SerializeField] private float moveSpeed = 5f;

        private bool _isDashing;
        private float _dashDuration;
        
        private Vector2 _moveDir;
        private Rigidbody2D _rb;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _rb = owner.GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            if (_isDashing)
            {
                _dashDuration -= Time.fixedDeltaTime;
                if (_dashDuration <= 0f)
                {
                    OnDashEnd?.Invoke();
                    _isDashing = false;
                }

                return;
            }
            
            _rb.linearVelocity = _moveDir * moveSpeed;
        }

        public void SetMoveSpeed(float speed) => moveSpeed = Mathf.Clamp(speed, 0, 15f);

        public void SetMoveDir(Vector2 dir)
        {
            _moveDir = dir.normalized;
            OnMoveDirChanged?.Invoke(_moveDir);
        }

        public void StopImmediately()
        {
            _rb.linearVelocity = Vector2.zero;
            _moveDir = Vector2.zero;
            OnMoveDirChanged?.Invoke(_moveDir);
        }
        
        public void Dash(Vector2 dashDir, float dashPower, float duration)
        {
            DashCooldownStart(duration);
            _rb.AddForce(dashDir * dashPower, ForceMode2D.Impulse);
        }

        public void DashCooldownStart(float duration)
        {
            _isDashing = true;
            _dashDuration = duration;
        }
    }
}