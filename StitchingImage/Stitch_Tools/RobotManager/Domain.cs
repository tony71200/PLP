using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StitchingImage.Stitch_Tools.RobotManager
{
    public sealed class ImageInfo
    {
        public ImageInfo(string filePath, int groupId, int imageId, int? positionId, double xRobot, double yRobot)
        {
            FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
            GroupId = groupId;
            ImageId = imageId;
            PositionId = positionId;
            XRobot = xRobot;
            YRobot = yRobot;
        }

        public string FilePath { get; }
        public int GroupId { get; }
        public int ImageId { get; }
        public int? PositionId {  get; }
        public double XRobot { get; }
        public double YRobot { get; }

        public override string ToString() => $"G{GroupId} #{ImageId} P{(PositionId.HasValue ? PositionId.Value.ToString() : "None")} (x={XRobot:0.###}, y={YRobot:0.###})";
    }

    public enum OrderMode
    {
        Zigzag = 0,
        Branch = 1,
        BranchDown = 2
    }

    public enum StartCorner
    {
        TopLeft = 0,
        TopRight = 1,
        BottomLeft = 2,
        BottomRight = 3
    }
    public enum RobotMovement
    {
        Left = 0,
        Right = 1,
        Up = 2,
        Down = 3
    }

    // [Codex] [Change time: 260318] [Retain metadata-driven modes and expose business-friendly manual fallback choices]
//    public enum ClusterOrderMode
//    {
//        Coordinates = 0,
//        Position = 1
//    }
    public enum ClusterOrderMode
    {
        Coordinates = 0,
        Position = 1,
        ManualRow = 2,
        ManualColumn = 3
    }

    public sealed class OrderOptions
    {
        public double GapFactor { get; set; } = 2.0;
        public double RowFactor { get; set; } = 0.6;
        public bool InvertXOnParse { get; set; } = true;

// [Codex] [Change time: 260319] [Align business terminology with Zigzag while preserving OrderMode.Snake symbol]
//        /// <summary>
//        /// New law directions: row0 RTL, row1 LTR, row2 RTL... when true.
//        /// Used for both Snake and Branch row directions.
//        /// </summary>
        /// <summary>
        /// Business traversal directions: row0 RTL, row1 LTR, row2 RTL... when enabled.
        /// Used for both Zigzag and Branch row directions.
        /// Note: <see cref="OrderMode.Snake"/> is the current enum value for the Zigzag business term.
        /// </summary>
        public OrderMode Mode { get; set; } = OrderMode.Branch;
        public StartCorner StartCorner { get; set; } = StartCorner.TopRight;
        public RobotMovement RobotMovement { get; set; } = RobotMovement.Right;
        public ClusterOrderMode ClusterOrder { get; set; } = ClusterOrderMode.Coordinates;
        public int FlyNodeInterval { get; set; } = 11;
    }

    public sealed class OrderComponent
    {
        public int ComponentIndex { get; set; }
        public ImageInfo[] Points { get; set; }
        public Bounds2D Bounds { get; set; }
        public OrderGraph Graph { get; set; }
        public double EstimateDistanceX { get; set; }

        public double EstimateDistanceY { get; set; }
        public HashSet<(int AId, int BId)> SpecialGapEdges { get; set; }
    }

// [Codex] [Change time: 260319] [Document Zigzag business meaning without changing public enum names]
//    /// <summary>
//    /// Unified format: nodes + HNext/VNext links.
//    /// - HNext: next node in the current row (directional).
//    /// - VNext:
//    ///   - Branch: head(row i) -> head(row i+1)
//    ///   - BranchDown: tail(row i) -> head(row i+1)
//    ///   - Snake : tail(row i) -> head(row i+1)
//    /// </summary>
    /// <summary>
    /// Unified format: nodes + HNext/VNext links.
    /// - HNext: next node in the current row/column traversal (directional).
    /// - VNext:
    ///   - Branch: head(row i) -> head(row i+1)
    ///   - BranchDown: corresponding node(row i) -> node(row i+1)
    ///   - Zigzag business mode: tail(row i) -> head(row i+1)
    ///   Note: the public enum value remains <see cref="OrderMode.Snake"/> for now.
    /// </summary>
    /// 
    public sealed class OrderGraph
    {
        public OrderMode Mode { get; set; }
        public OrderedRow[] Rows { get; set; }
        public Dictionary<int, NodeLinks> LinksById { get; set; } // key: ImageId
        public RobotMovement RobotMovement { get; set; }
    }

    public sealed class OrderedRow
    {
        public int RowIndex { get; set; }
        public ImageInfo[] Sequence { get; set; }  // already direction-applied
        public ImageInfo Head => (Sequence != null && Sequence.Length > 0) ? Sequence[0] : null;
        public ImageInfo Tail => (Sequence != null && Sequence.Length > 0) ? Sequence[Sequence.Length - 1] : null;
    }

    public sealed class NodeLinks
    {
        public int ImageId { get; set; }
        public int? HNext { get; set; }
        public int? VNext { get; set; }
    }

    public sealed class OrderedPath
    {
        public int PathIndex { get; set; }
        public int ComponentIndex { get; set; }
        public ImageInfo[] Sequence { get; set; }
    }

    public sealed class OrderedBranch
    {
        public int BranchIndex { get; set; }          // same as component index
        public int ComponentIndex { get; set; }
        public OrderedRow[] Rows { get; set; }
    }


    public sealed class OrderedGroupResult
    {
        public int GroupId { get; set; }
        public OrderComponent[] Components { get; set; }
        public double EstimateDistance { get; set; } = 0.0;
    }

    public struct Bounds2D
    {
        public double MinX, MinY, MaxX, MaxY;
        private static bool IsFinite(double v)
            => !(double.IsNaN(v) || double.IsInfinity(v));

        public static Bounds2D FromPoints(ImageInfo[] pts)
        {
            if (pts == null || pts.Length == 0)
                return new Bounds2D { MinX = 0, MinY = 0, MaxX = 1, MaxY = 1 };

            double minX = double.MaxValue; 
            double minY = double.MaxValue;
            double maxX = double.MinValue;
            double maxY = double.MinValue;

            int used = 0;
            for (int i = 0; i < pts.Length; i++)
            {
                var x = pts[i].XRobot;
                var y = pts[i].YRobot;
                if (!IsFinite(x) || !IsFinite(y)) continue;
                if (x < minX) minX = x;
                if (y < minY) minY = y;
                if (x > maxX) maxX = x;
                if (y > maxY) maxY = y;
                used++;
            }

            if (used == 0)
                return new Bounds2D { MinX = 0, MinY = 0, MaxX = 1, MaxY = 1 };

            // If all points share same X or Y, expand a bit to avoid span=0
            if (Math.Abs(maxX - minX) < 1e-9) { maxX = minX + 1; }
            if (Math.Abs(maxY - minY) < 1e-9) { maxY = minY + 1; }
            return new Bounds2D { MinX = minX, MinY = minY, MaxX = maxX, MaxY = maxY };
            
        }
    }
}
