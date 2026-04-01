using System;
using System.Drawing;
using System.Windows.Forms;
using DesktopAppAssignment.Logic;

namespace DesktopAppAssignment.UI
{
    public partial class CalculatorForm : Form
    {
        private string currentOperation = "";
        private double previousValue = 0;
        private bool isOperationPerformed = false;

        public CalculatorForm()
        {
            InitializeComponent();
        }

        private void CalculatorForm_Resize(object sender, EventArgs e)
        {
            centerPanel.Left = (this.ClientSize.Width - centerPanel.Width) / 2;
            centerPanel.Top = (this.ClientSize.Height - centerPanel.Height) / 2;
        }

        private void NumBtn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (txtDisplay.Text == "0" || isOperationPerformed || txtDisplay.Text == "Error")
            {
                txtDisplay.Text = "";
            }

            isOperationPerformed = false;

            if (btn.Text == ".")
            {
                if (!txtDisplay.Text.Contains("."))
                {
                    txtDisplay.Text += string.IsNullOrEmpty(txtDisplay.Text) ? "0." : ".";
                }
            }
            else
            {
                txtDisplay.Text += btn.Text;
            }
        }

        private void OperatorBtn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (string.IsNullOrEmpty(txtDisplay.Text) || txtDisplay.Text == "Error") return;

            if (previousValue != 0 && !isOperationPerformed)
            {
                // Chain operation
                BtnEquals_Click(this, EventArgs.Empty);
            }

            if (double.TryParse(txtDisplay.Text, out double val))
            {
                currentOperation = btn.Text;
                previousValue = val;
                isOperationPerformed = true;
            }
        }

        private void BtnEquals_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentOperation) || isOperationPerformed || txtDisplay.Text == "Error") return;

            if (double.TryParse(txtDisplay.Text, out double currentValue))
            {
                try
                {
                    double result = CalculatorLogic.Calculate(previousValue, currentValue, currentOperation);
                    txtDisplay.Text = result.ToString();
                    previousValue = result;
                    isOperationPerformed = true;
                    currentOperation = ""; // Reset operation
                }
                catch (DivideByZeroException)
                {
                    txtDisplay.Text = "Cannot divide by zero";
                    previousValue = 0;
                    currentOperation = "";
                    isOperationPerformed = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    BtnClear_Click(null, null);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            previousValue = 0;
            currentOperation = "";
            isOperationPerformed = false;
        }

        private void BtnBackspace_Click(object sender, EventArgs e)
        {
            if (isOperationPerformed || txtDisplay.Text == "Error") return;

            if (txtDisplay.Text.Length > 0)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }

            if (txtDisplay.Text == "")
            {
                txtDisplay.Text = "0";
            }
        }

        private void centerPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
