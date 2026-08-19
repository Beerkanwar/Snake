using UnityEngine;

public enum SegmentType {
    Head,
    Body,
    LBend,
    Tail
}

public class SnakeSegmentData {
    public Vector2Int Position { get; set; }
    public Vector2Int Direction { get; set; }
    public SegmentType Type { get; set; }

    public SnakeSegmentData() {
        Position = Vector2Int.zero;
        Direction = Vector2Int.zero;
        Type = SegmentType.Head;
    }

    public SnakeSegmentData(Vector2Int position, Vector2Int direction, SegmentType type) {
        Position = position;
        Direction = direction;
        Type = type;
    }

    public void UpdateData(Vector2Int position, Vector2Int direction, SegmentType type) {
        Position = position;
        Direction = direction;
        Type = type;
    }
}
