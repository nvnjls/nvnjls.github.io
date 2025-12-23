using System;
using UnityEngine;

namespace Test.Story
{
    public class TestStoryVoronoiContext
    {
        public int SelectedIndex = -1;
        public Action<int> OnCellClicked;
        public Action UpdateCellState;
        public Vector4[] CellState = new Vector4[1];

        public void SetCellState(int cellIndex, int dataIndex, float x, float y, float selectAnimation)
        {
            var size = cellIndex + 1;
            if (size > CellState.Length)
            {
                Array.Resize(ref CellState, size);
            }

            CellState[cellIndex].x = x;
            CellState[cellIndex].y = y;
            CellState[cellIndex].z = dataIndex;
            CellState[cellIndex].w = selectAnimation;
        }
    }
}
