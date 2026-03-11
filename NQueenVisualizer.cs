using System;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace NQueenSolver
{
    public partial class NQueenVisualizer : Form
    {

        Button[,] board;
        BoardConfiguration boardConfiguration;
        Color firstBlockColor;
        Color secondBlockColor;
        Solver solver;

        public NQueenVisualizer()
        {
            InitializeComponent();
            ReadConfiguration();
            CreateBoard();
            Solve();

        }

        void MapColor(ColorScheme colorScheme)
        {
            switch (colorScheme)
            {
                case ColorScheme.BeigeBrown:
                    firstBlockColor = Color.Beige;
                    secondBlockColor = Color.Brown;
                    break;
                case ColorScheme.BeigeGreen:
                    firstBlockColor = Color.Beige;
                    secondBlockColor = Color.Green;
                    break;
            }

        }
        void ReadConfiguration()
        {
            try
            {
                boardConfiguration = new()
                {
                    QCount = int.Parse(ConfigurationManager.AppSettings["qcount"]!),
                    Speed = int.Parse(ConfigurationManager.AppSettings["speed"]!),
                    ColorScheme = (ColorScheme)Enum.Parse(typeof(ColorScheme), ConfigurationManager.AppSettings["color-scheme"]!)
                };
            }
            catch (Exception)
            {
                MessageBox.Show("There was an error reading the configuration values.\nDefault configuration will be used!\n", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                boardConfiguration = new();
            }
            MapColor(boardConfiguration.ColorScheme);

        }
        void CreateBoard()
        {

            int n = boardConfiguration.QCount;


            table.RowCount = n;
            table.ColumnCount = n;


            board = new Button[n, n];

            for (int i = 0; i < n; i++)
            {
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / n));
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / n));
            }

            for (int row = 0; row < n; row++)
            {
                for (int col = 0; col < n; col++)
                {
                    Button btn = new Button();
                    btn.Dock = DockStyle.Fill;
                    btn.Margin = Padding.Empty;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.Enabled = false;
                    btn.Font = new Font("Arial", 8 * 40 * (1 / (float)n));
                    btn.TextAlign = ContentAlignment.MiddleCenter;

                    btn.ForeColor = (row + col) % 2 == 0 ? firstBlockColor : secondBlockColor;
                    btn.BackColor = (row + col) % 2 == 0 ? firstBlockColor : secondBlockColor;

                    board[row, col] = btn;
                    table.Controls.Add(btn, col, row);
                }
            }
        }
        void UpdateBoard(int[,] arrayBoard)
        {


            int n = boardConfiguration.QCount;
            for (int row = 0; row < n; row++)
            {
                for (int col = 0; col < n; col++)
                {
                    if (arrayBoard[row, col] == 1)
                    {
                        board[row, col].Text = "♕";
                        board[row, col].ForeColor = Color.Red;
                        board[row, col].BackColor = Color.Red;
                    }
                    else
                    {
                        board[row, col].ForeColor = (row + col) % 2 == 0 ? firstBlockColor : secondBlockColor;
                        board[row, col].BackColor = (row + col) % 2 == 0 ? firstBlockColor : secondBlockColor;
                        board[row, col].Text = "";
                    }

                }
            }
        }
        async void Solve()
        {
            solver = new(boardConfiguration!.QCount);

            while (!solver.IsFinished)
            {
                await Task.Delay(boardConfiguration.Speed);
                solver.Next();
                UpdateBoard(solver.Board);
            }
            if (solver.HasSolution) MessageBox.Show("The N - Queens puzzle is solved!", "Puzzle Solved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else MessageBox.Show("No Solution Exist!", "Puzzle Solved!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {

            using (Bitmap bitmap = new Bitmap(table.Width, table.Height))
            {

                table.DrawToBitmap(bitmap, new Rectangle(new Point(0,0),bitmap.Size));


                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp";
                saveDialog.Title = "Export Image";
                saveDialog.FileName = $"{boardConfiguration.QCount} Queen - {DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")}";
                saveDialog.DefaultExt = "png";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ImageFormat format = ImageFormat.Png; 
                    if (saveDialog.FilterIndex == 2) format = ImageFormat.Jpeg;
                    else if (saveDialog.FilterIndex == 3) format = ImageFormat.Bmp;

                    bitmap.Save(saveDialog.FileName, format);

                }
            }
        }


    }
}