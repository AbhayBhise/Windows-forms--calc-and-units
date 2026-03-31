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
            this.components = new System.ComponentModel.Container();
            this.centerPanel = new System.Windows.Forms.Panel();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.grpCategory = new System.Windows.Forms.GroupBox();
            this.cbCategory = new System.Windows.Forms.ComboBox();
            this.grpUnits = new System.Windows.Forms.GroupBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.cbFromUnit = new System.Windows.Forms.ComboBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.cbToUnit = new System.Windows.Forms.ComboBox();
            this.grpValues = new System.Windows.Forms.GroupBox();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.lblEquals = new System.Windows.Forms.Label();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.lblError = new System.Windows.Forms.Label();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            
            this.centerPanel.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.grpCategory.SuspendLayout();
            this.grpUnits.SuspendLayout();
            this.grpValues.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // centerPanel
            // 
            this.centerPanel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.centerPanel.Controls.Add(this.mainLayout);
            this.centerPanel.Location = new System.Drawing.Point(0, 0);
            this.centerPanel.Name = "centerPanel";
            this.centerPanel.Size = new System.Drawing.Size(500, 400);
            this.centerPanel.TabIndex = 0;
            // 
            // mainLayout
            // 
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.grpCategory, 0, 0);
            this.mainLayout.Controls.Add(this.grpUnits, 0, 1);
            this.mainLayout.Controls.Add(this.grpValues, 0, 2);
            this.mainLayout.Controls.Add(this.lblError, 0, 3);
            this.mainLayout.Controls.Add(this.pnlActions, 0, 4);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.Padding = new System.Windows.Forms.Padding(20);
            this.mainLayout.RowCount = 5;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.mainLayout.Size = new System.Drawing.Size(500, 400);
            this.mainLayout.TabIndex = 0;
            // 
            // grpCategory
            // 
            this.grpCategory.Controls.Add(this.cbCategory);
            this.grpCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpCategory.Location = new System.Drawing.Point(23, 23);
            this.grpCategory.Name = "grpCategory";
            this.grpCategory.Size = new System.Drawing.Size(454, 54);
            this.grpCategory.TabIndex = 0;
            this.grpCategory.TabStop = false;
            this.grpCategory.Text = "1. Select Category";
            // 
            // cbCategory
            // 
            this.cbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategory.Items.AddRange(new object[] {
            "Temperature",
            "Length"});
            this.cbCategory.Location = new System.Drawing.Point(15, 22);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.Size = new System.Drawing.Size(430, 23);
            this.cbCategory.TabIndex = 0;
            this.cbCategory.SelectedIndexChanged += new System.EventHandler(this.CbCategory_SelectedIndexChanged);
            // 
            // grpUnits
            // 
            this.grpUnits.Controls.Add(this.lblFrom);
            this.grpUnits.Controls.Add(this.cbFromUnit);
            this.grpUnits.Controls.Add(this.lblTo);
            this.grpUnits.Controls.Add(this.cbToUnit);
            this.grpUnits.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpUnits.Location = new System.Drawing.Point(23, 83);
            this.grpUnits.Name = "grpUnits";
            this.grpUnits.Size = new System.Drawing.Size(454, 74);
            this.grpUnits.TabIndex = 1;
            this.grpUnits.TabStop = false;
            this.grpUnits.Text = "2. Select Units";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(15, 25);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(38, 15);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "From:";
            // 
            // cbFromUnit
            // 
            this.cbFromUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFromUnit.Location = new System.Drawing.Point(70, 22);
            this.cbFromUnit.Name = "cbFromUnit";
            this.cbFromUnit.Size = new System.Drawing.Size(150, 23);
            this.cbFromUnit.TabIndex = 1;
            this.cbFromUnit.SelectedIndexChanged += new System.EventHandler(this.Control_PerformConversionTrigger);
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(240, 25);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(22, 15);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "To:";
            // 
            // cbToUnit
            // 
            this.cbToUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbToUnit.Location = new System.Drawing.Point(280, 22);
            this.cbToUnit.Name = "cbToUnit";
            this.cbToUnit.Size = new System.Drawing.Size(165, 23);
            this.cbToUnit.TabIndex = 3;
            this.cbToUnit.SelectedIndexChanged += new System.EventHandler(this.Control_PerformConversionTrigger);
            // 
            // grpValues
            // 
            this.grpValues.Controls.Add(this.txtInput);
            this.grpValues.Controls.Add(this.lblEquals);
            this.grpValues.Controls.Add(this.txtOutput);
            this.grpValues.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpValues.Location = new System.Drawing.Point(23, 163);
            this.grpValues.Name = "grpValues";
            this.grpValues.Size = new System.Drawing.Size(454, 74);
            this.grpValues.TabIndex = 2;
            this.grpValues.TabStop = false;
            this.grpValues.Text = "3. Enter Value";
            // 
            // txtInput
            // 
            this.txtInput.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtInput.Location = new System.Drawing.Point(15, 30);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(180, 29);
            this.txtInput.TabIndex = 0;
            this.toolTip.SetToolTip(this.txtInput, "Enter the numeric value to convert");
            this.txtInput.TextChanged += new System.EventHandler(this.Control_PerformConversionTrigger);
            // 
            // lblEquals
            // 
            this.lblEquals.AutoSize = true;
            this.lblEquals.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblEquals.Location = new System.Drawing.Point(210, 32);
            this.lblEquals.Name = "lblEquals";
            this.lblEquals.Size = new System.Drawing.Size(21, 21);
            this.lblEquals.TabIndex = 1;
            this.lblEquals.Text = "=";
            // 
            // txtOutput
            // 
            this.txtOutput.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtOutput.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtOutput.Location = new System.Drawing.Point(240, 30);
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.Size = new System.Drawing.Size(205, 29);
            this.txtOutput.TabIndex = 2;
            this.toolTip.SetToolTip(this.txtOutput, "Converted result appears here");
            // 
            // lblError
            // 
            this.lblError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Location = new System.Drawing.Point(23, 240);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(454, 30);
            this.lblError.TabIndex = 3;
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlActions
            // 
            this.pnlActions.Controls.Add(this.btnConvert);
            this.pnlActions.Controls.Add(this.btnReset);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActions.Location = new System.Drawing.Point(23, 273);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(454, 104);
            this.pnlActions.TabIndex = 4;
            // 
            // btnConvert
            // 
            this.btnConvert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnConvert.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.Location = new System.Drawing.Point(130, 0);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(100, 40);
            this.btnConvert.TabIndex = 0;
            this.btnConvert.Text = "Convert";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.Control_PerformConversionTrigger);
            // 
            // btnReset
            // 
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.Location = new System.Drawing.Point(240, 0);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 40);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // UnitConverterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(500, 400);
            this.Controls.Add(this.centerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.Name = "UnitConverterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Unit Converter";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Resize += new System.EventHandler(this.UnitConverterForm_Resize);
            
            this.centerPanel.ResumeLayout(false);
            this.mainLayout.ResumeLayout(false);
            this.grpCategory.ResumeLayout(false);
            this.grpUnits.ResumeLayout(false);
            this.grpUnits.PerformLayout();
            this.grpValues.ResumeLayout(false);
            this.grpValues.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            this.ResumeLayout(false);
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
