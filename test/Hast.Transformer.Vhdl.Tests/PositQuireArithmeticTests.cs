using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using System.Numerics;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositQuireArithmeticTests
{
    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public void EntryPointsMatchExactQuireArithmetic(int size)
    {
        var calculator = new PositQuireArithmeticCalculator();
        var words = size / 2;
        var memory = Memory.CreateSoftwareMemory(1 + ((size == 32 ? 10 : 8) * words));
        Action<Memory> calculate = size switch
        {
            8 => calculator.CalculatePosit8,
            16 => calculator.CalculatePosit16,
            _ => calculator.CalculatePosit32,
        };

        foreach (var (a, b, bits) in PositQuireReference.ArithmeticInputs(size))
        {
            var expected = PositQuireReference.ArithmeticResults(a, b, bits, size);
            memory.WriteUInt32(0, bits);
            for (var i = 0; i < words; i++)
            {
                memory.WriteUInt32(1 + i, Word(a, i));
                memory.WriteUInt32(1 + words + i, Word(b, i));
            }

            calculate(memory);
            Assert.Equal(bits, memory.ReadUInt32(0));
            Check(0, a);
            Check(1, b);
            for (var i = 0; i < expected.Length; i++) Check(i + 2, expected[i]);
            if (size == 32)
            {
                Check(8, expected[4]);
                Check(9, expected[5]);
            }
        }

        void Check(int index, BigInteger value)
        {
            for (var i = 0; i < words; i++) Assert.Equal(Word(value, i), memory.ReadUInt32(1 + (index * words) + i));
        }

        static uint Word(BigInteger value, int index) => (uint)((value >> (32 * index)) & uint.MaxValue);
    }
}
