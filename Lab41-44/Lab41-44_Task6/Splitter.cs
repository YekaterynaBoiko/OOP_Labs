using System.Collections.Generic;

namespace Lab41_44_Task6
{
    /// <summary>
    /// Розбиває квадратну матрицю на окремі лінії: рядки, стовпці та дві діагоналі.
    /// </summary>
    public class Splitter
    {
        /// <summary>
        /// Повертає всі рядки, потім усі стовпці, потім дві діагоналі матриці.
        /// </summary>
        /// <param name="array">Квадратна матриця: список рядків.</param>
        /// <returns>Список ліній матриці.</returns>
        public List<List<int>> Split(List<List<int>> array)
        {
            var result = new List<List<int>>();

            var rowCount = array.Count;
            var colCount = array[0].Count;

            // рядки
            for (int r = 0; r < rowCount; ++r)
            {
                var theRow = new List<int>();
                for (int c = 0; c < colCount; ++c)
                    theRow.Add(array[r][c]);
                result.Add(theRow);
            }

            // стовпці
            for (int c = 0; c < colCount; ++c)
            {
                var theCol = new List<int>();
                for (int r = 0; r < rowCount; ++r)
                    theCol.Add(array[r][c]);
                result.Add(theCol);
            }

            // тепер діагоналі
            var diag1 = new List<int>();
            var diag2 = new List<int>();
            for (int c = 0; c < colCount; ++c)
            {
                for (int r = 0; r < rowCount; ++r)
                {
                    if (c == r)
                        diag1.Add(array[r][c]);
                    var r2 = rowCount - r - 1;
                    if (c == r2)
                        diag2.Add(array[r][c]);
                }
            }

            result.Add(diag1);
            result.Add(diag2);

            return result;
        }
    }
}
