using System.IO;
using System.Runtime.Serialization;

namespace StitchingImage.NeighborHarness.Contracts
{
    // Mirrors NeighborAlignment.Harness.Contracts.AlignmentCase in the sibling GerberViewer repo
    // byte-for-byte (same DataMember names/order) so both adapters parse the same case JSON.
    [DataContract]
    public sealed class AlignmentCase
    {
        [DataMember(Order = 1)] public string SchemaVersion { get; set; }
        [DataMember(Order = 2)] public string CaseId { get; set; }
        [DataMember(Order = 3)] public string ReferenceImagePath { get; set; }
        [DataMember(Order = 4)] public string MovingImagePath { get; set; }
        [DataMember(Order = 5)] public string ManifestPath { get; set; }
        [DataMember(Order = 6)] public int AnchorOrderIndex { get; set; }
        [DataMember(Order = 7)] public int TargetOrderIndex { get; set; }
        [DataMember(Order = 8)] public double ExpectedTx { get; set; }
        [DataMember(Order = 9)] public double ExpectedTy { get; set; }
        [DataMember(Order = 10)] public double GroundTruthTx { get; set; }
        [DataMember(Order = 11)] public double GroundTruthTy { get; set; }
        [DataMember(Order = 12)] public double OverlapFractionX { get; set; }
        [DataMember(Order = 13)] public double OverlapFractionY { get; set; }
        [DataMember(Order = 14)] public double TxTolerance { get; set; }
        [DataMember(Order = 15)] public double TyTolerance { get; set; }
        [DataMember(Order = 16)] public double ExcellentResidual { get; set; }
        [DataMember(Order = 17)] public double MaximumResidual { get; set; }
        [DataMember(Order = 18)] public int PyramidLevels { get; set; }
        [DataMember(Order = 19)] public string TransformDirection { get; set; }

        public void Validate()
        {
            if (SchemaVersion != "1.0") throw new InvalidDataException("Unsupported case schema: " + SchemaVersion);
            if (!File.Exists(ReferenceImagePath)) throw new FileNotFoundException("Reference image", ReferenceImagePath);
            if (!File.Exists(MovingImagePath)) throw new FileNotFoundException("Moving image", MovingImagePath);
            if (!File.Exists(ManifestPath)) throw new FileNotFoundException("Manifest", ManifestPath);
            if (AnchorOrderIndex == TargetOrderIndex) throw new InvalidDataException("Anchor and target must differ.");
            if (!(OverlapFractionX > 0 && OverlapFractionX <= 1)) throw new InvalidDataException("OverlapFractionX must be in (0,1].");
            if (!(OverlapFractionY > 0 && OverlapFractionY <= 1)) throw new InvalidDataException("OverlapFractionY must be in (0,1].");
        }
    }
}
