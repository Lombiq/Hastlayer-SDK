using Hast.Transformer.SimpleMemory;
using Lombiq.Arithmetics;
using static Hast.Samples.SampleAssembly.PositQuireConversionCalculator;

namespace Hast.Samples.SampleAssembly;

/// <summary>
/// Cell 0 holds p. Following it are consecutive low-word-first quires: a, b, -a, abs(a), a+b, a-b, a+p, a-p.
/// For 32 bits the last two results are repeated with Posit32. Transform one precision at a time.
/// </summary>
public class PositQuireArithmeticCalculator
{
    public virtual void CalculatePosit8(SimpleMemory memory)
    {
        const int words = Posit8E2.QuireSize / 32;
        var a = CalculateQuires(memory, Posit8E2.QuireSize);
        var p = new Posit8E2((byte)memory.ReadUInt32(0), fromBitMask: true);
        WriteQuire(memory, a + p, 1 + (6 * words));
        WriteQuire(memory, a - p, 1 + (7 * words));
    }

    public virtual void CalculatePosit16(SimpleMemory memory)
    {
        const int words = Posit16E2.QuireSize / 32;
        var a = CalculateQuires(memory, Posit16E2.QuireSize);
        var p = new Posit16E2((ushort)memory.ReadUInt32(0), fromBitMask: true);
        WriteQuire(memory, a + p, 1 + (6 * words));
        WriteQuire(memory, a - p, 1 + (7 * words));
    }

    public virtual void CalculatePosit32(SimpleMemory memory)
    {
        const int words = Posit32E2.QuireSize / 32;
        var a = CalculateQuires(memory, Posit32E2.QuireSize);
        var bits = memory.ReadUInt32(0);
        var p = new Posit32E2(bits, fromBitMask: true);
        WriteQuire(memory, a + p, 1 + (6 * words));
        WriteQuire(memory, a - p, 1 + (7 * words));
        var compatible = new Posit32(bits, fromBitMask: true);
        WriteQuire(memory, a + compatible, 1 + (8 * words));
        WriteQuire(memory, a - compatible, 1 + (9 * words));
    }

    private static Quire CalculateQuires(SimpleMemory memory, ushort size)
    {
        var words = size / 32;
        var a = ReadQuire(memory, size, 1);
        var b = ReadQuire(memory, size, 1 + words);
        WriteQuire(memory, -a, 1 + (2 * words));
        WriteQuire(memory, Quire.Abs(a), 1 + (3 * words));
        WriteQuire(memory, a + b, 1 + (4 * words));
        WriteQuire(memory, a - b, 1 + (5 * words));
        return a;
    }

    internal static Quire ReadQuire(SimpleMemory memory, ushort size, int start)
    {
        var quire = new Quire(size);
        for (var i = 0; i < quire.SegmentCount; i++)
        {
            var low = memory.ReadUInt32(start + (i * 2));
            var high = memory.ReadUInt32(start + (i * 2) + 1);
            quire.Segments[i] = ((ulong)high << 32) | low;
        }

        return quire;
    }
}
