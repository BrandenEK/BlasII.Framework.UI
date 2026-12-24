using System;
using UnityEngine;

namespace BlasII.Framework.UI;

/// <summary>
/// Settings used when creating a new RectTransform
/// </summary>
public class RectCreationOptions
{
    /// <summary> Default: "New Rect" </summary>
    public string Name { get; init; } = "New Rect";

    /// <summary> Default: Canvas </summary>
    public Transform Parent { get; init; } = UIModder.Parents.Canvas;

    /// <summary> Default: (0.5, 0.5) </summary>
    public Vector2 Pivot { get; init; } = new Vector2(0.5f, 0.5f);

    /// <summary> Default: (0.5, 0.5) </summary>
    public Vector2 AnchorX { get; init; } = new Vector2(0.5f, 0.5f);

    /// <summary> Default: (0.5, 0.5) </summary>
    public Vector2 AnchorY { get; init; } = new Vector2(0.5f, 0.5f);

    /// <summary> Default: (0, 0) </summary>
    public Vector2 Position { get; init; } = Vector2.zero;

    /// <summary> Default: (100, 100) </summary>
    public Vector2 Size { get; init; } = new Vector2(100, 100);

    /// <summary> Default: (0, 0) </summary>
    public Vector2 OffsetX { get; init; } = Vector2.zero;

    /// <summary> Default: (0, 0) </summary>
    public Vector2 OffsetY { get; init; } = Vector2.zero;

    /// <summary> Default: (0.5, 0.5) </summary>
    [Obsolete("Use AnchorX instead")]
    public Vector2 XRange
    {
        get => AnchorX;
        init => AnchorX = value;
    }

    /// <summary> Default: (0.5, 0.5) </summary>
    [Obsolete("Use AnchorY instead")]
    public Vector2 YRange
    {
        get => AnchorY;
        init => AnchorY = value;
    }
}
