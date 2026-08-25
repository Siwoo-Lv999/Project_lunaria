using System;
using DG.Tweening;
using UnityEngine;

namespace Code.Agent.Player.Weapons.WeaponScripts
{
    public class Spear : AbstractWeapon
    {
        [SerializeField] private float basicScale = 5f;

        private void Awake()
        {
            GetComponent<SpriteRenderer>().sprite = Data.sprite;
        }

        public override void BasicAttack(Vector2 direction)
        {
            transform.DOLocalMove(transform.position + (Vector3)direction * basicScale, 0.1f);
            transform.DOLocalMove(Vector3.zero, 0.1f);
        }

        public override void Skill1(Vector2 direction)
        {
            
        }

        public override void Skill2(Vector2 direction)
        {
            
        }

        public override void Skill3(Vector2 direction)
        {
            
        }
    }
}