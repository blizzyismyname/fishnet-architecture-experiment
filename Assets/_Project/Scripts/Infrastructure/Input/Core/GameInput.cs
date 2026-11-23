using System;
using Shared.SL;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Infrastructure
{
    public class GameInput : IService, IDisposable
    {
        private readonly InputActions _inputActions;

        public event Action OnInteractStart;
        public event Action OnInteractStop;
        public event Action OnDrop;
        public event Action OnCancel;

        public Vector2 MoveInput => _inputActions.Player.Move.ReadValue<Vector2>();
        public Vector2 LookInput => _inputActions.Player.Look.ReadValue<Vector2>();
        public bool Jump { get; private set; }
        public bool Crouch { get; private set; }
        public bool Sprint { get; private set; }
        public bool Interact { get; private set; }

        public GameInput(InputActions inputActions)
        {
            _inputActions = inputActions;

            RegisterHandlers();
        }

        public void Enable()
        {
            Debug.Log("Enabling game input");

            _inputActions.Player.Enable();
            _inputActions.UI.Enable();
        }

        public void Disable()
        {
            Debug.Log("Disabling game input");

            // The UI map stays enabled so Escape/Cancel keeps working while a menu is open.
            _inputActions.Player.Disable();
        }

        public void Dispose()
        {
            UnregisterHandlers();
        }

        private void RegisterHandlers()
        {
            _inputActions.Player.Jump.started += HandleJumpInputStarted;
            _inputActions.Player.Jump.canceled += HandleJumpInputCanceled;

            _inputActions.Player.Sprint.started += HandleSprintInputStarted;
            _inputActions.Player.Sprint.canceled += HandleSprintInputCanceled;

            _inputActions.Player.Crouch.started += HandleCrouchInputStarted;
            _inputActions.Player.Crouch.canceled += HandleCrouchInputCanceled;

            _inputActions.Player.Interact.started += HandleInteractInputStarted;
            _inputActions.Player.Interact.canceled += HandleInteractInputCanceled;

            _inputActions.Player.Drop.started += HandleDropInputStarted;

            _inputActions.UI.Cancel.started += HandleCancelInputStarted;
        }

        private void UnregisterHandlers()
        {
            _inputActions.Player.Jump.started -= HandleJumpInputStarted;
            _inputActions.Player.Jump.canceled -= HandleJumpInputCanceled;

            _inputActions.Player.Sprint.started -= HandleSprintInputStarted;
            _inputActions.Player.Sprint.canceled -= HandleSprintInputCanceled;

            _inputActions.Player.Crouch.started -= HandleCrouchInputStarted;
            _inputActions.Player.Crouch.canceled -= HandleCrouchInputCanceled;

            _inputActions.Player.Interact.started -= HandleInteractInputStarted;
            _inputActions.Player.Interact.canceled -= HandleInteractInputCanceled;

            _inputActions.Player.Drop.started -= HandleDropInputStarted;

            _inputActions.UI.Cancel.started -= HandleCancelInputStarted;
        }

        private void HandleJumpInputStarted(InputAction.CallbackContext _)
        {
            Jump = true;
        }

        private void HandleJumpInputCanceled(InputAction.CallbackContext _)
        {
            Jump = false;
        }

        private void HandleSprintInputStarted(InputAction.CallbackContext _)
        {
            Sprint = true;
        }

        private void HandleSprintInputCanceled(InputAction.CallbackContext _)
        {
            Sprint = false;
        }

        private void HandleCrouchInputStarted(InputAction.CallbackContext _)
        {
            Crouch = true;
        }

        private void HandleCrouchInputCanceled(InputAction.CallbackContext _)
        {
            Crouch = false;
        }

        private void HandleInteractInputStarted(InputAction.CallbackContext _)
        {
            Interact = true;
            OnInteractStart?.Invoke();
        }

        private void HandleInteractInputCanceled(InputAction.CallbackContext _)
        {
            Interact = false;
            OnInteractStop?.Invoke();
        }

        private void HandleDropInputStarted(InputAction.CallbackContext _)
        {
            OnDrop?.Invoke();
        }

        private void HandleCancelInputStarted(InputAction.CallbackContext _)
        {
            OnCancel?.Invoke();
        }
    }
}