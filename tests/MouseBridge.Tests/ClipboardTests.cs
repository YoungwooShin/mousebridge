using System.Buffers.Binary;
using MouseBridge.Core;
using Xunit;
namespace MouseBridge.Tests;
// Clipboard sharing is removed; only the empty compatibility marker remains.
public class ClipboardTests
{
    [Fact] public void EmptyMarkerCarriesNoContent()
    {
        var id=Guid.NewGuid();
        foreach(var flow in new[]{ClipboardFlow.ToSub,ClipboardFlow.ToMain})
        {
            var frames=ClipboardWire.EmptyMarker(id,flow);
            Assert.Equal(2,frames.Length);
            Assert.Equal(MessageKind.ClipboardBegin,frames[0].Kind);Assert.Equal(22,frames[0].Payload.Length);
            Assert.Equal(id,InputWire.ReadSession(frames[0].Payload[..16]));Assert.Equal((byte)flow,frames[0].Payload[16]);
            Assert.Equal(ClipboardWire.UnavailableKind,frames[0].Payload[17]);Assert.Equal(0,BinaryPrimitives.ReadInt32LittleEndian(frames[0].Payload.AsSpan(18)));
            Assert.Equal(MessageKind.ClipboardEnd,frames[1].Kind);Assert.Equal(InputWire.Session(id,(byte)flow),frames[1].Payload);
            foreach(var frame in frames)Assert.Equal(frame.Kind,Protocol.DecodeBody(Protocol.Encode(frame)[4..]).Kind);
        }
    }
    [Fact] public void EmptyMarkerRejectsInvalidInput()
    {
        Assert.Throws<InvalidDataException>(()=>ClipboardWire.EmptyMarker(Guid.Empty,ClipboardFlow.ToSub));
        Assert.Throws<InvalidDataException>(()=>ClipboardWire.EmptyMarker(Guid.NewGuid(),(ClipboardFlow)9));
    }
}
