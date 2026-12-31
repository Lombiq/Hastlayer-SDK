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
}
