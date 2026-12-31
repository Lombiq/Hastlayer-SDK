using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;
using static Hast.Samples.SampleAssembly.PositQuireArithmeticCalculator;
using static Hast.Samples.SampleAssembly.PositQuireConversionCalculator;

namespace Hast.Samples.SampleAssembly;

/// <summary>
/// Cells 0-5: a, b, c, d, lengths of [a,c] and [b,d]. Cells 6-10: sum, dot, a*b+c, (a+b)*c, a*b-c*d.
/// From cell 11: input q, q+a*b, q-a*b, q+sum as consecutive low-word-first quires. One width per design.
/// </summary>
public class PositQuireProductCalculator
{
    public virtual void CalculatePosit8(SimpleMemory memory)
    {
        const int words = Posit8E2.QuireSize / 32;
        var a = new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true);
        var b = new Posit8E2((byte)memory.ReadUInt32(1), fromBitMask: true);
        var c = new Posit8E2((byte)memory.ReadUInt32(2), fromBitMask: true);
        var d = new Posit8E2((byte)memory.ReadUInt32(3), fromBitMask: true);
        var x = new Posit8E2[2];
        var y = new Posit8E2[2];
        for (var i = 0; i < 2; i++)
        {
            x[i] = new Posit8E2((byte)ReadTerm(memory, i, 0, Posit8E2.NaRBitMask), fromBitMask: true);
            y[i] = new Posit8E2((byte)ReadTerm(memory, i, 1, Posit8E2.NaRBitMask), fromBitMask: true);
        }

        memory.WriteUInt32(6, Posit8E2.FusedSum(x).PositBits);
        memory.WriteUInt32(7, Posit8E2.FusedDotProduct(x, y).PositBits);
        memory.WriteUInt32(8, Posit8E2.FusedMultiplyAdd(a, b, c).PositBits);
        memory.WriteUInt32(9, Posit8E2.FusedAddMultiply(a, b, c).PositBits);
        memory.WriteUInt32(10, Posit8E2.FusedMultiplyMultiplySubtract(a, b, c, d).PositBits);
        var q = ReadQuire(memory, Posit8E2.QuireSize, 11);
        WriteQuire(memory, Posit8E2.QuireMultiplyAdd(q, a, b), 11 + words);
        WriteQuire(memory, Posit8E2.QuireMultiplySubtract(q, a, b), 11 + (2 * words));
        WriteQuire(memory, Posit8E2.FusedSum(x, q), 11 + (3 * words));
    }

    public virtual void CalculatePosit16(SimpleMemory memory)
    {
        const int words = Posit16E2.QuireSize / 32;
        var a = new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true);
        var b = new Posit16E2((ushort)memory.ReadUInt32(1), fromBitMask: true);
        var c = new Posit16E2((ushort)memory.ReadUInt32(2), fromBitMask: true);
        var d = new Posit16E2((ushort)memory.ReadUInt32(3), fromBitMask: true);
        var x = new Posit16E2[2];
        var y = new Posit16E2[2];
        for (var i = 0; i < 2; i++)
        {
            x[i] = new Posit16E2((ushort)ReadTerm(memory, i, 0, Posit16E2.NaRBitMask), fromBitMask: true);
            y[i] = new Posit16E2((ushort)ReadTerm(memory, i, 1, Posit16E2.NaRBitMask), fromBitMask: true);
        }

        memory.WriteUInt32(6, Posit16E2.FusedSum(x).PositBits);
        memory.WriteUInt32(7, Posit16E2.FusedDotProduct(x, y).PositBits);
        memory.WriteUInt32(8, Posit16E2.FusedMultiplyAdd(a, b, c).PositBits);
        memory.WriteUInt32(9, Posit16E2.FusedAddMultiply(a, b, c).PositBits);
        memory.WriteUInt32(10, Posit16E2.FusedMultiplyMultiplySubtract(a, b, c, d).PositBits);
        var q = ReadQuire(memory, Posit16E2.QuireSize, 11);
        WriteQuire(memory, Posit16E2.QuireMultiplyAdd(q, a, b), 11 + words);
        WriteQuire(memory, Posit16E2.QuireMultiplySubtract(q, a, b), 11 + (2 * words));
        WriteQuire(memory, Posit16E2.FusedSum(x, q), 11 + (3 * words));
    }

    public virtual void CalculatePosit32E2(SimpleMemory memory)
    {
        const int words = Posit32E2.QuireSize / 32;
        var a = new Posit32E2(memory.ReadUInt32(0), fromBitMask: true);
        var b = new Posit32E2(memory.ReadUInt32(1), fromBitMask: true);
        var c = new Posit32E2(memory.ReadUInt32(2), fromBitMask: true);
        var d = new Posit32E2(memory.ReadUInt32(3), fromBitMask: true);
        var x = new Posit32E2[2];
        var y = new Posit32E2[2];
        for (var i = 0; i < 2; i++)
        {
            x[i] = new Posit32E2(ReadTerm(memory, i, 0, Posit32E2.NaRBitMask), fromBitMask: true);
            y[i] = new Posit32E2(ReadTerm(memory, i, 1, Posit32E2.NaRBitMask), fromBitMask: true);
        }

        memory.WriteUInt32(6, Posit32E2.FusedSum(x).PositBits);
        memory.WriteUInt32(7, Posit32E2.FusedDotProduct(x, y).PositBits);
        memory.WriteUInt32(8, Posit32E2.FusedMultiplyAdd(a, b, c).PositBits);
        memory.WriteUInt32(9, Posit32E2.FusedAddMultiply(a, b, c).PositBits);
        memory.WriteUInt32(10, Posit32E2.FusedMultiplyMultiplySubtract(a, b, c, d).PositBits);
        var q = ReadQuire(memory, Posit32E2.QuireSize, 11);
        WriteQuire(memory, Posit32E2.QuireMultiplyAdd(q, a, b), 11 + words);
        WriteQuire(memory, Posit32E2.QuireMultiplySubtract(q, a, b), 11 + (2 * words));
        WriteQuire(memory, Posit32E2.FusedSum(x, q), 11 + (3 * words));
    }

    public virtual void CalculatePosit32(SimpleMemory memory)
    {
        const int words = Posit32.QuireSize / 32;
        var a = new Posit32(memory.ReadUInt32(0), fromBitMask: true);
        var b = new Posit32(memory.ReadUInt32(1), fromBitMask: true);
        var c = new Posit32(memory.ReadUInt32(2), fromBitMask: true);
        var d = new Posit32(memory.ReadUInt32(3), fromBitMask: true);
        var x = new Posit32[2];
        var y = new Posit32[2];
        for (var i = 0; i < 2; i++)
        {
            x[i] = new Posit32(ReadTerm(memory, i, 0, Posit32.NaRBitMask), fromBitMask: true);
            y[i] = new Posit32(ReadTerm(memory, i, 1, Posit32.NaRBitMask), fromBitMask: true);
        }

        memory.WriteUInt32(6, Posit32.FusedSum(x).PositBits);
        memory.WriteUInt32(7, Posit32.FusedDotProduct(x, y).PositBits);
        memory.WriteUInt32(8, Posit32.FusedMultiplyAdd(a, b, c).PositBits);
        memory.WriteUInt32(9, Posit32.FusedAddMultiply(a, b, c).PositBits);
        memory.WriteUInt32(10, Posit32.FusedMultiplyMultiplySubtract(a, b, c, d).PositBits);
        var q = ReadQuire(memory, (ushort)Posit32.QuireSize, 11);
        WriteQuire(memory, Posit32.QuireMultiplyAdd(q, a, b), 11 + words);
        WriteQuire(memory, Posit32.QuireMultiplySubtract(q, a, b), 11 + (2 * words));
        WriteQuire(memory, Posit32.FusedSum(x, q), 11 + (3 * words));
    }

    private static uint ReadTerm(SimpleMemory memory, int index, int vector, uint nar)
    {
        var length = memory.ReadUInt32(4);
        var otherLength = memory.ReadUInt32(5);
        // An invalid second vector poisons only the dot product, even if the first is all zeros.
        if (length > 2 || (vector == 1 && length != otherLength)) return nar;
        if (index >= length) return 0;
        return memory.ReadUInt32((2 * index) + vector);
    }
}
