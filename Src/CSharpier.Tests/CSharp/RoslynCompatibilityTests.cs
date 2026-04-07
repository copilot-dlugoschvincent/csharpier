using AwesomeAssertions;
using CSharpier.Core.CSharp;

namespace CSharpier.Tests.CSharp;

internal sealed class RoslynCompatibilityTests
{
    [Test]
    public void GetUnsupportedVersionMessage_Should_Return_Null_For_Supported_Roslyn()
    {
        RoslynCompatibility.GetUnsupportedVersionMessage(new Version(4, 14, 0, 0), true)
            .Should()
            .BeNull();
    }

    [Test]
    public void GetUnsupportedVersionMessage_Should_Return_Message_For_Unsupported_Roslyn()
    {
        var message = RoslynCompatibility.GetUnsupportedVersionMessage(
            new Version(5, 3, 0, 0),
            hasExtensionDeclarationSyntax: false
        );

        message.Should().Contain(RoslynCompatibility.SupportedVersionRange);
        message.Should().Contain("Detected 5.3.0.0");
        message.Should().Contain("explicitly supports Roslyn 5.3");
    }
}
