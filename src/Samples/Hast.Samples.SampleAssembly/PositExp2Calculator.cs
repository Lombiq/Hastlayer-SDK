using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

public class PositExp2Calculator
{
    /// <summary>Reads the raw posit8 in the low byte of cell 0 and writes its binary exponential to cell 1.</summary>
    public virtual void Exp2Posit8(SimpleMemory memory)
    {
        var input = new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true);
        memory.WriteUInt32(1, Posit8E2.Exp2(input).PositBits);
    }

    public virtual void Exp2Posit16(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit16E2.Exp2(new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void Exp2Posit32E2(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32E2.Exp2(new Posit32E2(memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void Exp2Posit32(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32.Exp2(new Posit32(memory.ReadUInt32(0), fromBitMask: true)).PositBits);
}
