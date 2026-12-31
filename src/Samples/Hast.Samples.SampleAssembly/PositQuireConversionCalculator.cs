using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

/// <summary>
/// Cell 0 holds the raw posit; cells 1 onward hold the matching quire, least-significant word first. For posit32,
/// the compatibility result starts at cell 17 (one word for qToP or 16 for pToQ).
/// Transform one precision at a time so Quire.Segments has a fixed length.
/// </summary>
public class PositQuireConversionCalculator
{
    public virtual void ConvertPosit8ToQuire(SimpleMemory memory) =>
        WriteQuire(memory, (Quire)new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true), 1);

    public virtual void ConvertQuireToPosit8(SimpleMemory memory) =>
        memory.WriteUInt32(0, new Posit8E2(ReadQuire(memory, Posit8E2.QuireSize)).PositBits);

    public virtual void ConvertPosit16ToQuire(SimpleMemory memory) =>
        WriteQuire(memory, (Quire)new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true), 1);

    public virtual void ConvertQuireToPosit16(SimpleMemory memory) =>
        memory.WriteUInt32(0, new Posit16E2(ReadQuire(memory, Posit16E2.QuireSize)).PositBits);

    public virtual void ConvertPosit32ToQuire(SimpleMemory memory)
    {
        var bits = memory.ReadUInt32(0);
        WriteQuire(memory, (Quire)new Posit32E2(bits, fromBitMask: true), 1);
        WriteQuire(memory, (Quire)new Posit32(bits, fromBitMask: true), 17);
    }

    public virtual void ConvertQuireToPosit32(SimpleMemory memory)
    {
        var quire = ReadQuire(memory, Posit32E2.QuireSize);
        memory.WriteUInt32(0, new Posit32E2(quire).PositBits);
        memory.WriteUInt32(17, new Posit32(quire).PositBits);
    }

    private static Quire ReadQuire(SimpleMemory memory, ushort size)
    {
        var quire = new Quire(size);
        for (var i = 0; i < quire.SegmentCount; i++)
        {
            var low = memory.ReadUInt32(1 + (i * 2));
            var high = memory.ReadUInt32(2 + (i * 2));
            quire.Segments[i] = ((ulong)high << 32) | low;
        }

        return quire;
    }

    internal static void WriteQuire(SimpleMemory memory, Quire quire, int start)
    {
        for (var i = 0; i < quire.SegmentCount; i++)
        {
            var limb = quire.Segments[i];
            memory.WriteUInt32(start + (i * 2), (uint)limb);
            memory.WriteUInt32(start + (i * 2) + 1, (uint)(limb >> 32));
        }
    }
}
