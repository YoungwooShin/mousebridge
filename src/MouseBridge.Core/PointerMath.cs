namespace MouseBridge.Core;
// Main sends pointer deltas that already include Main's own pointer speed/acceleration.
// Secondary must place the cursor by absolute position so its own acceleration is not applied a second time.
public static class PointerMath
{
    // Absolute SendInput coordinates span 0..65535 across the virtual desktop. Windows maps back with
    // floor(n*size/65536), so ceil(offset*65536/size) lands exactly on the requested pixel.
    public static int ToAbsolute(int value,int origin,int size)
    {
        if(size<=0)throw new ArgumentOutOfRangeException(nameof(size));
        long offset=Math.Clamp((long)value-origin,0,size-1);
        return (int)Math.Min(65535,(offset*65536+size-1)/size);
    }
    public static int FromAbsolute(int normalized,int origin,int size)=>origin+(int)((long)normalized*size/65536);
    public static int Step(int position,int delta,int origin,int size)=>(int)Math.Clamp((long)position+delta,origin,(long)origin+size-1);
}
