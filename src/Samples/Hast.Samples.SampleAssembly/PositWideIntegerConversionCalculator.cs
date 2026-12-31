using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

/// <summary>
/// Cells 0-3 hold a 128-bit integer, cell 4 an independent posit, cell 5 the signed flag (0 unsigned, 1 signed).
/// Cell 6 returns the posit and cells 7-10 the integer. All multi-cell values are low word first.
/// </summary>
public class PositWideIntegerConversionCalculator
{
    public virtual void ConvertPosit8(SimpleMemory memory)
    {
        var low = ReadInput(memory, out var high, out var signed);
        var value = new Posit8E2((byte)memory.ReadUInt32(4), fromBitMask: true);
        memory.WriteUInt32(6, Posit8E2.FromInt128Bits(low, high, signed).PositBits);
        var result = value.ToInt128Bits(signed, out var resultHigh);
        WriteResult(memory, result, resultHigh);
    }

    public virtual void ConvertPosit16(SimpleMemory memory)
    {
        var low = ReadInput(memory, out var high, out var signed);
        var value = new Posit16E2((ushort)memory.ReadUInt32(4), fromBitMask: true);
        memory.WriteUInt32(6, Posit16E2.FromInt128Bits(low, high, signed).PositBits);
        var result = value.ToInt128Bits(signed, out var resultHigh);
        WriteResult(memory, result, resultHigh);
    }

    public virtual void ConvertPosit32E2(SimpleMemory memory)
    {
        var low = ReadInput(memory, out var high, out var signed);
        var value = new Posit32E2(memory.ReadUInt32(4), fromBitMask: true);
        memory.WriteUInt32(6, Posit32E2.FromInt128Bits(low, high, signed).PositBits);
        var result = value.ToInt128Bits(signed, out var resultHigh);
        WriteResult(memory, result, resultHigh);
    }

    public virtual void ConvertPosit32(SimpleMemory memory)
    {
        var low = ReadInput(memory, out var high, out var signed);
        var value = new Posit32(memory.ReadUInt32(4), fromBitMask: true);
        memory.WriteUInt32(6, Posit32.FromInt128Bits(low, high, signed).PositBits);
        var result = value.ToInt128Bits(signed, out var resultHigh);
        WriteResult(memory, result, resultHigh);
    }

    private static ulong ReadInput(SimpleMemory memory, out ulong high, out bool signed)
    {
        high = memory.ReadUInt32(2) | ((ulong)memory.ReadUInt32(3) << 32);
        signed = memory.ReadUInt32(5) != 0;
        return memory.ReadUInt32(0) | ((ulong)memory.ReadUInt32(1) << 32);
    }

    private static void WriteResult(SimpleMemory memory, ulong low, ulong high)
    {
        memory.WriteUInt32(7, (uint)low);
        memory.WriteUInt32(8, (uint)(low >> 32));
        memory.WriteUInt32(9, (uint)high);
        memory.WriteUInt32(10, (uint)(high >> 32));
    }
}
