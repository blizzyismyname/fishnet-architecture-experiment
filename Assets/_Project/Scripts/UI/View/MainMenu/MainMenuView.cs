using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.View.MainMenu
{
    public sealed class MainMenuView : MonoBehaviour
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
            ValidateReferences();

            _hostButton.onClick.AddListener(HandleHostClick);
            _connectButton.onClick.AddListener(HandleConnectClick);
        }

        private void OnDestroy()
        {
            if (_hostButton != null) _hostButton.onClick.RemoveListener(HandleHostClick);
            if (_connectButton != null) _connectButton.onClick.RemoveListener(HandleConnectClick);
        }

        private void ValidateReferences()
        {
            if (_ipInput == null || _portInput == null || _hostButton == null ||
                _connectButton == null || _statusText == null)
            {
                throw new InvalidOperationException($"[MainMenuView] Missing serialized references on {gameObject.name}. Check Inspector setup.");
            }
        }

        private void HandleHostClick()
            => OnHostRequested?.Invoke(_ipInput.text, _portInput.text);

        private void HandleConnectClick()
            => OnConnectRequested?.Invoke(_ipInput.text, _portInput.text);

        public void UpdateStatus(string message)
            => _statusText.text = message;

        public void SetInteractable(bool isInteractable)
        {
            _hostButton.interactable = isInteractable;
            _connectButton.interactable = isInteractable;
            _ipInput.interactable = isInteractable;
            _portInput.interactable = isInteractable;
        }
    }
}