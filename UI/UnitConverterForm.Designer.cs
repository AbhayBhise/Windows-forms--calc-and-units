namespace DesktopAppAssignment.UI
{
    partial class UnitConverterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            centerPanel = new Panel();
            mainLayout = new TableLayoutPanel();
            grpCategory = new GroupBox();
            cbCategory = new ComboBox();
            grpUnits = new GroupBox();
            lblFrom = new Label();
            cbFromUnit = new ComboBox();
            lblTo = new Label();
            cbToUnit = new ComboBox();
            grpValues = new GroupBox();
            txtInput = new TextBox();
            lblEquals = new Label();
            txtOutput = new TextBox();
            lblError = new Label();
            pnlActions = new Panel();
            btnConvert = new Button();
            btnReset = new Button();
            toolTip = new ToolTip(components);
            centerPanel.SuspendLayout();
            mainLayout.SuspendLayout();
            grpCategory.SuspendLayout();
            grpUnits.SuspendLayout();
            grpValues.SuspendLayout();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // centerPanel
            // 
            centerPanel.Anchor = AnchorStyles.None;
            centerPanel.Controls.Add(mainLayout);
            centerPanel.Location = new Point(0, 0);
            centerPanel.Margin = new Padding(3, 4, 3, 4);
            centerPanel.Name = "centerPanel";
            centerPanel.Size = new Size(571, 533);
            centerPanel.TabIndex = 0;
            // 
            // mainLayout
            // 
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(grpCategory, 0, 0);
            mainLayout.Controls.Add(grpUnits, 0, 1);
            mainLayout.Controls.Add(grpValues, 0, 2);
            mainLayout.Controls.Add(lblError, 0, 3);
            mainLayout.Controls.Add(pnlActions, 0, 4);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Margin = new Padding(3, 4, 3, 4);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(23, 27, 23, 27);
            mainLayout.RowCount = 5;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 107F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 107F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            mainLayout.Size = new Size(571, 533);
            mainLayout.TabIndex = 0;
            // 
            // grpCategory
            // 
            grpCategory.Controls.Add(cbCategory);
            grpCategory.Dock = DockStyle.Fill;
            grpCategory.Location = new Point(26, 31);
            grpCategory.Margin = new Padding(3, 4, 3, 4);
            grpCategory.Name = "grpCategory";
            grpCategory.Padding = new Padding(3, 4, 3, 4);
            grpCategory.Size = new Size(519, 72);
            grpCategory.TabIndex = 0;
            grpCategory.TabStop = false;
            grpCategory.Text = "1. Select Category";
            // 
            // cbCategory
            // 
            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategory.Items.AddRange(new object[] { "Temperature", "Length" });
            cbCategory.Location = new Point(17, 29);
            cbCategory.Margin = new Padding(3, 4, 3, 4);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(491, 28);
            cbCategory.TabIndex = 0;
            cbCategory.SelectedIndexChanged += CbCategory_SelectedIndexChanged;
            // 
            // grpUnits
            // 
            grpUnits.Controls.Add(lblFrom);
            grpUnits.Controls.Add(cbFromUnit);
            grpUnits.Controls.Add(lblTo);
            grpUnits.Controls.Add(cbToUnit);
            grpUnits.Dock = DockStyle.Fill;
            grpUnits.Location = new Point(26, 111);
            grpUnits.Margin = new Padding(3, 4, 3, 4);
            grpUnits.Name = "grpUnits";
            grpUnits.Padding = new Padding(3, 4, 3, 4);
            grpUnits.Size = new Size(519, 99);
            grpUnits.TabIndex = 1;
            grpUnits.TabStop = false;
            grpUnits.Text = "2. Select Units";
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(17, 33);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(46, 20);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "From:";
            // 
            // cbFromUnit
            // 
            cbFromUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFromUnit.Location = new Point(80, 29);
            cbFromUnit.Margin = new Padding(3, 4, 3, 4);
            cbFromUnit.Name = "cbFromUnit";
            cbFromUnit.Size = new Size(171, 28);
            cbFromUnit.TabIndex = 1;
            cbFromUnit.SelectedIndexChanged += Control_PerformConversionTrigger;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(274, 33);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(28, 20);
            lblTo.TabIndex = 2;
            lblTo.Text = "To:";
            // 
            // cbToUnit
            // 
            cbToUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cbToUnit.Location = new Point(320, 29);
            cbToUnit.Margin = new Padding(3, 4, 3, 4);
            cbToUnit.Name = "cbToUnit";
            cbToUnit.Size = new Size(188, 28);
            cbToUnit.TabIndex = 3;
            cbToUnit.SelectedIndexChanged += Control_PerformConversionTrigger;
            // 
            // grpValues
            // 
            grpValues.Controls.Add(txtInput);
            grpValues.Controls.Add(lblEquals);
            grpValues.Controls.Add(txtOutput);
            grpValues.Dock = DockStyle.Fill;
            grpValues.Location = new Point(26, 218);
            grpValues.Margin = new Padding(3, 4, 3, 4);
            grpValues.Name = "grpValues";
            grpValues.Padding = new Padding(3, 4, 3, 4);
            grpValues.Size = new Size(519, 99);
            grpValues.TabIndex = 2;
            grpValues.TabStop = false;
            grpValues.Text = "3. Enter Value";
            grpValues.Enter += grpValues_Enter;
            // 
            // txtInput
            // 
            txtInput.Font = new Font("Segoe UI", 12F);
            txtInput.Location = new Point(17, 40);
            txtInput.Margin = new Padding(3, 4, 3, 4);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(205, 34);
            txtInput.TabIndex = 0;
            toolTip.SetToolTip(txtInput, "Enter the numeric value to convert");
            txtInput.TextChanged += Control_PerformConversionTrigger;
            // 
            // lblEquals
            // 
            lblEquals.AutoSize = true;
            lblEquals.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEquals.Location = new Point(240, 43);
            lblEquals.Name = "lblEquals";
            lblEquals.Size = new Size(26, 28);
            lblEquals.TabIndex = 1;
            lblEquals.Text = "=";
            // 
            // txtOutput
            // 
            txtOutput.BackColor = Color.WhiteSmoke;
            txtOutput.Font = new Font("Segoe UI", 12F);
            txtOutput.Location = new Point(274, 40);
            txtOutput.Margin = new Padding(3, 4, 3, 4);
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(234, 34);
            txtOutput.TabIndex = 2;
            toolTip.SetToolTip(txtOutput, "Converted result appears here");
            // 
            // lblError
            // 
            lblError.Dock = DockStyle.Fill;
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(26, 321);
            lblError.Name = "lblError";
            lblError.Size = new Size(519, 40);
            lblError.TabIndex = 3;
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnConvert);
            pnlActions.Controls.Add(btnReset);
            pnlActions.Dock = DockStyle.Fill;
            pnlActions.Location = new Point(26, 365);
            pnlActions.Margin = new Padding(3, 4, 3, 4);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(519, 137);
            pnlActions.TabIndex = 4;
            // 
            // btnConvert
            // 
            btnConvert.BackColor = Color.FromArgb(0, 120, 215);
            btnConvert.Cursor = Cursors.Hand;
            btnConvert.ForeColor = Color.White;
            btnConvert.Location = new Point(149, 0);
            btnConvert.Margin = new Padding(3, 4, 3, 4);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(114, 53);
            btnConvert.TabIndex = 0;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = false;
            btnConvert.Click += Control_PerformConversionTrigger;
            // 
            // btnReset
            // 
            btnReset.Cursor = Cursors.Hand;
            btnReset.Location = new Point(274, 0);
            btnReset.Margin = new Padding(3, 4, 3, 4);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(114, 53);
            btnReset.TabIndex = 1;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += BtnReset_Click;
            // 
            // UnitConverterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(571, 533);
            Controls.Add(centerPanel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "UnitConverterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Unit Converter";
            WindowState = FormWindowState.Maximized;
            Resize += UnitConverterForm_Resize;
            centerPanel.ResumeLayout(false);
            mainLayout.ResumeLayout(false);
            grpCategory.ResumeLayout(false);
            grpUnits.ResumeLayout(false);
            grpUnits.PerformLayout();
            grpValues.ResumeLayout(false);
            grpValues.PerformLayout();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.GroupBox grpCategory;
        private System.Windows.Forms.ComboBox cbCategory;
        private System.Windows.Forms.GroupBox grpUnits;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.ComboBox cbFromUnit;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.ComboBox cbToUnit;
        private System.Windows.Forms.GroupBox grpValues;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Label lblEquals;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
