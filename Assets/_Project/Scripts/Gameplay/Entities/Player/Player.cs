using FishNet.Object;
using FishNet.Object.Prediction;
using FishNet.Transporting;
using Infrastructure;
using Shared.StateMachine;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public class Player : NetworkBehaviour
    {
        private CharacterController _cc;
        private GameInput _input;
        private Locomotion _locomotion;
        private StateMachine<PlayerState, TickData> _stateMachine;
        private Selector<PlayerState, TickData> _selector;
        private CoyoteTime _coyoteTime;
        private InputBuffer _jumpBuffer;

        public void Construct(
            CharacterController cc,
            GameInput input,
            Locomotion locomotion,
            StateMachine<PlayerState, TickData> stateMachine,
            Selector<PlayerState, TickData> selector,
            CoyoteTime coyoteTime,
            InputBuffer jumpBuffer)
        {
            _cc = cc;
            _input = input;
            _locomotion = locomotion;
            _stateMachine = stateMachine;
            _selector = selector;
            _coyoteTime = coyoteTime;
            _jumpBuffer = jumpBuffer;
        }

        public override void OnStartNetwork()
        {
            TimeManager.OnTick += OnTick;
            TimeManager.OnPostTick += OnPostTick;
        }

        public override void OnStopNetwork()
        {
            TimeManager.OnTick -= OnTick;
            TimeManager.OnPostTick -= OnPostTick;
        }

        private void OnTick()
        {
            if (IsOwner)
            {
                float deltaTime = (float)TimeManager.TickDelta;
                _jumpBuffer.Tick(deltaTime);
            }
            
            var replicateData = CreateReplicate();
            Replicate(replicateData);
        }

        private void OnPostTick()
        {
            CreateReconcile();
        }

        private ReplicateData CreateReplicate()
        {
            var inputSnapshot = _input.GetInputSnapshot();
    
            bool grounded = (_locomotion.CollisionFlags & CollisionFlags.Below) != 0;
            float deltaTime = (float)TimeManager.TickDelta;
            
            _coyoteTime.Tick(deltaTime, grounded);
            
            bool canSprint = inputSnapshot.Sprint; 
            bool jumpBuffered = _jumpBuffer.Value;

            return new ReplicateData(
                deltaTime,
                inputSnapshot,
                canSprint,
                jumpBuffered
            );
        }
        
        public override void CreateReconcile()
        {
            if (!IsServerStarted)
                return;

            var reconcileData = new ReconcileData(
                transform.position,
                _locomotion.Velocity
            );
            
            Reconcile(reconcileData);
        }
        
        [Replicate]
        private void Replicate(ReplicateData networkData, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
        {
            CollisionFlags collisionFlags = _locomotion.CollisionFlags;
            bool isGrounded = (collisionFlags & CollisionFlags.Below) != 0;
            bool jumpBuffered = _jumpBuffer.Value;
            bool hasCoyoteTime = _coyoteTime.Value;

            var tickData = new TickData(
                networkData.DeltaTime,
                networkData.InputSnapshot.InputVector,
                networkData.InputSnapshot.Crouch,
                networkData.InputSnapshot.Sprint,
                collisionFlags,
                isGrounded,
                networkData.CanSprint,
                jumpBuffered,
                hasCoyoteTime
            );

            _selector.SelectNextState(tickData);
            _stateMachine.Tick(tickData);
            _locomotion.Tick(tickData.DeltaTime);
        }

        [Reconcile]
        private void Reconcile(ReconcileData data, Channel channel = Channel.Unreliable)
        {
            transform.position = data.Position;
            _locomotion.SetVelocity(data.Velocity);
        }
    }
}