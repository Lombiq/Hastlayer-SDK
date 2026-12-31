using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;

namespace Hast.Samples.SampleAssembly;

public class PositLog2Calculator
{
    public virtual void Log2Posit8(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit8E2.Log2(new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void Log2Posit16(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit16E2.Log2(new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void Log2Posit32E2(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32E2.Log2(new Posit32E2(memory.ReadUInt32(0), fromBitMask: true)).PositBits);

    public virtual void Log2Posit32(SimpleMemory memory) =>
        memory.WriteUInt32(1, Posit32.Log2(new Posit32(memory.ReadUInt32(0), fromBitMask: true)).PositBits);
}
