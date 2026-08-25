using UnityEngine;

namespace Code.Systems.fsmSystem
{
    public abstract class AbstractState
    {
        protected GameObject _owner;
        protected StateSO StateData;

        public AbstractState(GameObject owner, StateSO stateData)
        {
            _owner = owner;
            StateData = stateData;
        }

        public virtual void Enter() { }

        public void Update() => OnUpdate();

        protected virtual bool OnUpdate() => false;

        public virtual void Exit() { }
    }
}