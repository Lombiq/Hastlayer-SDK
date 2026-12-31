using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

/// <summary>
/// Reads a raw posit from cell 0 and writes its once-rounded reciprocal square root to cell 1. Narrow encodings
/// occupy the low bits of each 32-bit cell.
/// </summary>
public class PositRSqrtCalculator
{
    public virtual void RSqrtPosit8(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit8E2.RSqrt(new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void RSqrtPosit16(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit16E2.RSqrt(new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void RSqrtPosit32E2(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32E2.RSqrt(new Posit32E2(memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void RSqrtPosit32(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32.RSqrt(new Posit32(memory.ReadUInt32(0), fromBitMask: true)).PositBits);
}
