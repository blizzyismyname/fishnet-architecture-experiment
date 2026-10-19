using Shared.SL;

namespace Root
{
    public interface IBootstrap
    {
        public void Boot(IServiceLocator serviceLocator);
    }
}