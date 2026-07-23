using UnityEngine;

namespace AudioReactiveShader
{
    public class EqualizerController : MonoBehaviour
    {
        [SerializeField] private EqualizerGenerator generator;
        [SerializeField] private AudioSpectrumProvider spectrumProvider;

        [Header("Peak Indicator")]
        [SerializeField] private bool usePeak = true;
        [SerializeField] private float peakFallSpeed = 0.6f;
        [SerializeField] private Color peakColor = Color.white;

        private float[] peakHeights;
        private int[] peakCellIndex;

        private void Start()
        {
            int columnCount = this.generator.Columns.Length;
            this.peakHeights = new float[columnCount];
            this.peakCellIndex = new int[columnCount];

            for (int columnIndex = 0; columnIndex < columnCount; columnIndex++)
            {
                this.peakCellIndex[columnIndex] = -1;
            }
        }

        private void Update()
        {
            if (this.generator.Columns == null || this.spectrumProvider == null)
            {
                return;
            }

            float[] bandValues = this.spectrumProvider.BandValues;
            EqualizerCell[][] columns = this.generator.Columns;

            for (int columnIndex = 0; columnIndex < columns.Length; columnIndex++)
            {
                float value;
                if (columnIndex < bandValues.Length)
                {
                    value = bandValues[columnIndex];
                }
                else
                {
                    value = 0f;
                }

                this.UpdateColumnCells(columns[columnIndex], value);

                if (this.usePeak)
                {
                    this.UpdatePeak(columnIndex, columns[columnIndex], value);
                }
            }
        }

        private void UpdateColumnCells(EqualizerCell[] cells, float value)
        {
            int litCount = Mathf.Clamp(Mathf.RoundToInt(value * cells.Length), 0, cells.Length);

            for (int cellIndex = 0; cellIndex < cells.Length; cellIndex++)
            {
                cells[cellIndex].SetLit(cellIndex < litCount);
            }
        }

        private void UpdatePeak(int columnIndex, EqualizerCell[] cells, float currentValue)
        {
            if (currentValue > this.peakHeights[columnIndex])
            {
                this.peakHeights[columnIndex] = currentValue;
            }
            else
            {
                this.peakHeights[columnIndex] = Mathf.Max(
                    0f,
                    this.peakHeights[columnIndex] - this.peakFallSpeed * Time.deltaTime
                );
            }

            int cellsPerColumn = cells.Length;
            int newPeakIndex = Mathf.Clamp(
                Mathf.RoundToInt(this.peakHeights[columnIndex] * cellsPerColumn) - 1,
                -1,
                cellsPerColumn - 1
            );

            int oldPeakIndex = this.peakCellIndex[columnIndex];

            if (oldPeakIndex == newPeakIndex)
            {
                return;
            }

            if (oldPeakIndex >= 0 && oldPeakIndex < cellsPerColumn)
            {
                cells[oldPeakIndex].RestoreBaseColor();
            }

            if (newPeakIndex >= 0 && newPeakIndex < cellsPerColumn)
            {
                cells[newPeakIndex].SetColorOverride(this.peakColor);
            }

            this.peakCellIndex[columnIndex] = newPeakIndex;
        }
    }
}