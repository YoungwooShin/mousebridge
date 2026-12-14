using MouseBridge.Core;
using Xunit;
namespace MouseBridge.Tests;
public class PointerMathTests
{
    [Theory]
    [InlineData(0,1920)] [InlineData(-1920,3840)] [InlineData(-1280,4480)] [InlineData(0,7680)] [InlineData(-3000,9000)]
    public void EveryPixelRoundTripsExactly(int origin,int size)
    {
        for(int x=origin;x<origin+size;x++)
        {int n=PointerMath.ToAbsolute(x,origin,size);Assert.InRange(n,0,65535);Assert.Equal(x,PointerMath.FromAbsolute(n,origin,size));}
    }
    [Fact] public void OutOfRangeClampsToDesktop()
    {
        Assert.Equal(0,PointerMath.ToAbsolute(-50,0,1920));Assert.Equal(PointerMath.ToAbsolute(1919,0,1920),PointerMath.ToAbsolute(5000,0,1920));
        Assert.Equal(-1920,PointerMath.Step(-1900,-100,-1920,3840));Assert.Equal(1919,PointerMath.Step(1900,500,-1920,3840));
        Assert.Equal(110,PointerMath.Step(100,10,0,1920));
    }
}
