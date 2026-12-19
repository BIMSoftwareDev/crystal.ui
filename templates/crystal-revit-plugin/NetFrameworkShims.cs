#if !NET8_0_OR_GREATER
// Revit 2024 targets .NET Framework 4.8: init-only setters and records need this marker type
// (System.Text.Json for the window state comes from the NuGet package referenced for net48).
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit
    {
    }
}
#endif
