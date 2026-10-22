using Infrastructure;
using Shared.SL;

namespace Root
{
    public class InputBootstrap
    {
        public void Boot(IServiceLocator serviceLocator)
        {
            var inputActions = new InputActions();
            var gameInput = new GameInput(inputActions);
            
            gameInput.Enable();
            
            serviceLocator.Register(gameInput);
        }
    }
}