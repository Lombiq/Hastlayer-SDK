using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

public class PositExpCalculator
{
    public virtual void ExpPosit8(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit8E2.Exp(new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void ExpPosit16(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit16E2.Exp(new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void ExpPosit32E2(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32E2.Exp(new Posit32E2(memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void ExpPosit32(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32.Exp(new Posit32(memory.ReadUInt32(0), fromBitMask: true)).PositBits);
}
