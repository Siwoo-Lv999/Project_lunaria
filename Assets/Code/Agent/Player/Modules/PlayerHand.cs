using Code.Agent.Player.Weapons;
using Code.Systems.ModuleSystem;
using UnityEngine;

namespace Code.Agent.Player.Modules
{
    public class PlayerHand : MonoModule
    {
        [field: SerializeField] public GameObject Weapon { get; private set; }

        private const float HandXPos = 0.25f;

        private PlayerInputSO _input;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _input = owner.GetComponent<PlayerController>().PlayerInput;
        }

        private void Start()
        {
            if (IsRight())
                transform.localPosition = new Vector3(HandXPos, 0f, 0f);
            else
                transform.localPosition = new Vector3(-HandXPos, 0f, 0f);
        }

        private void Update()
        {
            SetHandPos();
            SetWeaponRot();
        }

        #region HandPos Logic

        private void SetHandPos()
        {
            switch (IsRight())
            {
                case true:
                    transform.localPosition = new Vector3(HandXPos, 0f, 0f);
                    break;
                case false:
                    transform.localPosition = new Vector3(-HandXPos, 0f, 0f);
                    break;
            }
        }

        private bool IsRight()
        {
            Vector2 direction = _input.GetMousePosition() - Owner.transform.position;
            return direction.x > 0;
        }

        #endregion

        #region WeaponRotation Logic

        private void SetWeaponRot()
        {
            Weapon.transform.localRotation = Quaternion.Euler(0f, 0f, GetAngle());
        }

        public float GetAngle()
        {
            Vector2 direction = _input.GetMousePosition() - Owner.transform.position;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            return angle;
        }

        #endregion
    }
}
