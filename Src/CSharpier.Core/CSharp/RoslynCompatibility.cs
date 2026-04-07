using Microsoft.CodeAnalysis.CSharp;

namespace CSharpier.Core.CSharp;

internal static class RoslynCompatibility
{
    internal const string SupportedVersionRange = "[4.14.0, 5.0.0)";
    private static readonly Version MaxSupportedVersionExclusive = new(5, 0, 0, 0);
    private const string ExtensionDeclarationSyntaxTypeName =
        "Microsoft.CodeAnalysis.CSharp.Syntax.ExtensionDeclarationSyntax, Microsoft.CodeAnalysis.CSharp";

    internal static string? GetUnsupportedVersionMessage()
    {
        return GetUnsupportedVersionMessage(
            typeof(CSharpSyntaxTree).Assembly.GetName().Version,
            Type.GetType(ExtensionDeclarationSyntaxTypeName) is not null
        );
    }

    internal static string? GetUnsupportedVersionMessage(
        Version? resolvedRoslynVersion,
        bool hasExtensionDeclarationSyntax
    )
    {
        if (
            resolvedRoslynVersion is not null
            && resolvedRoslynVersion < MaxSupportedVersionExclusive
            && hasExtensionDeclarationSyntax
        )
        {
            return null;
        }

        var detectedVersion = resolvedRoslynVersion?.ToString() ?? "unknown";

        return
            $"This build of CSharpier.Core supports Microsoft.CodeAnalysis.CSharp versions {SupportedVersionRange}. "
            + $"Detected {detectedVersion}. If you overrode Roslyn to 5.x, downgrade Microsoft.CodeAnalysis.CSharp "
            + "or use a CSharpier build that explicitly supports Roslyn 5.3.";
    }

    internal static void ThrowIfUnsupported()
    {
        if (GetUnsupportedVersionMessage() is { } message)
        {
            throw new NotSupportedException(message);
        }
    }
}
