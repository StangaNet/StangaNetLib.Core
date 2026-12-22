using FluentAssertions;
using StangaNetLib.Core.Common;

namespace StangaNetLib.Core.Tests.Common;

public sealed class ErrorDetailsTests
{
    [Fact]
    public void WithDetails_ReturnsSameInstance_AndDetailsCanBeRead()
    {
        var error = Error.Validation("File", "Too large.");

        var returned = error.WithDetails(new Dictionary<string, object?> { ["maxSizeBytes"] = 10 });

        returned.Should().BeSameAs(error);
        error.TryGetDetails(out var details).Should().BeTrue();
        details!["maxSizeBytes"].Should().Be(10);
    }

    [Fact]
    public void WithDetails_ReplacesPreviousDetails()
    {
        var error = Error.Validation("File", "Too large.")
            .WithDetails(new Dictionary<string, object?> { ["a"] = 1 })
            .WithDetails(new Dictionary<string, object?> { ["b"] = 2 });

        error.TryGetDetails(out var details).Should().BeTrue();
        details!.Keys.Should().Equal("b");
    }

    [Fact]
    public void Details_AreBoundToTheInstance_NotToEqualErrors()
    {
        var annotated = Error.Validation("File", "Too large.")
            .WithDetails(new Dictionary<string, object?> { ["a"] = 1 });
        var equal = Error.Validation("File", "Too large.");

        equal.Should().Be(annotated, "records compare by value");
        equal.TryGetDetails(out var details).Should().BeFalse();
        details.Should().BeNull();
        (annotated with { Description = "x" }).TryGetDetails(out _).Should().BeFalse();
    }

    [Fact]
    public void NullArguments_Throw()
    {
        var withNullError = () => ((Error)null!).WithDetails(new Dictionary<string, object?>());
        var withNullDetails = () => Error.Validation("x", "y").WithDetails(null!);

        withNullError.Should().Throw<ArgumentNullException>();
        withNullDetails.Should().Throw<ArgumentNullException>();
    }
}
