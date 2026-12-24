using UnityEngine;
using UnityEngine.Tilemaps;

namespace HacHo
{
    /// <summary>
    /// One tile asset for a whole seamless ground strip (e.g. man1_soi_vat_dat.png, 352 x 128 px =
    /// 22 x 8 tiles of 16 px). Paint any rectangle with it and every cell picks its own slice:
    ///   column = world cell X modulo the strip width, so the art repeats without a seam;
    ///   row    = how many cells of this same tile are stacked above it (0 = top of the column).
    /// Row 0 holds the grass tufts above the walk line and has no collider; the walk surface is the top
    /// edge of row 1. A raised step painted with the same tile gets its own tufts on top. Cells deeper
    /// than the strip repeat its last row of soil.
    /// Only evaluated when the tilemap refreshes (painting, loading), never per frame.
    /// </summary>
    [CreateAssetMenu(fileName = "GroundStripTile", menuName = "HacHo/Art/Ground Strip Tile")]
    public class GroundStripTile : TileBase
    {
        [Tooltip("Slices of the strip, row by row from the top, left to right (columns x rows).")]
        [SerializeField] private Sprite[] sprites = new Sprite[0];

        [Tooltip("Tiles across the strip (352 px / 16 = 22).")]
        [Min(1)] [SerializeField] private int columns = 22;

        [Tooltip("Tiles down the strip (128 px / 16 = 8).")]
        [Min(1)] [SerializeField] private int rows = 8;

        [Tooltip("Top rows drawn above the walk line (grass tufts): no collider.")]
        [Min(0)] [SerializeField] private int surfaceRows = 1;

        public int Columns => columns;
        public int Rows => rows;
        public int SurfaceRows => surfaceRows;

        public void Configure(Sprite[] slices, int columnCount, int rowCount, int noColliderRows)
        {
            sprites = slices;
            columns = Mathf.Max(1, columnCount);
            rows = Mathf.Max(1, rowCount);
            surfaceRows = Mathf.Clamp(noColliderRows, 0, rows);
        }

        /// <summary>Strip row used by a cell that has <paramref name="sameTilesAbove"/> cells of this tile above it.</summary>
        public int RowForDepth(int sameTilesAbove) => Mathf.Clamp(sameTilesAbove, 0, rows - 1);

        /// <summary>Strip column used by world cell X (repeats every <see cref="Columns"/> cells, also for negative X).</summary>
        public int ColumnForCell(int cellX) => ((cellX % columns) + columns) % columns;

        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            tileData.color = Color.white;
            tileData.transform = Matrix4x4.identity;
            tileData.flags = TileFlags.LockTransform | TileFlags.LockColor;
            tileData.gameObject = null;

            int depth = 0;
            while (depth < rows - 1 && tilemap.GetTile(position + new Vector3Int(0, depth + 1, 0)) == this)
            {
                depth++;
            }

            int index = RowForDepth(depth) * columns + ColumnForCell(position.x);
            tileData.sprite = sprites != null && index < sprites.Length ? sprites[index] : null;
            tileData.colliderType = depth < surfaceRows ? Tile.ColliderType.None : Tile.ColliderType.Grid;
        }

        public override void RefreshTile(Vector3Int position, ITilemap tilemap)
        {
            // Painting or erasing a cell changes the depth of the cells below it.
            for (int i = 0; i < rows; i++)
            {
                tilemap.RefreshTile(position + new Vector3Int(0, -i, 0));
            }
        }
    }
}
