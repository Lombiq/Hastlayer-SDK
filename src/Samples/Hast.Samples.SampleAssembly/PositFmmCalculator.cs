using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

/// <summary>
/// Reads three raw factors from cells 0-2 and writes their once-rounded product to cell 3 (Posit Standard 2022,
/// section 5.7). Narrow encodings occupy the low bits of each cell.
/// </summary>
public class PositFmmCalculator
{
    public virtual void FmmPosit8(SimpleMemory memory)
    {
        var a = new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true);
        var b = new Posit8E2((byte)memory.ReadUInt32(1), fromBitMask: true);
        var c = new Posit8E2((byte)memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, Posit8E2.FMM(a, b, c).PositBits);
    }

    public virtual void FmmPosit16(SimpleMemory memory)
    {
        var a = new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true);
        var b = new Posit16E2((ushort)memory.ReadUInt32(1), fromBitMask: true);
        var c = new Posit16E2((ushort)memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, Posit16E2.FMM(a, b, c).PositBits);
    }

    public virtual void FmmPosit32E2(SimpleMemory memory)
    {
        var a = new Posit32E2(memory.ReadUInt32(0), fromBitMask: true);
        var b = new Posit32E2(memory.ReadUInt32(1), fromBitMask: true);
        var c = new Posit32E2(memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, Posit32E2.FMM(a, b, c).PositBits);
    }

    public virtual void FmmPosit32(SimpleMemory memory)
    {
        var a = new Posit32(memory.ReadUInt32(0), fromBitMask: true);
        var b = new Posit32(memory.ReadUInt32(1), fromBitMask: true);
        var c = new Posit32(memory.ReadUInt32(2), fromBitMask: true);
        memory.WriteUInt32(3, Posit32.FMM(a, b, c).PositBits);
    }
}
