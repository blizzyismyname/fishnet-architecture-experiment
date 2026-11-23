using Infrastructure;
using Infrastructure.UI;
using Shared.SL;
using Shared.UI;
using UnityEngine;

namespace Root
{
    public sealed class UiBootstrap
    {
        public void Boot(IServiceLocator serviceLocator)
        {
            var uiRoot = new UiRootScope();
            var uiHierarchy = new UiScopeHierarchy();

            serviceLocator.Register<IUiRootScope>(uiRoot);
            serviceLocator.Register<IUiScopeHierarchy>(uiHierarchy);

            if (!serviceLocator.TryGetService<GameInput>(out var gameInput))
            {
                Debug.LogError($"[{nameof(UiBootstrap)}] {nameof(GameInput)} is not registered");
                return;
            }

            gameInput.OnCancel += () => uiRoot.HandleEscape();
            uiRoot.CursorLockChanged += isLocked => SetGameplayInput(gameInput, isLocked);
        }

        private static void SetGameplayInput(GameInput gameInput, bool isLocked)
        {
            if (isLocked)
                gameInput.Enable();
            else
                gameInput.Disable();
        }
    }
}
