using Shared.SL;

namespace Shared.UI
{
    /// <summary>
    /// Activates scopes while keeping the hierarchy consistent: entering a scope enters
    /// all of its ancestors, exiting a scope exits all of its children first.
    /// </summary>
    public interface IUiScopeHierarchy : IService
    {
        void EnterScope(IUiScope scope);
        void ExitScope(IUiScope scope);
    }
}
