using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab6_Variant1
{
    public partial class Form1 : Form
    {
        private int[,] matrix;
        private const int Size = 20000;

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            btnGenerate.Enabled = false;
            lblStatus.Text = "Статус: Виділення пам'яті та генерація чисел...";
            progressBar.Style = ProgressBarStyle.Marquee;

            try
            {
                await Task.Run(() => {
                    matrix = new int[Size, Size];
                    Random rnd = new Random();
                    for (int i = 0; i < Size; i++)
                        for (int j = 0; j < Size; j++)
                            matrix[i, j] = rnd.Next(1, 1000000);
                    matrix[rnd.Next(Size), rnd.Next(Size)] = 99999999;
                });
                lblStatus.Text = "Статус: Масив 20,000x20,000 готовий.";
                btnFindMax.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка (можливо, не x64): " + ex.Message);
            }
            finally
            {
                progressBar.Style = ProgressBarStyle.Blocks;
                btnGenerate.Enabled = true;
            }
        }

        private void btnFindMax_Click(object sender, EventArgs e)
        {
            txtResults.Clear();
            Stopwatch sw = new Stopwatch();

            sw.Start();
            int maxS = int.MinValue;
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    if (matrix[i, j] > maxS) maxS = matrix[i, j];
            sw.Stop();
            long tS = sw.ElapsedMilliseconds;

            sw.Restart();
            int maxP = int.MinValue;
            object locker = new object();
            Parallel.For(0, Size, i => {
                int localMax = int.MinValue;
                for (int j = 0; j < Size; j++)
                    if (matrix[i, j] > localMax) localMax = matrix[i, j];
                lock (locker) { if (localMax > maxP) maxP = localMax; }
            });
            sw.Stop();
            long tP = sw.ElapsedMilliseconds;

            txtResults.AppendText($"Максимум: {maxP}\r\n");
            txtResults.AppendText($"Послідовно: {tS} мс\r\n");
            txtResults.AppendText($"Паралельно: {tP} мс\r\n");
            txtResults.AppendText($"Прискорення: {Math.Round((double)tS / tP, 2)}x\r\n");
        }
    }
}