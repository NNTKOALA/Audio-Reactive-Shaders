using UnityEngine;

namespace AudioReactiveShader
{
    public class EqualizerGenerator : MonoBehaviour
    {
        private const string COLUMN_NAME_FORMAT = "Column_{0:00}";
        private const string CELL_NAME_FORMAT = "Cell_{0:00}";

        [Header("Prefabs")]
        [SerializeField] private RectTransform columnPrefab;
        [SerializeField] private EqualizerCell cellPrefab;

        [Header("Layout")]
        [SerializeField] private RectTransform columnsContainer;
        [SerializeField] private int columnCount = 16;
        [SerializeField] private int cellsPerColumn = 10;

        [Header("Gradient (Bottom to Top)")]
        [SerializeField] private Gradient colorGradient;

        private EqualizerCell[][] columns;

        public EqualizerCell[][] Columns
        {
            get { return this.columns; }
        }

        private void Awake()
        {
            this.Generate();
        }

        [ContextMenu("Generate Now")]
        public void Generate()
        {
            if (this.columnPrefab == null || this.cellPrefab == null || this.columnsContainer == null)
            {
                Debug.LogError("[EqualizerGenerator] Thieu reference prefab hoac container.");
                return;
            }

            this.ClearExisting();

            this.columns = new EqualizerCell[this.columnCount][];

            for (int columnIndex = 0; columnIndex < this.columnCount; columnIndex++)
            {
                this.columns[columnIndex] = this.GenerateColumn(columnIndex);
            }
        }

        private EqualizerCell[] GenerateColumn(int columnIndex)
        {
            RectTransform column = Instantiate(this.columnPrefab, this.columnsContainer);
            column.name = string.Format(COLUMN_NAME_FORMAT, columnIndex);

            EqualizerCell[] cells = new EqualizerCell[this.cellsPerColumn];

            for (int cellIndex = 0; cellIndex < this.cellsPerColumn; cellIndex++)
            {
                cells[cellIndex] = this.GenerateCell(column, cellIndex);
            }

            return cells;
        }

        private EqualizerCell GenerateCell(RectTransform column, int cellIndex)
        {
            EqualizerCell cell = Instantiate(this.cellPrefab, column);
            cell.name = string.Format(CELL_NAME_FORMAT, cellIndex);
            cell.Image.raycastTarget = false;

            float t;
            if (this.cellsPerColumn <= 1)
            {
                t = 0f;
            }
            else
            {
                t = (float)cellIndex / (this.cellsPerColumn - 1);
            }

            cell.BaseColor = this.colorGradient.Evaluate(t);
            cell.SetLit(false);

            return cell;
        }

        private void ClearExisting()
        {
            for (int i = this.columnsContainer.childCount - 1; i >= 0; i--)
            {
                Transform child = this.columnsContainer.GetChild(i);

                if (Application.isPlaying)
                {
                    Destroy(child.gameObject);
                }
                else
                {
                    DestroyImmediate(child.gameObject);
                }
            }
        }
    }
}