using System;
using TMPro;
using UI.View.Common;
using UnityEngine;
using UnityEngine.UI;

namespace UI.View.MainMenu
{
    public sealed class MainMenuView : UiWindow
    {
        [SerializeField] private TMP_InputField _ipInput;
        [SerializeField] private TMP_InputField _portInput;
        [SerializeField] private Button _hostButton;
        [SerializeField] private Button _connectButton;
        [SerializeField] private TMP_Text _statusText;

        public event Action<string, string> OnHostRequested;
        public event Action<string, string> OnConnectRequested;

        private void Awake()
        {
            _hostButton.onClick.AddListener(HandleHostClick);
            _connectButton.onClick.AddListener(HandleConnectClick);
        }

        protected override void OnDestroy()
        {
            if (_hostButton != null) _hostButton.onClick.RemoveListener(HandleHostClick);
            if (_connectButton != null) _connectButton.onClick.RemoveListener(HandleConnectClick);

            base.OnDestroy();
        }

        public override bool Escapable => false;

        public void UpdateStatus(string message)
            => _statusText.text = message;

        public void SetInteractable(bool isInteractable)
        {
            _hostButton.interactable = isInteractable;
            _connectButton.interactable = isInteractable;
            _ipInput.interactable = isInteractable;
            _portInput.interactable = isInteractable;
        }

        private void HandleHostClick()
            => OnHostRequested?.Invoke(_ipInput.text, _portInput.text);

        private void HandleConnectClick()
            => OnConnectRequested?.Invoke(_ipInput.text, _portInput.text);
    }
}
