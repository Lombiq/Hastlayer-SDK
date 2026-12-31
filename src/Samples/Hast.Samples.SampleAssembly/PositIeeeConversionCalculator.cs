using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

/// <summary>
/// Cells 0-1 hold IEEE bits (low word first), cell 2 an independent posit. Cells 3-5 return posits for the low
/// 16, 32 and 64 input bits respectively. Cells 6-9 return binary16, binary32 and binary64 (low word first).
/// </summary>
public class PositIeeeConversionCalculator
{
    public virtual void ConvertPosit8(SimpleMemory memory)
    {
        var bits = memory.ReadUInt32(0) | ((ulong)memory.ReadUInt32(1) << 32);
        var value = new Posit8E2((byte)memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, Posit8E2.FromHalfBits((ushort)bits).PositBits);
        memory.WriteUInt32(4, Posit8E2.FromSingleBits((uint)bits).PositBits);
        memory.WriteUInt32(5, Posit8E2.FromDoubleBits(bits).PositBits);
        WriteIeee(memory, value.ToHalfBits(), value.ToSingleBits(), value.ToDoubleBits());
    }

    public virtual void ConvertPosit16(SimpleMemory memory)
    {
        var bits = memory.ReadUInt32(0) | ((ulong)memory.ReadUInt32(1) << 32);
        var value = new Posit16E2((ushort)memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, Posit16E2.FromHalfBits((ushort)bits).PositBits);
        memory.WriteUInt32(4, Posit16E2.FromSingleBits((uint)bits).PositBits);
        memory.WriteUInt32(5, Posit16E2.FromDoubleBits(bits).PositBits);
        WriteIeee(memory, value.ToHalfBits(), value.ToSingleBits(), value.ToDoubleBits());
    }

    public virtual void ConvertPosit32E2(SimpleMemory memory)
    {
        var bits = memory.ReadUInt32(0) | ((ulong)memory.ReadUInt32(1) << 32);
        var value = new Posit32E2(memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, Posit32E2.FromHalfBits((ushort)bits).PositBits);
        memory.WriteUInt32(4, Posit32E2.FromSingleBits((uint)bits).PositBits);
        memory.WriteUInt32(5, Posit32E2.FromDoubleBits(bits).PositBits);
        WriteIeee(memory, value.ToHalfBits(), value.ToSingleBits(), value.ToDoubleBits());
    }

    public virtual void ConvertPosit32(SimpleMemory memory)
    {
        var bits = memory.ReadUInt32(0) | ((ulong)memory.ReadUInt32(1) << 32);
        var value = new Posit32(memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, Posit32.FromHalfBits((ushort)bits).PositBits);
        memory.WriteUInt32(4, Posit32.FromSingleBits((uint)bits).PositBits);
        memory.WriteUInt32(5, Posit32.FromDoubleBits(bits).PositBits);
        WriteIeee(memory, value.ToHalfBits(), value.ToSingleBits(), value.ToDoubleBits());
    }

    private static void WriteIeee(SimpleMemory memory, ushort halfBits, uint singleBits, ulong doubleBits)
    {
        memory.WriteUInt32(6, halfBits);
        memory.WriteUInt32(7, singleBits);
        memory.WriteUInt32(8, (uint)doubleBits);
        memory.WriteUInt32(9, (uint)(doubleBits >> 32));
    }
}
