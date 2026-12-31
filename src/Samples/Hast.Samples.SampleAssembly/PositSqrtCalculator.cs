using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

/// <summary>
/// Reads a raw posit from cell 0 and writes its correctly rounded square root to cell 1. Narrow encodings occupy
/// the low bits of each 32-bit cell.
/// </summary>
public class PositSqrtCalculator
{
    public virtual void SqrtPosit8(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit8E2.Sqrt(new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void SqrtPosit16(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit16E2.Sqrt(new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void SqrtPosit32E2(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32E2.Sqrt(new Posit32E2(memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void SqrtPosit32(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32.Sqrt(new Posit32(memory.ReadUInt32(0), fromBitMask: true)).PositBits);
}
