using System;
using System.Linq;

using AzuraCast.Api.Serialization;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class RequestPropertySetTests
{
    [Fact]
    public void MarkingAnIndexMarksOnlyThatIndex()
    {
        RequestPropertySet set = default;

        set.Mark(64);

        Assert.All(Enumerable.Range(0, RequestPropertySet.Capacity), candidate => Assert.Equal(candidate is 64, set.IsMarked(candidate)));
    }

    [Fact]
    public void ACopyKeepsTheMarksAndDoesNotShareThemWithTheOriginal()
    {
        RequestPropertySet original = default;
        original.Mark(3);

        RequestPropertySet copy = original;
        copy.Mark(70);

        Assert.True(copy.IsMarked(3));
        Assert.True(copy.IsMarked(70));
        Assert.False(original.IsMarked(70));
        Assert.NotEqual(original, copy);
    }

    [Fact]
    public void SetsWithTheSameMarksAreEqual()
    {
        RequestPropertySet left = default;
        RequestPropertySet right = default;
        left.Mark(5);
        right.Mark(5);

        Assert.Equal(left, right);
        Assert.True(left == right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
        Assert.False(left != right);
        Assert.False(left.Equals(new object()));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(RequestPropertySet.Capacity)]
    public void AnIndexOutsideTheCapacityIsRejected(int index)
    {
        RequestPropertySet set = default;

        ArgumentOutOfRangeException markException = Assert.Throws<ArgumentOutOfRangeException>(() => set.Mark(index));
        ArgumentOutOfRangeException checkException = Assert.Throws<ArgumentOutOfRangeException>(() => set.IsMarked(index));

        Assert.Equal("index", markException.ParamName);
        Assert.Equal("index", checkException.ParamName);
    }
}
