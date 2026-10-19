using Shared.SL;

namespace Core
{
    public class ProjectContext : Context
    {
        public static ProjectContext Instance;

        public ProjectContext(IServiceLocator serviceLocator) : base(serviceLocator)
        {
            Instance ??= this;
        }

#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        private static void ResetStatic()
        {
            Instance = null;
        }
#endif
    }
}