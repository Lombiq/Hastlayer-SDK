using Hast.Catapult.Drivers;
using Hast.Samples.SampleAssembly;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Hast.Transformer.Vhdl.Tests.VerificationTests;

public class CatapultSamplesVerificationTests : SamplesVerificationTestsBase
{
    protected override bool UseStubMemberSuitabilityChecker => false;
    protected override string DeviceName => CatapultDriver.DeviceName;

    public CatapultSamplesVerificationTests() =>
        _hostConfiguration.Extensions = _hostConfiguration.Extensions.Union([typeof(CatapultDriver).Assembly]);

    [Fact]
    public async Task BasicSamplesMatchApproved() =>
        (await CreateSourceForBasicSamplesAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task KpzSamplesMatchesApproved() =>
        (await CreateVhdlForKpzSamplesAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task UnumSampleMatchesApproved() =>
        (await CreateVhdlForUnumSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositSampleMatchesApproved() =>
        (await CreateVhdlForPositSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task Posit32SampleMatchesApproved() =>
        (await CreateVhdlForPosit32SampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositComparisonSampleMatchesApproved() =>
        (await CreateVhdlForPositComparisonSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositDecimalFormattingSampleMatchesApproved() =>
        (await CreateVhdlForPositDecimalFormattingSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositDecimalParsingSampleMatchesApproved() =>
        (await CreateVhdlForPositDecimalParsingSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositDivisionSampleMatchesApproved() =>
        (await CreateVhdlForPositDivisionSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositExp2SampleMatchesApproved() =>
        (await CreateVhdlForPositExp2SampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositExp2Minus1SampleMatchesApproved() =>
        (await CreateVhdlForPositExp2Minus1SampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositExpSampleMatchesApproved() =>
        (await CreateVhdlForPositExpSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositExp10SampleMatchesApproved() =>
        (await CreateVhdlForPositExp10SampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositFmmSampleMatchesApproved() =>
        (await CreateVhdlForPositFmmSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositIeeeConversionSampleMatchesApproved() =>
        (await CreateVhdlForPositIeeeConversionSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositIntegerConversionSampleMatchesApproved() =>
        (await CreateVhdlForPositIntegerConversionSampleAsync<PositIntegerConversionCalculator>())
            .ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositWideIntegerConversionSampleMatchesApproved() =>
        (await CreateVhdlForPositIntegerConversionSampleAsync<PositWideIntegerConversionCalculator>())
            .ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositLog2SampleMatchesApproved() =>
        (await CreateVhdlForPositLog2SampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositMultiplicationSampleMatchesApproved() =>
        (await CreateVhdlForPositMultiplicationSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositPrecisionConversionSampleMatchesApproved() =>
        (await CreateVhdlForPositPrecisionConversionSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public async Task PositQuireArithmeticSampleMatchesApproved(int size) =>
        (await CreateVhdlForPositQuireArithmeticSampleAsync(size))
            .ShouldMatchApprovedWithVhdlConfiguration(size.ToString(CultureInfo.InvariantCulture));

    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public async Task PositQuireConversionSampleMatchesApproved(int size) =>
        (await CreateVhdlForPositQuireConversionSampleAsync(size))
            .ShouldMatchApprovedWithVhdlConfiguration(size.ToString(CultureInfo.InvariantCulture));

    [Theory]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    public async Task PositQuireProductSampleMatchesApproved(int size) =>
        (await CreateVhdlForPositQuireProductSampleAsync(size))
            .ShouldMatchApprovedWithVhdlConfiguration(size.ToString(CultureInfo.InvariantCulture));

    [Fact]
    public async Task PositRSqrtSampleMatchesApproved() =>
        (await CreateVhdlForPositRSqrtSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositSqrtSampleMatchesApproved() =>
        (await CreateVhdlForPositSqrtSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositUnarySampleMatchesApproved() =>
        (await CreateVhdlForPositUnarySampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task PositAdditionSampleMatchesApproved() =>
        (await CreateVhdlForPositAdditionSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task Posit32AdvancedSampleMatchesApproved() =>
        (await CreateSourceForAdvancedPosit32SampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task Posit32SampleWithInliningMatchesApproved() =>
        (await CreateVhdlForPosit32SampleWithInliningAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task Posit32FusedSampleMatchesApproved() =>
        (await CreateVhdlForPosit32FusedSampleAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task Fix64SamplesMatchesApproved() =>
        (await CreateVhdlForFix64SamplesAsync()).ShouldMatchApprovedWithVhdlConfiguration();

    [Fact]
    public async Task FSharpSamplesMatchesApproved() =>
        (await CreateVhdlForFSharpSamplesAsync()).ShouldMatchApprovedWithVhdlConfiguration();
}
