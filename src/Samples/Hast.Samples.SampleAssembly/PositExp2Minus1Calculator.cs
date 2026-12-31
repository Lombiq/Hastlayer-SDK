using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

public class PositExp2Minus1Calculator
{
    public virtual void Exp2Minus1Posit8(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit8E2.Exp2Minus1(new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void Exp2Minus1Posit16(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit16E2.Exp2Minus1(new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void Exp2Minus1Posit32E2(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32E2.Exp2Minus1(new Posit32E2(memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void Exp2Minus1Posit32(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32.Exp2Minus1(new Posit32(memory.ReadUInt32(0), fromBitMask: true)).PositBits);
}
