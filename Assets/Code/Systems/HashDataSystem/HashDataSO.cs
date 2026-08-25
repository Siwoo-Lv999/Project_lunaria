using UnityEngine;

namespace Code.Systems.HashDataSystem
{
    [CreateAssetMenu(fileName = "Hash Data", menuName = "SO/Hash Data", order = 0)]
    public class HashDataSO : ScriptableObject
    {
        [field: SerializeField] public string HashName { get; private set; }
        [field: SerializeField] public int HashValue { get; private set; }
        
        private void OnValidate()
        {
            if (string.IsNullOrEmpty(HashName))
            {
                HashValue = 0;
                return;
            }
            
            HashValue = Animator.StringToHash(HashName);
        }
    }
}