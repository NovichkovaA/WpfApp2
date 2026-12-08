using System;
using System.Data;
using System.Windows;

namespace WpfApp1

{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnRun_Click(object sender, RoutedEventArgs e)
        {
            int n = 10;
            int[,] source = new int[n, n];
            int[,] mainDiag = new int[n, n];
            int[,] sideDiag = new int[n, n];

            Random rand = new Random();

            // 1. Заполняем исходную матрицу
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    source[i, j] = rand.Next(-50, 50);
                }
            }

            // 2. Транспонируем по главной и побочной диагоналям
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                   
                    mainDiag[i, j] = source[j, i];

                 
                    sideDiag[i, j] = source[n - 1 - j, n - 1 - i];
                }
            }

            // 3. Выводим матрицы
            GridSource.ItemsSource = ArrayToDataTable(source).DefaultView;
            GridMain.ItemsSource = ArrayToDataTable(mainDiag).DefaultView;
            GridSide.ItemsSource = ArrayToDataTable(sideDiag).DefaultView;
        }

        // Вспомогательный метод для преобразования двумерного массива в DataTable
        private DataTable ArrayToDataTable(int[,] matrix)
        {
            DataTable dt = new DataTable();
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                dt.Columns.Add($"Col{j}", typeof(int));
            }

            for (int i = 0; i < rows; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < cols; j++)
                {
                    row[j] = matrix[i, j];
                }
                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}
