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
        private ViewAngles _viewAngles;

        public void Construct(
            CharacterController cc,
            GameInput input,
            Locomotion locomotion,
            StateMachine<PlayerState, TickData> stateMachine,
            Selector<PlayerState, TickData> selector,
            CoyoteTime coyoteTime,
            InputBuffer jumpBuffer,
            ViewAngles viewAngles)
        {
            _cc = cc;
            _input = input;
            _locomotion = locomotion;
            _stateMachine = stateMachine;
            _selector = selector;
            _coyoteTime = coyoteTime;
            _jumpBuffer = jumpBuffer;
            _viewAngles = viewAngles;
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
            bool jumpBuffered = _jumpBuffer.Value;

            return new ReplicateData(
                inputSnapshot,
                jumpBuffered,
                _viewAngles.Yaw,
                _viewAngles.Pitch
            );
        }
        
        public override void CreateReconcile()
        {
            var reconcileData = new ReconcileData(
                transform.position,
                _locomotion.Velocity,
                _stateMachine.StateType,
                _coyoteTime.Remaining,
                _locomotion.CollisionFlags
            );
            
            Reconcile(reconcileData);
        }
        
        [Replicate]
        private void Replicate(ReplicateData networkData, ReplicateState state = ReplicateState.Invalid, Channel channel = Channel.Unreliable)
        {
            CollisionFlags collisionFlags = _locomotion.CollisionFlags;
            float deltaTime = (float)TimeManager.TickDelta;
            bool grounded = (collisionFlags & CollisionFlags.Below) != 0;
            
            _coyoteTime.Tick(deltaTime, grounded);

            bool jumpBuffered = networkData.JumpBuffered;
            bool hasCoyoteTime = _coyoteTime.Value;

            var tickData = new TickData(
                deltaTime,
                networkData.InputSnapshot.InputVector,
                networkData.InputSnapshot.Crouch,
                networkData.InputSnapshot.Sprint,
                collisionFlags,
                grounded,
                jumpBuffered,
                hasCoyoteTime
            );

            transform.rotation = Quaternion.Euler(0, networkData.Yaw, 0);

            _selector.SelectNextState(tickData);
            _stateMachine.Tick(tickData);
            _locomotion.Tick(deltaTime);
        }

        [Reconcile]
        private void Reconcile(ReconcileData data, Channel channel = Channel.Unreliable)
        {
            _cc.enabled = false;
            transform.position = data.Position;
            _cc.enabled = true;
            
            _stateMachine.ForceSetState(data.State);
            _locomotion.SetVelocity(data.Velocity);
            _locomotion.SetCollisionFlags(data.CollisionFlags);
            _coyoteTime.SetRemaining(data.CoyoteRemaining);
        }
    }
}