using System;
using System.Drawing;
using System.Windows.Forms;
using DesktopAppAssignment.Logic;

namespace DesktopAppAssignment.UI
{
    public partial class UnitConverterForm : Form
    {
        public UnitConverterForm()
        {
            InitializeComponent();
            SetupInitialState();
        }

        private void UnitConverterForm_Resize(object sender, EventArgs e)
        {
            centerPanel.Left = (this.ClientSize.Width - centerPanel.Width) / 2;
            centerPanel.Top = (this.ClientSize.Height - centerPanel.Height) / 2;
        }

        private void SetupInitialState()
        {
            cbCategory.SelectedIndex = 0; // Triggers CbCategory_SelectedIndexChanged
            txtInput.Text = "0";
        }

        private void CbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            string category = cbCategory.SelectedItem.ToString();

            cbFromUnit.Items.Clear();
            cbToUnit.Items.Clear();

            if (category == UnitConverterLogic.CategoryTemperature)
            {
                string[] tempUnits = { UnitConverterLogic.TempCelsius, UnitConverterLogic.TempFahrenheit, UnitConverterLogic.TempKelvin };
                cbFromUnit.Items.AddRange(tempUnits);
                cbToUnit.Items.AddRange(tempUnits);
            }
            else if (category == UnitConverterLogic.CategoryLength)
            {
                string[] lengthUnits = { UnitConverterLogic.LengthMeter, UnitConverterLogic.LengthKilometer, UnitConverterLogic.LengthMile, UnitConverterLogic.LengthFoot };
                cbFromUnit.Items.AddRange(lengthUnits);
                cbToUnit.Items.AddRange(lengthUnits);
            }

            if (cbFromUnit.Items.Count > 0)
            {
                cbFromUnit.SelectedIndex = 0;
                cbToUnit.SelectedIndex = cbToUnit.Items.Count > 1 ? 1 : 0;
            }

            PerformConversion();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtInput.Text = "0";
            lblError.Text = "";
            SetupInitialState();
        }

        private void Control_PerformConversionTrigger(object sender, EventArgs e)
        {
            PerformConversion();
        }

        private void PerformConversion()
        {
            if (cbFromUnit.SelectedItem == null || cbToUnit.SelectedItem == null)
                return;

            string fromUnit = cbFromUnit.SelectedItem.ToString();
            string toUnit = cbToUnit.SelectedItem.ToString();
            string category = cbCategory.SelectedItem.ToString();

            // Clear errors
            lblError.Text = "";

            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                txtOutput.Text = "";
                return;
            }

            if (!double.TryParse(txtInput.Text, out double inputValue))
            {
                lblError.Text = "Please enter a valid numeric value.";
                txtOutput.Text = "";
                return;
            }

            try
            {
                double result = 0;
                if (category == UnitConverterLogic.CategoryTemperature)
                {
                    result = UnitConverterLogic.ConvertTemperature(inputValue, fromUnit, toUnit);
                }
                else if (category == UnitConverterLogic.CategoryLength)
                {
                    // Negative lengths checking
                    if (inputValue < 0)
                    {
                        lblError.Text = "Length cannot be negative.";
                        txtOutput.Text = "";
                        return;
                    }
                    result = UnitConverterLogic.ConvertLength(inputValue, fromUnit, toUnit);
                }

                txtOutput.Text = Math.Round(result, 4).ToString();
            }
            catch (Exception ex)
            {
                lblError.Text = $"Error during conversion: {ex.Message}";
                txtOutput.Text = "Error";
            }
        }

        private void grpValues_Enter(object sender, EventArgs e)
        {

        }
    }
}
