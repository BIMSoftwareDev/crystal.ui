#if NET48
namespace System.Runtime.CompilerServices
{
    /// <summary>Allows init-only setters on net48 for the snapshot-generator fixtures
    /// (round-11 F11-QA-03); the framework carries the type itself from .NET 5.</summary>
    internal static class IsExternalInit
    {
    }
}
#endif
