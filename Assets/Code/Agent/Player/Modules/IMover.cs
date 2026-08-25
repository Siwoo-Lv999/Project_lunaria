using System;
using UnityEngine;

namespace Code.Agent.Player.Modules
{
    public interface IMover
    {
        event Action<Vector2> OnMoveDirChanged;
        event Action OnDashEnd;
        void SetMoveSpeed(float speed);
        void SetMoveDir(Vector2 dir);
        void StopImmediately();
        void Dash(Vector2 dashDir, float dashPower, float duration);
    }
}