using System;
using System.Windows.Forms;

namespace DesktopAppAssignment.UI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            centerPanel.Left = (this.ClientSize.Width - centerPanel.Width) / 2;
            centerPanel.Top = (this.ClientSize.Height - centerPanel.Height) / 2;
        }

        private void btnUnitConverter_Click(object sender, EventArgs e)
        {
            UnitConverterForm form = new UnitConverterForm();
            form.ShowDialog();
        }

        private void btnCalculator_Click(object sender, EventArgs e)
        {
            CalculatorForm form = new CalculatorForm();
            form.ShowDialog();
        }
    }
}
