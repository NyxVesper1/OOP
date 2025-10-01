using System;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        private const int ARRAY_SIZE = 17;
        private int[] arrayX = new int[ARRAY_SIZE];
        private double[] arrayY = new double[ARRAY_SIZE];
        private (int X, double Y)[] arrayR = new (int X, double Y)[ARRAY_SIZE];
        private int countI = 0;

        private const int SIZE_A = 7;
        private const int SIZE_B = 9;
        private double[] arrayA = new double[SIZE_A];
        private double[] arrayB = new double[SIZE_B];
        private double[] arrayC = new double[SIZE_A + SIZE_B];
        private int countA = 0;
        private int countB = 0;

        private const int ROWS_M = 7;
        private const int COLS_M = 8;
        private int[,] arrayM = new int[ROWS_M, COLS_M];
        private int currentMRow = 0;
        private int currentMCol = 0;

        private int N = 0;
        private int M = 0;
        private double B = 0;
        private int[,] arrayA4;
        private int[] arrayC4;
        private int currentA4Row = 0;
        private int currentA4Col = 0;

        private Random rand = new Random();

        public Form1()
        {
            InitializeComponent();

            Manual_entry.Checked = true;
            textBoxNum.Visible = true;
            labelResMas.Text = $"Array X (0/{ARRAY_SIZE}): result";

            radioManual2.Checked = true;
            radioManual2_CheckedChanged(this, EventArgs.Empty);

            if (radioManual3 != null)
            {
                radioManual3.Checked = true;
                radioManual3_CheckedChanged(this, EventArgs.Empty);
            }
            if (radioManual4 != null)
            {
                radioManual4.Checked = true;
                radioManual4_CheckedChanged(this, EventArgs.Empty);
            }
        }

        private void HandleManualEntry()
        {
            if (string.IsNullOrWhiteSpace(textBoxNum.Text)) return;

            if (int.TryParse(textBoxNum.Text, out int val))
            {
                if (countI < ARRAY_SIZE)
                {
                    arrayX[countI] = val;
                    string currentElements = string.Join(", ", arrayX.Take(countI + 1));
                    labelResMas.Text = $"Array X ({countI + 1}/{ARRAY_SIZE}): " + currentElements;
                    countI++;
                    textBoxNum.Clear();
                }
                else
                {
                    MessageBox.Show("Array X is full!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBoxNum.Clear();
                }
            }
            else
            {
                MessageBox.Show("Invalid input! Please enter an integer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxNum.Clear();
            }
        }

        private void textBoxNum_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (Manual_entry.Checked)
                {
                    HandleManualEntry();
                }
            }
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            if (Manual_entry.Checked)
            {
                if (countI < ARRAY_SIZE)
                {
                    MessageBox.Show($"Array X is not full! Only {countI} elements entered. Press ENTER.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else if (Auto_input.Checked)
            {
                for (int i = 0; i < ARRAY_SIZE; i++)
                {
                    arrayX[i] = rand.Next(-10, 11);
                }
                countI = ARRAY_SIZE;
                labelResMas.Text = $"Array X ({ARRAY_SIZE}/{ARRAY_SIZE}): " + string.Join(", ", arrayX);
            }

            if (countI < ARRAY_SIZE) return;

            for (int i = 0; i < arrayX.Length; i++)
            {
                double xi = arrayX[i];
                if (Math.Cos(xi) > 0)
                {
                    arrayY[i] = Math.Pow(xi, 3) - 7.5;
                }
                else
                {
                    arrayY[i] = Math.Pow(xi, 2) - 5 * Math.Exp(Math.Sin(xi));
                }
            }

            double[] sortedY = arrayY.OrderBy(y => y).ToArray();
            int[] sortedX = arrayX.OrderByDescending(x => x).ToArray();

            for (int i = 0; i < ARRAY_SIZE; i++)
            {
                arrayR[i] = (sortedX[i], sortedY[i]);
            }

            arrayX = sortedX;
            arrayY = sortedY;

            labelResY.Text = "Array Y: " + string.Join(", ", arrayY.Select(y => y.ToString("F3")));
            labelResX.Text = "Array X: " + string.Join(", ", arrayX);
            labelResR.Text = "Array R: " + string.Join("; ", arrayR.Select(p => $"({p.X}, {p.Y:F3})"));
            labelResMas.Text = $"Array X ({ARRAY_SIZE}/{ARRAY_SIZE}): " + string.Join(", ", arrayX);
        }

        private void Manual_entry_CheckedChanged(object sender, EventArgs e)
        {
            if (Manual_entry.Checked)
            {
                countI = 0;
                Array.Clear(arrayX, 0, arrayX.Length);

                textBoxNum.Visible = true;
                textBoxNum.Clear();
                labelResMas.Text = $"Array X (0/{ARRAY_SIZE}): result";
                labelResY.Text = "Array Y: result";
                labelResX.Text = "Array X: result";
                labelResR.Text = "Array R: result";
            }
        }

        private void Auto_input_CheckedChanged(object sender, EventArgs e)
        {
            if (Auto_input.Checked)
            {
                textBoxNum.Visible = false;
                countI = 0;
                Array.Clear(arrayX, 0, arrayX.Length);

                labelResMas.Text = "Array X: result";
                labelResY.Text = "Array Y: result";
                labelResX.Text = "Array X: result";
                labelResR.Text = "Array R: result";
            }
        }

        private void HandleManualEntryA(TextBox textBoxInput)
        {
            if (countA >= SIZE_A)
            {
                MessageBox.Show("Array A is full. Start entering data into field B.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxInput.Clear();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxInput.Text)) return;

            if (double.TryParse(textBoxInput.Text.Replace('.', ','), out double val))
            {
                arrayA[countA] = val;
                countA++;
                textBoxInput.Clear();

                labelArrayA.Text = $"Array A ({countA}/{SIZE_A}): " + string.Join(", ", arrayA.Take(countA).Select(x => x.ToString("F2")));

                if (countA == SIZE_A)
                {
                    MessageBox.Show("Array A is full. Now fill Array B (9 elements).", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (textBoxInputB != null) textBoxInputB.Focus();
                }
            }
            else
            {
                MessageBox.Show("Invalid input! Please enter a real number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxInput.Clear();
            }
        }

        private void HandleManualEntryB(TextBox textBoxInput)
        {
            if (countB >= SIZE_B)
            {
                MessageBox.Show("Array B is full. Press the 'Process' button.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxInput.Clear();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxInput.Text)) return;

            if (double.TryParse(textBoxInput.Text.Replace('.', ','), out double val))
            {
                arrayB[countB] = val;
                countB++;
                textBoxInput.Clear();

                labelArrayB.Text = $"Array B ({countB}/{SIZE_B}): " + string.Join(", ", arrayB.Take(countB).Select(x => x.ToString("F2")));

                if (countB == SIZE_B)
                {
                    MessageBox.Show("Array B is full. Press the 'Process' button to complete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (button1 != null) button1.Focus();
                }
            }
            else
            {
                MessageBox.Show("Invalid input! Please enter a real number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxInput.Clear();
            }
        }

        private void ProcessArrays2()
        {
            double[] mergedArray = arrayA.Concat(arrayB).ToArray();
            arrayC = mergedArray.OrderByDescending(x => x).ToArray();

            labelArrayA.Text = "Array A (7): " + string.Join(", ", arrayA.Select(x => x.ToString("F2")));
            labelArrayB.Text = "Array B (9): " + string.Join(", ", arrayB.Select(x => x.ToString("F2")));
            labelArrayC.Text = "Array C: " + string.Join(", ", arrayC.Select(x => x.ToString("F2")));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioManual2.Checked)
            {
                if (countA < SIZE_A || countB < SIZE_B)
                {
                    MessageBox.Show("Arrays A and B are not fully filled. Use ENTER in the input fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else if (radioAuto2.Checked)
            {
                for (int i = 0; i < SIZE_A; i++)
                {
                    arrayA[i] = (rand.NextDouble() * 100.0) - 50.0;
                }
                for (int i = 0; i < SIZE_B; i++)
                {
                    arrayB[i] = (rand.NextDouble() * 100.0) - 50.0;
                }
                countA = SIZE_A;
                countB = SIZE_B;

                labelArrayA.Text = $"Array A ({countA}/{SIZE_A}): " + string.Join(", ", arrayA.Select(x => x.ToString("F2")));
                labelArrayB.Text = $"Array B ({countB}/{SIZE_B}): " + string.Join(", ", arrayB.Select(x => x.ToString("F2")));
            }

            ProcessArrays2();
        }

        private void radioManual2_CheckedChanged(object sender, EventArgs e)
        {
            if (textBoxInputA == null || textBoxInputB == null) return;

            if (radioManual2.Checked)
            {
                textBoxInputA.Visible = true;
                textBoxInputB.Visible = true;

                countA = 0;
                countB = 0;

                textBoxInputA.Clear();
                textBoxInputB.Clear();
                labelArrayA.Text = $"Array A (0/{SIZE_A}):";
                labelArrayB.Text = $"Array B (0/{SIZE_B}):";
                labelArrayC.Text = "Array C:";
            }
        }

        private void radioAuto2_CheckedChanged(object sender, EventArgs e)
        {
            if (textBoxInputA == null || textBoxInputB == null) return;

            if (radioAuto2.Checked)
            {
                textBoxInputA.Visible = false;
                textBoxInputB.Visible = false;

                countA = 0;
                countB = 0;

                labelArrayA.Text = "Array A:";
                labelArrayB.Text = "Array B:";
                labelArrayC.Text = "Array C:";
            }
        }

        private void textBoxInputA_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (radioManual2.Checked) HandleManualEntryA(textBoxInputA);
            }
        }

        private void textBoxInputB_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (radioManual2.Checked) HandleManualEntryB(textBoxInputB);
            }
        }

        private string DisplayMatrix3(int[,] matrix, bool fullyEntered)
        {
            string result = "";
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (fullyEntered || i < currentMRow || (i == currentMRow && j < currentMCol))
                    {
                        result += matrix[i, j].ToString().PadLeft(4);
                    }
                    else
                    {
                        result += " -- ".PadLeft(4);
                    }
                }
                result += "\n";
            }
            return result;
        }

        private void HandleManualEntryM(TextBox textBoxInput)
        {
            if (currentMRow >= ROWS_M)
            {
                MessageBox.Show("Array M is full (7x8). Press the 'Process' button.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBoxInput.Clear();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxInput.Text)) return;

            if (int.TryParse(textBoxInput.Text, out int val))
            {
                arrayM[currentMRow, currentMCol] = val;
                textBoxInput.Clear();

                currentMCol++;
                if (currentMCol >= COLS_M)
                {
                    currentMCol = 0;
                    currentMRow++;
                }

                int totalEntered = currentMRow * COLS_M + currentMCol;
                if (labelArrayM != null) labelArrayM.Text = $"Array M ({totalEntered}/{ROWS_M * COLS_M}):\n" + DisplayMatrix3(arrayM, false);

                if (currentMRow >= ROWS_M)
                {
                    MessageBox.Show("All 56 elements have been entered. Press the 'Process' button.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (buttonProcess3 != null) buttonProcess3.Focus();
                }
            }
            else
            {
                MessageBox.Show("Invalid input! Please enter an integer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxInput.Clear();
            }
        }

        private void ProcessArrayM()
        {
            int[] oddCounts = new int[COLS_M];

            for (int j = 0; j < COLS_M; j++)
            {
                int currentOddCount = 0;
                for (int i = 0; i < ROWS_M; i++)
                {
                    int element = arrayM[i, j];

                    if (element % 2 != 0)
                    {
                        currentOddCount++;
                    }
                }
                oddCounts[j] = currentOddCount;
            }

            string result = "Odd elements per column:\n";
            for (int j = 0; j < COLS_M; j++)
            {
                result += $"Col {j + 1}: {oddCounts[j]}\n";
            }

            if (labelResult3 != null) labelResult3.Text = result;
            if (labelArrayM != null) labelArrayM.Text = "Array M (7x8):\n" + DisplayMatrix3(arrayM, true);
        }

        private void buttonProcess3_Click(object sender, EventArgs e)
        {
            if (radioManual3.Checked)
            {
                if (currentMRow < ROWS_M)
                {
                    MessageBox.Show("Please fill all 56 elements manually before processing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else if (radioAuto3.Checked)
            {
                for (int i = 0; i < ROWS_M; i++)
                {
                    for (int j = 0; j < COLS_M; j++)
                    {
                        arrayM[i, j] = rand.Next(-99, 100);
                    }
                }
                currentMRow = ROWS_M;
                currentMCol = 0;
            }

            ProcessArrayM();
        }

        private void radioManual3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioManual3.Checked)
            {
                Array.Clear(arrayM, 0, arrayM.Length);
                currentMRow = 0;
                currentMCol = 0;

                if (textBoxInputM != null) textBoxInputM.Visible = true;
                if (textBoxInputM != null) textBoxInputM.Clear();

                if (labelArrayM != null) labelArrayM.Text = $"Array M (0/{ROWS_M * COLS_M}):";
                if (labelResult3 != null) labelResult3.Text = "Results will appear here.";
            }
        }

        private void radioAuto3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioAuto3.Checked)
            {
                Array.Clear(arrayM, 0, arrayM.Length);
                currentMRow = 0;
                currentMCol = 0;

                if (textBoxInputM != null) textBoxInputM.Visible = false;

                if (labelArrayM != null) labelArrayM.Text = "Array M:";
                if (labelResult3 != null) labelResult3.Text = "Results will appear here.";
            }
        }

        private void textBoxInputM_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (radioManual3.Checked)
                {
                    HandleManualEntryM(textBoxInputM);
                }
            }
        }

        private bool CheckAndInitializeMatrix()
        {
            if (textBoxN == null || textBoxM == null || textBoxB == null) return false;

            if (!int.TryParse(textBoxN.Text, out N) || N <= 0)
            {
                MessageBox.Show("Invalid N. Please enter a positive integer for rows.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!int.TryParse(textBoxM.Text, out M) || M <= 0)
            {
                MessageBox.Show("Invalid M. Please enter a positive integer for columns.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!double.TryParse(textBoxB.Text.Replace('.', ','), out B))
            {
                MessageBox.Show("Invalid B. Please enter a valid number for the threshold.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (arrayA4 == null || arrayA4.GetLength(0) != N || arrayA4.GetLength(1) != M)
            {
                arrayA4 = new int[N, M];
                currentA4Row = 0;
                currentA4Col = 0;
                labelMatrixA.Text = $"Matrix A (0/{N * M}):\n";
            }

            labelResult4.Text = "Results will appear here.";

            return true;
        }

        private string DisplayMatrix4(int[,] matrix, bool fullyEntered)
        {
            string result = "";
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (fullyEntered || i < currentA4Row || (i == currentA4Row && j < currentA4Col))
                    {
                        result += matrix[i, j].ToString().PadLeft(6);
                    }
                    else
                    {
                        result += " -- ".PadLeft(6);
                    }
                }
                result += "\n";
            }
            return result;
        }

        private void HandleManualEntryA4(TextBox textBoxInput)
        {
            if (!CheckAndInitializeMatrix()) return;

            if (currentA4Row >= N)
            {
                MessageBox.Show("Matrix A is full. Press the 'Calculate' button.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBoxInput.Clear();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxInput.Text)) return;

            if (int.TryParse(textBoxInput.Text, out int val))
            {
                arrayA4[currentA4Row, currentA4Col] = val;
                textBoxInput.Clear();

                currentA4Col++;
                if (currentA4Col >= M)
                {
                    currentA4Col = 0;
                    currentA4Row++;
                }

                int totalEntered = currentA4Row * M + currentA4Col;
                labelMatrixA.Text = $"Matrix A ({totalEntered}/{N * M}):\n" + DisplayMatrix4(arrayA4, false);

                if (currentA4Row >= N)
                {
                    MessageBox.Show("All elements have been entered. Press the 'Calculate' button.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (buttonCalculate4 != null) buttonCalculate4.Focus();
                }
            }
            else
            {
                MessageBox.Show("Invalid input! Please enter an integer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxInput.Clear();
            }
        }

        private void ProcessMatrix4()
        {
            if (arrayA4 == null || N * M == 0) return;

            double absoluteB = Math.Abs(B);
            var filteredElements = new System.Collections.Generic.List<int>();

            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    int element = arrayA4[i, j];
                    double absoluteElement = Math.Abs(element);

                    if (absoluteElement > absoluteB)
                    {
                        filteredElements.Add(element);
                    }
                }
            }

            arrayC4 = filteredElements.ToArray();
            int count = arrayC4.Length;

            labelMatrixA.Text = "Matrix A:\n" + DisplayMatrix4(arrayA4, true);
            labelResult4.Text = $"Threshold B: {B} (Abs: {absoluteB:F2})\n" +
                                 $"Count of elements > |B|: {count}\n" +
                                 $"Array C: " + string.Join(", ", arrayC4);
        }

        private void buttonProcess4_Click(object sender, EventArgs e)
        {
            if (radioManual4.Checked)
            {
                MessageBox.Show("This button is for automatic input (Autofill) only. Use 'Calculate' for manual input.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!CheckAndInitializeMatrix()) return;

            if (radioAuto4.Checked)
            {
                for (int i = 0; i < N; i++)
                {
                    for (int j = 0; j < M; j++)
                    {
                        arrayA4[i, j] = rand.Next(-99, 100);
                    }
                }
                currentA4Row = N;
                currentA4Col = 0;

                ProcessMatrix4();
            }
        }

        private void buttonCalculate4_Click(object sender, EventArgs e)
        {
            if (radioAuto4.Checked)
            {
                MessageBox.Show("This button is for manual input calculation only. Use 'Process' for automatic input.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!CheckAndInitializeMatrix()) return;

            if (arrayA4 == null || N * M == 0)
            {
                MessageBox.Show("Matrix A is not initialized. Check N, M, B.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (currentA4Row < N)
            {
                MessageBox.Show("Please fill the matrix completely before processing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ProcessMatrix4();
        }

        private void radioManual4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioManual4.Checked)
            {
                if (textBoxInputA4 != null) textBoxInputA4.Visible = true;
                labelMatrixA.Text = "Enter N, M, B and start filling.";
                labelResult4.Text = "Results will appear here.";
                if (buttonProcess4 != null) buttonProcess4.Visible = false;
                if (buttonCalculate4 != null) buttonCalculate4.Visible = true;
            }
        }

        private void radioAuto4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioAuto4.Checked)
            {
                if (textBoxInputA4 != null) textBoxInputA4.Visible = false;
                labelMatrixA.Text = "Enter N, M, B and press Process.";
                labelResult4.Text = "Results will appear here.";
                if (buttonProcess4 != null) buttonProcess4.Visible = true;
                if (buttonCalculate4 != null) buttonCalculate4.Visible = false;
            }
        }

        private void textBoxInputA4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (radioManual4.Checked)
                {
                    HandleManualEntryA4(textBoxInputA4);
                }
            }
        }

        private void NumericInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter) return;

            TextBox textBox = sender as TextBox;
            string separator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

            if (e.KeyChar == '-' && textBox.SelectionStart == 0 && !textBox.Text.Contains("-")) return;

            if ((e.KeyChar.ToString() == "," || e.KeyChar.ToString() == ".") && !textBox.Text.Contains(separator))
            {
                e.KeyChar = separator[0];
                return;
            }

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void IntInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter) return;
            if (e.KeyChar == '-' && ((TextBox)sender).SelectionStart == 0 && !((TextBox)sender).Text.Contains('-')) return;
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
    }
}