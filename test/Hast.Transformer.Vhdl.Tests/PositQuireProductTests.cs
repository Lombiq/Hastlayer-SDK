using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using System.Numerics;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositQuireProductTests
{
    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    [InlineData(32, true)]
    public void EntryPointsMatchExactProductsAndOnceRoundedExpressions(int size, bool compatible = false)
    {
        var calculator = new PositQuireProductCalculator();
        Action<Memory> calculate = size switch
        {
            8 => calculator.CalculatePosit8,
            16 => calculator.CalculatePosit16,
            _ when compatible => calculator.CalculatePosit32,
            _ => calculator.CalculatePosit32E2,
        };
        var words = size / 2;
        var memory = Memory.CreateSoftwareMemory(11 + (4 * words));
        memory.WriteUInt32(4, 2);
        memory.WriteUInt32(5, 2);
        foreach (var (q, a, b, c, d) in PositQuireReference.FusedInputs(size))
        {
            var expected = PositQuireReference.FusedResults(size, q, a, b, c, d);
            memory.WriteUInt32(0, a);
            memory.WriteUInt32(1, b);
            memory.WriteUInt32(2, c);
            memory.WriteUInt32(3, d);
            for (var i = 0; i < words; i++) memory.WriteUInt32(11 + i, Word(q, i));
            calculate(memory);
            for (var i = 0; i < expected.Rounded.Length; i++) Assert.Equal(expected.Rounded[i], memory.ReadUInt32(6 + i));
            Check(0, q);
            Check(1, expected.Add);
            Check(2, expected.Subtract);
            Check(3, expected.Sum);
        }

        var nar = 1U << (size - 1);
        var one = nar >> 1;
        memory.WriteUInt32(0, one);
        memory.WriteUInt32(1, one);
        memory.WriteUInt32(2, nar);
        memory.WriteUInt32(3, nar);
        for (var i = 0; i < words; i++) memory.WriteUInt32(11 + i, 0);
        CheckShape(0, 0, 0, 0);
        CheckShape(1, 1, one, one);
        CheckShape(0, 1, 0, nar);
        CheckShape(1, 0, one, nar);
        CheckShape(1, uint.MaxValue, one, nar);
        CheckShape(3, 3, nar, nar);

        void CheckShape(uint left, uint right, uint sum, uint dot)
        {
            memory.WriteUInt32(4, left);
            memory.WriteUInt32(5, right);
            calculate(memory);
            Assert.Equal(sum, memory.ReadUInt32(6));
            Assert.Equal(dot, memory.ReadUInt32(7));
            Check(3, PositQuireReference.ToQuire(sum, size));
        }

        void Check(int index, BigInteger value)
        {
            for (var i = 0; i < words; i++) Assert.Equal(Word(value, i), memory.ReadUInt32(11 + (index * words) + i));
        }

        static uint Word(BigInteger value, int index) => (uint)((value >> (32 * index)) & uint.MaxValue);
    }

    [Fact]
    public void ExistingFusedSampleKeepsTheResidualAcrossThreeChunks()
    {
        const int chunk = Posit32FusedCalculator.MaxArrayChunkSize;
        var memory = Memory.CreateSoftwareMemory((2 * chunk) + 2);
        memory.WriteUInt32(0, (2 * chunk) + 1);
        memory.WriteUInt32(1, 0x7FFF_FFFF);
        memory.WriteUInt32(chunk + 1, 1);
        memory.WriteUInt32((2 * chunk) + 1, 0x8000_0001);
        new Posit32FusedCalculator().CalculateFusedSum(memory);
        Assert.Equal(1U, memory.ReadUInt32(0));
    }
}
