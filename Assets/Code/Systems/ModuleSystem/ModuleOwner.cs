using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Code.Systems.ModuleSystem {

    public abstract class ModuleOwner : MonoBehaviour
    {
        private Dictionary<Type, IModule> _moduleDict;

        private void Awake() 
        {
            _moduleDict = GetComponentsInChildren<IModule>().ToDictionary(m => m.GetType());
            
            InitModule();
            AfterInitModule();
        }

        protected virtual void InitModule()
        {
            foreach (IModule module in _moduleDict.Values) 
                module.Initialize(this);
        }
        
        protected virtual void AfterInitModule() 
        {
            foreach (IAfterInitModule module in _moduleDict.Values.OfType<IAfterInitModule>()) 
                module.AfterInitModule();
        }

        public T GetModule<T>() 
        {
            if (_moduleDict.TryGetValue(typeof(T), out IModule module))
                return (T)module;

            IModule findModule = _moduleDict.Values.FirstOrDefault(m => m is T);

            if (findModule is T casted)
                return casted;
            
            return default;
        }
    }
}