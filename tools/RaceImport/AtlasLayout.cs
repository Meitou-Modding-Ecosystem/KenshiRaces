using System.Numerics;

namespace RaceImport;

/// <summary>
/// How a body texture with parts beside it is laid out (docs/race-import.md "Textures"): the body's own image in the left
/// <see cref="BodyShare"/> of the width, the parts' images in a grid of <see cref="Columns"/> by <see cref="Rows"/> tiles filling the rest, row
/// by row in attach order. The body's uvs are squeezed into its share across; the grafted head's (below 0) stay.
/// </summary>
/// <param name="BodyShare">The share of the atlas's width the body's image keeps.</param>
/// <param name="Columns">Tiles across the parts' share.</param>
/// <param name="Rows">Tiles down it.</param>
/// <param name="WidthPerSide">The atlas's width over its height.</param>
public sealed record AtlasLayout(float BodyShare, int Columns, int Rows, float WidthPerSide)
{
    /// <summary>
    /// A fitted body's atlas: the body in the left half of a texture twice as wide as high, the parts in 2 x 2 tiles of the right half.
    /// </summary>
    public static readonly AtlasLayout Wide = new(0.5f, 2, 2, 2);

    /// <summary>
    /// The game's human body's atlas (<see cref="HumanImport"/>): the body's own 2048 square kept at its size in a texture 5/4 as wide, the
    /// parts in a column of four square tiles at the right.
    /// </summary>
    public static readonly AtlasLayout Strip = new(0.8f, 1, 4, 1.25f);

    /// <summary>
    /// Most parts the layout takes.
    /// </summary>
    public int MaxParts => Columns * Rows;

    /// <summary>
    /// A body uv in the atlas (the grafted head's, below 0, unchanged).
    /// </summary>
    public Vector2 BodyUv(Vector2 uv) => uv.Y < 0 ? uv : new Vector2(Math.Clamp(uv.X, 0, 1) * BodyShare, uv.Y);

    /// <summary>
    /// A part's uv in the atlas: its <paramref name="tile"/> (row by row) of the parts' share.
    /// </summary>
    public Vector2 PartUv(Vector2 uv, int tile)
    {
        float width = (1 - BodyShare) / Columns;
        return new(BodyShare + (tile % Columns + Math.Clamp(uv.X, 0, 1)) * width, (tile / Columns + Math.Clamp(uv.Y, 0, 1)) / Rows);
    }

    /// <summary>
    /// The pixel rectangle of <paramref name="tile"/> in an atlas <paramref name="height"/> pixels high: left, top, width, height.
    /// </summary>
    public (int X, int Y, int Width, int Height) TilePixels(int tile, int height)
    {
        int width = (int)MathF.Round(height * WidthPerSide);
        int body = (int)MathF.Round(width * BodyShare);
        int across = (width - body) / Columns;
        int down = height / Rows;
        return (body + tile % Columns * across, tile / Columns * down, across, down);
    }
}
