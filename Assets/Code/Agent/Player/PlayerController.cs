using System;
using Code.Agent.Player;
using Code.Agent.Player.FSM;
using Code.Agent.Player.Modules;
using Code.Systems.fsmSystem;
using Code.Systems.ModuleSystem;
using UnityEngine;

public class PlayerController : ModuleOwner 
{
    #region Modules

    public IMover Mover { get; private set; }

    #endregion
    
    [field: SerializeField] public PlayerInputSO PlayerInput { get; private set; }
    [field: SerializeField] public PlayerDataSO PlayerData { get; private set; }
    [SerializeField] private StateListSO stateList;

    private StateMachine _stateMachine;
    
    protected override void InitModule()
    {
        base.InitModule();
        PlayerInput.SetEnable();
        _stateMachine = new StateMachine(gameObject, stateList.states); 
        
        Mover = GetModule<IMover>();
        
        //방어 코딩
        Debug.Assert(Mover != null, "Mover is null." );
    }

    private void Start()
    {
        ChangeState(PlayerState.Idle);
    }

    private void OnDestroy()
    {
        PlayerInput.SetDisable();
    }

    private void Update()
    {
        // if (PlayerInput != null) 
        //     GetModule<Mover>().SetMoveDir(PlayerInput.InputDirection);
        
        _stateMachine?.UpdateMachine();
    }
    //fsm 상태 변경
    public void ChangeState(PlayerState newState) => _stateMachine?.ChangeState((int)newState);
}