namespace MouseBridge.Core;
public enum ClipboardFlow:byte { ToSub=1, ToMain=2 }
// Clipboard sharing has been removed: no clipboard content is read, sent or written.
// Older Windows builds and the Mac preview still wait for a clipboard handshake before granting
// control or finishing a return, so we answer it with an empty "unavailable" marker (kind 2, length 0).
// Receivers never change their clipboard for a non-text marker.
public static class ClipboardWire
{
    public const byte UnavailableKind=2;
    public static Message[] EmptyMarker(Guid id,ClipboardFlow flow)
    {
        if(!Enum.IsDefined(flow))throw new InvalidDataException("Invalid clipboard direction");
        byte[] prefix=InputWire.Session(id,(byte)flow),begin=new byte[22];
        prefix.CopyTo(begin,0);begin[17]=UnavailableKind;
        return [new(MessageKind.ClipboardBegin,begin),new(MessageKind.ClipboardEnd,prefix)];
    }
}
