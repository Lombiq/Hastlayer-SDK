using Hast.Algorithms;
using Hast.Algorithms.Random;
using Hast.Common.Models;
using Hast.Layer;
using Hast.Samples.FSharpSampleAssembly;
using Hast.Samples.Kpz.Algorithms;
using Hast.Samples.SampleAssembly;
using Hast.Transformer.Configuration;
using Lombiq.Arithmetics;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Hast.Transformer.Vhdl.Tests.VerificationTests;

/// <summary>
/// Base for tests that cover the samples. Needs to be done in such a way, test methods can't be in the base class
/// (NUnit limitation), nor can Shouldly matching happen here (since it needs to be configured from the actual caller).
/// </summary>
public abstract class SamplesVerificationTestsBase : VerificationTestFixtureBase
{
    protected override bool UseStubMemberSuitabilityChecker => false;

    protected Task<VhdlHardwareDescription> CreateSourceForBasicSamplesAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PrimeCalculator).Assembly, typeof(RandomMwc64X).Assembly],
            configuration =>
            {
                // Only testing well-tested samples.

                var transformerConfiguration = configuration.TransformerConfiguration();

                configuration.AddHardwareEntryPointType<GenomeMatcher>();

                // Verify that [Replaceable] works.
                var replacementName = nameof(MonteCarloPiEstimator) + "." +
                                      nameof(MonteCarloPiEstimator.MaxDegreeOfParallelism);
                configuration.GetOrAddReplacements()[replacementName] = 123;

                // Not configuring MaxDegreeOfParallelism for ImageContrastModifier to also test the logic that can
                // figure it out.
                configuration.AddHardwareEntryPointType<ImageContrastModifier>();

                configuration.AddHardwareEntryPointType<Loopback>();

                configuration.AddHardwareEntryPointType<MemoryTest>();

                configuration.AddHardwareEntryPointType<MonteCarloPiEstimator>();
                transformerConfiguration.AddMemberInvocationInstanceCountConfiguration(
                    new MemberInvocationInstanceCountConfigurationForMethod<MonteCarloPiEstimator>(
                        m => m.EstimatePi(memory: null), lambdaExpressionIndex: 0)
                    {
                        MaxDegreeOfParallelism = 3, // Using a smaller degree because we don't need excess repetition.
                    });
                configuration.TransformerConfiguration().AddAdditionalInlinableMethod<RandomXorshiftLfsr16>(p => p.NextUInt16());

                configuration.AddHardwareEntryPointType<ObjectOrientedShowcase>();

                configuration.AddHardwareEntryPointType<ParallelAlgorithm>();
                transformerConfiguration.AddMemberInvocationInstanceCountConfiguration(
                    new MemberInvocationInstanceCountConfigurationForMethod<ParallelAlgorithm>(p => p.Run(memory: null), lambdaExpressionIndex: 0)
                    {
                        MaxDegreeOfParallelism = 3,
                    });

                configuration.AddHardwareEntryPointType<PrimeCalculator>();
                transformerConfiguration.AddMemberInvocationInstanceCountConfiguration(
                    new MemberInvocationInstanceCountConfigurationForMethod<PrimeCalculator>(
                        p => p.ParallelizedArePrimeNumbers(default), lambdaExpressionIndex: 0)
                    {
                        MaxDegreeOfParallelism = 3,
                    });

                configuration.AddHardwareEntryPointType<RecursiveAlgorithms>();
                transformerConfiguration.AddMemberInvocationInstanceCountConfiguration(
                    new MemberInvocationInstanceCountConfigurationForMethod<RecursiveAlgorithms>("Recursively")
                    {
                        MaxRecursionDepth = 3,
                    });

                configuration.AddHardwareEntryPointType<HastlayerAcceleratedImageSharp>();
                transformerConfiguration.AddMemberInvocationInstanceCountConfiguration(
                    new MemberInvocationInstanceCountConfigurationForMethod<HastlayerAcceleratedImageSharp>(
                        p => p.CreateMatrix(memory: null), lambdaExpressionIndex: 0)
                    {
                        MaxRecursionDepth = 3,
                    });

                configuration.AddHardwareEntryPointType<SimdCalculator>();
            }));

    protected async Task<VhdlHardwareDescription[]> CreateVhdlForKpzSamplesAsync() =>
        [
            await Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
                provider.GetService<ITransformer>(),
                [typeof(KpzKernelsInterface).Assembly, typeof(RandomMwc64X).Assembly],
                configuration =>
                {
                    configuration.AddHardwareEntryPointType<KpzKernelsInterface>();

                    configuration.AddHardwareEntryPointType<KpzKernelsParallelizedInterface>();
                    configuration.TransformerConfiguration().AddMemberInvocationInstanceCountConfiguration(
                        new MemberInvocationInstanceCountConfigurationForMethod<KpzKernelsParallelizedInterface>(
                            p => p.ScheduleIterations(memory: null),
                            lambdaExpressionIndex: 0)
                        {
                            MaxDegreeOfParallelism = 3,
                        });
                    })),
            await Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
                provider.GetService<ITransformer>(),
                [typeof(KpzKernelsInterface).Assembly, typeof(RandomMwc64X).Assembly],
                configuration =>
                {
                    configuration.AddHardwareEntryPointType<KpzKernelsInterface>();

                    configuration.AddHardwareEntryPointType<KpzKernelsParallelizedInterface>();
                    configuration.TransformerConfiguration().AddMemberInvocationInstanceCountConfiguration(
                        new MemberInvocationInstanceCountConfigurationForMethod<KpzKernelsParallelizedInterface>(
                            p => p.ScheduleIterations(memory: null),
                            lambdaExpressionIndex: 0)
                        {
                            MaxDegreeOfParallelism = 3,
                        });
                    configuration.TransformerConfiguration().AddAdditionalInlinableMethod<RandomMwc64X>(r => r.NextUInt32());
                })),
        ];

    protected Task<VhdlHardwareDescription> CreateVhdlForUnumSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PrimeCalculator).Assembly, typeof(Unum).Assembly, typeof(ImmutableArray).Assembly],
            configuration =>
            {
                configuration.AddHardwareEntryPointType<UnumCalculator>();

                configuration.TransformerConfiguration().AddLengthForMultipleArrays(
                    UnumCalculator.EnvironmentFactory().EmptyBitMask.SegmentCount,
                    UnumCalculatorExtensions.ManuallySizedArrays);
            }));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PrimeCalculator).Assembly, typeof(Posit).Assembly, typeof(ImmutableArray).Assembly],
            configuration =>
            {
                configuration.AddHardwareEntryPointType<PositCalculator>();
                configuration.TransformerConfiguration().AddLengthForMultipleArrays(
                    PositCalculator.EnvironmentFactory().EmptyBitMask.SegmentCount,
                    PositCalculatorExtensions.ManuallySizedArrays);
            }));

    protected Task<VhdlHardwareDescription> CreateVhdlForPosit32SampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PrimeCalculator).Assembly, typeof(Posit).Assembly],
            configuration =>
            {
                configuration.AddHardwareEntryPointType<Posit32Calculator>();
                configuration.TransformerConfiguration().EnableMethodInlining = false;

                configuration.TransformerConfiguration().AddMemberInvocationInstanceCountConfiguration(
                    new MemberInvocationInstanceCountConfigurationForMethod<Posit32Calculator>(
                        p => p.ParallelizedCalculateIntegerSumUpToNumbers(memory: null),
                        lambdaExpressionIndex: 0)
                    {
                        MaxDegreeOfParallelism = 3,
                    });
            }));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositComparisonSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositComparisonCalculator).Assembly, typeof(Posit32).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositComparisonCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositDecimalFormattingSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositDecimalFormattingCalculator).Assembly, typeof(Posit32).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositDecimalFormattingCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositDecimalParsingSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositDecimalParsingCalculator).Assembly, typeof(Posit32).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositDecimalParsingCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositDivisionSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositDivisionCalculator).Assembly, typeof(Posit32).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositDivisionCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositExp2SampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositExp2Calculator).Assembly, typeof(Posit8E2).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositExp2Calculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositExp2Minus1SampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositExp2Minus1Calculator).Assembly, typeof(Posit8E2).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositExp2Minus1Calculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositExpSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositExpCalculator).Assembly, typeof(Posit8E2).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositExpCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositExp10SampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositExp10Calculator).Assembly, typeof(Posit8E2).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositExp10Calculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositFmmSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositFmmCalculator).Assembly, typeof(Posit8E2).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositFmmCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositIeeeConversionSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositIeeeConversionCalculator).Assembly, typeof(Posit32).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositIeeeConversionCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositIntegerConversionSampleAsync<TCalculator>() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(TCalculator).Assembly, typeof(Posit32).Assembly],
            configuration =>
            {
                configuration.AddHardwareEntryPointType<TCalculator>();
                // Share the conversion kernels across the integer formats of each posit type.
                configuration.TransformerConfiguration().EnableMethodInlining = false;
            }));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositLog2SampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositLog2Calculator).Assembly, typeof(Posit8E2).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositLog2Calculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositMultiplicationSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositMultiplicationCalculator).Assembly, typeof(Posit32).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositMultiplicationCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositPrecisionConversionSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositPrecisionConversionCalculator).Assembly, typeof(Posit32).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositPrecisionConversionCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositQuireArithmeticSampleAsync(int size) =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositQuireArithmeticCalculator).Assembly, typeof(Posit32).Assembly],
            configuration =>
            {
                // Share one limb adder across Abs, addition and subtraction.
                configuration.TransformerConfiguration().EnableMethodInlining = false;
                configuration.TransformerConfiguration().AddLengthForMultipleArrays(
                    size / 4,
                    "System.UInt64[] Lombiq.Arithmetics.Quire::Segments",
                    "System.UInt64[] Lombiq.Arithmetics.Quire::Segments()");
                configuration.AddHardwareEntryPointMethod<PositQuireArithmeticCalculator>(size switch
                {
                    8 => c => c.CalculatePosit8(memory: null),
                    16 => c => c.CalculatePosit16(memory: null),
                    32 => c => c.CalculatePosit32(memory: null),
                    _ => throw new System.InvalidOperationException("Unsupported posit precision."),
                });
            }));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositQuireConversionSampleAsync(int size) =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositQuireConversionCalculator).Assembly, typeof(Posit32).Assembly],
            configuration =>
            {
                configuration.TransformerConfiguration().AddLengthForMultipleArrays(
                    size / 4,
                    "System.UInt64[] Lombiq.Arithmetics.Quire::Segments()");
                switch (size)
                {
                    case 8:
                        configuration.AddHardwareEntryPointMethod<PositQuireConversionCalculator>(c => c.ConvertPosit8ToQuire(memory: null));
                        configuration.AddHardwareEntryPointMethod<PositQuireConversionCalculator>(c => c.ConvertQuireToPosit8(memory: null));
                        break;
                    case 16:
                        configuration.AddHardwareEntryPointMethod<PositQuireConversionCalculator>(c => c.ConvertPosit16ToQuire(memory: null));
                        configuration.AddHardwareEntryPointMethod<PositQuireConversionCalculator>(c => c.ConvertQuireToPosit16(memory: null));
                        break;
                    case 32:
                        configuration.AddHardwareEntryPointMethod<PositQuireConversionCalculator>(c => c.ConvertPosit32ToQuire(memory: null));
                        configuration.AddHardwareEntryPointMethod<PositQuireConversionCalculator>(c => c.ConvertQuireToPosit32(memory: null));
                        break;
                    default:
                        throw new System.InvalidOperationException("Unsupported posit precision.");
                }
            }));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositQuireProductSampleAsync(int size) =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositQuireProductCalculator).Assembly, typeof(Posit32).Assembly],
            configuration =>
            {
                configuration.TransformerConfiguration().EnableMethodInlining = false;
                configuration.TransformerConfiguration().AddLengthForMultipleArrays(
                    size / 4,
                    "System.UInt64[] Lombiq.Arithmetics.Quire::Segments",
                    "System.UInt64[] Lombiq.Arithmetics.Quire::Segments()");
                configuration.AddHardwareEntryPointMethod<PositQuireProductCalculator>(size switch
                {
                    8 => c => c.CalculatePosit8(memory: null),
                    16 => c => c.CalculatePosit16(memory: null),
                    32 => c => c.CalculatePosit32E2(memory: null),
                    _ => throw new System.InvalidOperationException("Unsupported posit precision."),
                });
                if (size == 32)
                {
                    configuration.AddHardwareEntryPointMethod<PositQuireProductCalculator>(c => c.CalculatePosit32(memory: null));
                }
            }));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositRSqrtSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositRSqrtCalculator).Assembly, typeof(Posit32).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositRSqrtCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositSqrtSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositSqrtCalculator).Assembly, typeof(Posit32).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositSqrtCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositUnarySampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositUnaryCalculator).Assembly, typeof(Posit32).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositUnaryCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPositAdditionSampleAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PositAdditionCalculator).Assembly, typeof(Posit32).Assembly],
            configuration => configuration.AddHardwareEntryPointType<PositAdditionCalculator>()));

    protected Task<VhdlHardwareDescription> CreateVhdlForPosit32SampleWithInliningAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PrimeCalculator).Assembly, typeof(Posit).Assembly],
            configuration =>
            {
                configuration.AddHardwareEntryPointType<Posit32Calculator>();

                configuration.TransformerConfiguration().AddMemberInvocationInstanceCountConfiguration(
                    new MemberInvocationInstanceCountConfigurationForMethod<Posit32Calculator>(
                        p => p.ParallelizedCalculateIntegerSumUpToNumbers(memory: null),
                        lambdaExpressionIndex: 0)
                    {
                        MaxDegreeOfParallelism = 3,
                    });
            }));

    protected Task<VhdlHardwareDescription> CreateSourceForAdvancedPosit32SampleAsync() =>
        Host.RunGetAsync(async provider => await TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PrimeCalculator).Assembly, typeof(Posit).Assembly],
            configuration =>
            {
                configuration.AddHardwareEntryPointType<Posit32AdvancedCalculator>();
                configuration.TransformerConfiguration().EnableMethodInlining = false;
            }));

    protected async Task<VhdlHardwareDescription[]> CreateVhdlForPosit32FusedSampleAsync() =>
        [
            await Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
                provider.GetService<ITransformer>(),
                [typeof(PrimeCalculator).Assembly, typeof(Posit).Assembly],
                configuration =>
                {
                    configuration.AddHardwareEntryPointType<Posit32FusedCalculator>();
                    configuration.TransformerConfiguration().EnableMethodInlining = false;
                    configuration.TransformerConfiguration().AddLengthForMultipleArrays(
                        Posit32.QuireSize >> 6,
                        Posit32FusedCalculatorExtensions.ManuallySizedArrays);
                })),
            await Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
                provider.GetService<ITransformer>(),
                [typeof(PrimeCalculator).Assembly, typeof(Posit).Assembly],
                configuration =>
                {
                    configuration.AddHardwareEntryPointType<Posit32FusedCalculator>();
                    configuration.TransformerConfiguration().AddLengthForMultipleArrays(
                        Posit32.QuireSize >> 6,
                        Posit32FusedCalculatorExtensions.ManuallySizedArrays);
                })),
        ];

    protected Task<VhdlHardwareDescription> CreateVhdlForFix64SamplesAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(PrimeCalculator).Assembly, typeof(Fix64).Assembly],
            configuration =>
            {
                configuration.AddHardwareEntryPointType<Fix64Calculator>();

                configuration.TransformerConfiguration().AddMemberInvocationInstanceCountConfiguration(
                    new MemberInvocationInstanceCountConfigurationForMethod<Fix64Calculator>(
                        f => f.ParallelizedCalculateIntegerSumUpToNumbers(default),
                        lambdaExpressionIndex: 0)
                    {
                        MaxDegreeOfParallelism = 3,
                    });
            }));

    protected Task<VhdlHardwareDescription> CreateVhdlForFSharpSamplesAsync() =>
        Host.RunGetAsync(provider => TransformAssembliesToVhdlAsync(
            provider.GetService<ITransformer>(),
            [typeof(FSharpParallelAlgorithmContainer).Assembly],
            configuration =>
            {
                configuration.AddHardwareEntryPointType<FSharpParallelAlgorithmContainer.FSharpParallelAlgorithm>();

                configuration.TransformerConfiguration().AddMemberInvocationInstanceCountConfiguration(
                    new MemberInvocationInstanceCountConfigurationForMethod<FSharpParallelAlgorithmContainer.FSharpParallelAlgorithm>(
                        f => f.Run(memory: null),
                        lambdaExpressionIndex: 0)
                    {
                        MaxDegreeOfParallelism = 3,
                    });
            }));
}
