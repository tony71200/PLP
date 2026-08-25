using System.Collections.Generic;
using System.Runtime.Serialization;

namespace StitchingImage.NeighborHarness.Contracts
{
    // Mirrors NeighborAlignment.Harness.Contracts.RectValue/NativeRunResult in the sibling
    // GerberViewer repo byte-for-byte (same DataMember names/order) so both native adapters emit
    // structurally identical JSON for the Task 4 comparator to diff.
    [DataContract]
    public sealed class RectValue
    {
        [DataMember(Order = 1)] public int X { get; set; }
        [DataMember(Order = 2)] public int Y { get; set; }
        [DataMember(Order = 3)] public int Width { get; set; }
        [DataMember(Order = 4)] public int Height { get; set; }
    }

    [DataContract]
    public sealed class NativeRunResult
    {
        [DataMember(Order = 1)] public string SchemaVersion { get; set; }
        [DataMember(Order = 2)] public string CaseId { get; set; }
        [DataMember(Order = 3)] public string Implementation { get; set; }
        [DataMember(Order = 4)] public string Profile { get; set; }
        [DataMember(Order = 5)] public string TransformDirection { get; set; }
        [DataMember(Order = 6)] public bool NativeSuccess { get; set; }
        [DataMember(Order = 7)] public string NativeFailureReason { get; set; }
        [DataMember(Order = 8)] public double ManifestExpectedTx { get; set; }
        [DataMember(Order = 9)] public double ManifestExpectedTy { get; set; }
        [DataMember(Order = 10)] public double RunnerExpectedTx { get; set; }
        [DataMember(Order = 11)] public double RunnerExpectedTy { get; set; }
        [DataMember(Order = 12)] public double RoiLocalTx { get; set; }
        [DataMember(Order = 13)] public double RoiLocalTy { get; set; }
        [DataMember(Order = 14)] public double PredictedTx { get; set; }
        [DataMember(Order = 15)] public double PredictedTy { get; set; }
        [DataMember(Order = 16)] public double GroundTruthTx { get; set; }
        [DataMember(Order = 17)] public double GroundTruthTy { get; set; }
        [DataMember(Order = 18)] public RectValue ReferenceRoi { get; set; }
        [DataMember(Order = 19)] public RectValue MovingRoi { get; set; }
        [DataMember(Order = 20)] public Dictionary<string, string> EffectiveConfig { get; set; }
        [DataMember(Order = 21)] public Dictionary<string, string> Diagnostics { get; set; }
        [DataMember(Order = 22)] public double ProcessingMilliseconds { get; set; }
    }
}
