using Shared.SL;

namespace Root
{
    internal class ServiceLocatorBootstrap
    {
        public IServiceLocator Boot()
        {
            return new ServiceLocator();
        }
    }
}