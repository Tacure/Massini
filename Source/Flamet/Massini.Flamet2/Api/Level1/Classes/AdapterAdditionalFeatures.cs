
namespace Massini.Flamet2.Api.Level1.Classes
{
    public sealed class AdapterAdditionalFeatures
    {
        public required bool FillModeNonSolid { get; init; }
        public required bool WideLines { get; init; }
        public required bool DepthClamp { get; init; }
        public required bool FragmentStoresAndAtomics { get; init; }
        public required bool SamplerAnisotropy { get; init; }
        public required bool ShaderInt64 { get; init; }
        public required bool ShaderFloat64 { get; init; }
    }
}
