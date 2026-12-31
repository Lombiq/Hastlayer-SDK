using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

/// <summary>
/// Cells 0-1 hold raw integer bits (low word first); cell 2 holds an independent raw posit. Cells 3-10 return
/// posit encodings for the low 8, 16, 32 and 64 integer bits, signed then unsigned at each width. Cells 11-20
/// return raw integer encodings in the same order, zero-extended to whole cells, low word first.
/// </summary>
public class PositIntegerConversionCalculator
{
    public virtual void ConvertPosit8(SimpleMemory memory)
    {
        var bits = memory.ReadUInt32(0) | ((ulong)memory.ReadUInt32(1) << 32);
        var value = new Posit8E2((byte)memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, new Posit8E2((sbyte)bits).PositBits);
        memory.WriteUInt32(4, new Posit8E2((byte)bits).PositBits);
        memory.WriteUInt32(5, new Posit8E2((short)bits).PositBits);
        memory.WriteUInt32(6, new Posit8E2((ushort)bits).PositBits);
        memory.WriteUInt32(7, new Posit8E2((int)bits).PositBits);
        memory.WriteUInt32(8, new Posit8E2((uint)bits).PositBits);
        memory.WriteUInt32(9, new Posit8E2((long)bits).PositBits);
        memory.WriteUInt32(10, new Posit8E2(bits).PositBits);
        WriteNarrowIntegers(memory, (sbyte)value, (byte)value, (short)value, (ushort)value);
        WriteWideIntegers(memory, (int)value, (uint)value, (long)value, (ulong)value);
    }

    public virtual void ConvertPosit16(SimpleMemory memory)
    {
        var bits = memory.ReadUInt32(0) | ((ulong)memory.ReadUInt32(1) << 32);
        var value = new Posit16E2((ushort)memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, new Posit16E2((sbyte)bits).PositBits);
        memory.WriteUInt32(4, new Posit16E2((byte)bits).PositBits);
        memory.WriteUInt32(5, new Posit16E2((short)bits).PositBits);
        memory.WriteUInt32(6, new Posit16E2((ushort)bits).PositBits);
        memory.WriteUInt32(7, new Posit16E2((int)bits).PositBits);
        memory.WriteUInt32(8, new Posit16E2((uint)bits).PositBits);
        memory.WriteUInt32(9, new Posit16E2((long)bits).PositBits);
        memory.WriteUInt32(10, new Posit16E2(bits).PositBits);
        WriteNarrowIntegers(memory, (sbyte)value, (byte)value, (short)value, (ushort)value);
        WriteWideIntegers(memory, (int)value, (uint)value, (long)value, (ulong)value);
    }

    public virtual void ConvertPosit32E2(SimpleMemory memory)
    {
        var bits = memory.ReadUInt32(0) | ((ulong)memory.ReadUInt32(1) << 32);
        var value = new Posit32E2(memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, new Posit32E2((sbyte)bits).PositBits);
        memory.WriteUInt32(4, new Posit32E2((byte)bits).PositBits);
        memory.WriteUInt32(5, new Posit32E2((short)bits).PositBits);
        memory.WriteUInt32(6, new Posit32E2((ushort)bits).PositBits);
        memory.WriteUInt32(7, new Posit32E2((int)bits).PositBits);
        memory.WriteUInt32(8, new Posit32E2((uint)bits).PositBits);
        memory.WriteUInt32(9, new Posit32E2((long)bits).PositBits);
        memory.WriteUInt32(10, new Posit32E2(bits).PositBits);
        WriteNarrowIntegers(memory, (sbyte)value, (byte)value, (short)value, (ushort)value);
        WriteWideIntegers(memory, (int)value, (uint)value, (long)value, (ulong)value);
    }

    public virtual void ConvertPosit32(SimpleMemory memory)
    {
        var bits = memory.ReadUInt32(0) | ((ulong)memory.ReadUInt32(1) << 32);
        var value = new Posit32(memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, new Posit32((sbyte)bits).PositBits);
        memory.WriteUInt32(4, new Posit32((byte)bits).PositBits);
        memory.WriteUInt32(5, new Posit32((short)bits).PositBits);
        memory.WriteUInt32(6, new Posit32((ushort)bits).PositBits);
        memory.WriteUInt32(7, new Posit32((int)bits).PositBits);
        memory.WriteUInt32(8, new Posit32((uint)bits).PositBits);
        memory.WriteUInt32(9, new Posit32((long)bits).PositBits);
        memory.WriteUInt32(10, new Posit32(bits).PositBits);
        WriteNarrowIntegers(memory, (sbyte)value, (byte)value, (short)value, (ushort)value);
        WriteWideIntegers(memory, (int)value, (uint)value, (long)value, (ulong)value);
    }

    private static void WriteNarrowIntegers(SimpleMemory memory, sbyte int8, byte uint8, short int16, ushort uint16)
    {
        memory.WriteUInt32(11, (byte)int8);
        memory.WriteUInt32(12, uint8);
        memory.WriteUInt32(13, (ushort)int16);
        memory.WriteUInt32(14, uint16);
    }

    private static void WriteWideIntegers(SimpleMemory memory, int int32, uint uint32, long int64, ulong uint64)
    {
        memory.WriteUInt32(15, (uint)int32);
        memory.WriteUInt32(16, uint32);
        memory.WriteUInt32(17, (uint)int64);
        memory.WriteUInt32(18, (uint)((ulong)int64 >> 32));
        memory.WriteUInt32(19, (uint)uint64);
        memory.WriteUInt32(20, (uint)(uint64 >> 32));
    }
}
