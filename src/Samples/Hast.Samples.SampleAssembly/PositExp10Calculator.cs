using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

public class PositExp10Calculator
{
    public virtual void Exp10Posit8(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit8E2.Exp10(new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void Exp10Posit16(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit16E2.Exp10(new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void Exp10Posit32E2(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32E2.Exp10(new Posit32E2(memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void Exp10Posit32(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32.Exp10(new Posit32(memory.ReadUInt32(0), fromBitMask: true)).PositBits);
}
