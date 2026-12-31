using Hast.Samples.SampleAssembly;
using Lombiq.Arithmetics.Tests;
using System;
using System.Collections.Generic;
using Xunit;

using Memory = Hast.Transformer.SimpleMemory.SimpleMemory;

namespace Hast.Transformer.Vhdl.Tests;

public class PositExp2Tests
{
    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public void HardwareEntryPointsMatchCertifiedExp2(int size)
    {
        var calculator = new PositExp2Calculator();
        Action<Memory> exp2 = size switch
        {
            8 => calculator.Exp2Posit8,
            16 => calculator.Exp2Posit16,
            _ => calculator.Exp2Posit32E2,
        };

        CheckEntryPoints(size, exp2, calculator.Exp2Posit32, PositExp2Reference.Exp2, PositExp2Reference.Inputs(size));
    }

    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public void HardwareEntryPointsMatchCertifiedExp2Minus1(int size)
    {
        var calculator = new PositExp2Minus1Calculator();
        Action<Memory> exp2Minus1 = size switch
        {
            8 => calculator.Exp2Minus1Posit8,
            16 => calculator.Exp2Minus1Posit16,
            _ => calculator.Exp2Minus1Posit32E2,
        };

        CheckEntryPoints(
            size,
            exp2Minus1,
            calculator.Exp2Minus1Posit32,
            PositExp2Reference.Exp2Minus1,
            PositExp2Reference.Inputs(size, minusOne: true));
    }

    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public void HardwareEntryPointsMatchCertifiedExp(int size)
    {
        var calculator = new PositExpCalculator();
        Action<Memory> exp = size switch
        {
            8 => calculator.ExpPosit8,
            16 => calculator.ExpPosit16,
            _ => calculator.ExpPosit32E2,
        };

        CheckEntryPoints(size, exp, calculator.ExpPosit32, PositExpReference.Exp, PositExpReference.Inputs(size));
    }

    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public void HardwareEntryPointsMatchCertifiedExp10(int size)
    {
        var calculator = new PositExp10Calculator();
        Action<Memory> exp10 = size switch
        {
            8 => calculator.Exp10Posit8,
            16 => calculator.Exp10Posit16,
            _ => calculator.Exp10Posit32E2,
        };

        CheckEntryPoints(size, exp10, calculator.Exp10Posit32, PositExp2Reference.Exp10, PositExp2Reference.Exp10Inputs(size));
    }

    private static void CheckEntryPoints(
        int size,
        Action<Memory> generated,
        Action<Memory> posit32,
        Func<uint, int, uint> reference,
        IEnumerable<uint> inputs)
    {
        var memory = Memory.CreateSoftwareMemory(2);
        foreach (var bits in inputs)
        {
            var expected = reference(bits, size);
            memory.WriteUInt32(0, bits);
            Check(generated);
            if (size == 32) Check(posit32);

            void Check(Action<Memory> entryPoint)
            {
                memory.WriteUInt32(1, ~expected);
                entryPoint(memory);
                Assert.Equal(bits, memory.ReadUInt32(0));
                var actual = memory.ReadUInt32(1);
                Assert.True(
                    expected == actual,
                    $"{entryPoint.Method.Name}(0x{bits:X8}): expected 0x{expected:X8}, got 0x{actual:X8}.");
            }
        }
    }
}
