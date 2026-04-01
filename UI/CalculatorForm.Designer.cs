namespace DesktopAppAssignment.UI
{
    partial class CalculatorForm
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
            btnEquals = new Button();
            btnDecimal = new Button();
            btn0 = new Button();
            btnAdd = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btnSubtract = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btnMultiply = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btnDivide = new Button();
            btnModulo = new Button();
            btnBackspace = new Button();
            btnC = new Button();
            txtDisplay = new TextBox();
            toolTip = new ToolTip(components);
            centerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // centerPanel
            // 
            centerPanel.Anchor = AnchorStyles.None;
            centerPanel.Controls.Add(btnEquals);
            centerPanel.Controls.Add(btnDecimal);
            centerPanel.Controls.Add(btn0);
            centerPanel.Controls.Add(btnAdd);
            centerPanel.Controls.Add(btn3);
            centerPanel.Controls.Add(btn2);
            centerPanel.Controls.Add(btn1);
            centerPanel.Controls.Add(btnSubtract);
            centerPanel.Controls.Add(btn6);
            centerPanel.Controls.Add(btn5);
            centerPanel.Controls.Add(btn4);
            centerPanel.Controls.Add(btnMultiply);
            centerPanel.Controls.Add(btn9);
            centerPanel.Controls.Add(btn8);
            centerPanel.Controls.Add(btn7);
            centerPanel.Controls.Add(btnDivide);
            centerPanel.Controls.Add(btnModulo);
            centerPanel.Controls.Add(btnBackspace);
            centerPanel.Controls.Add(btnC);
            centerPanel.Controls.Add(txtDisplay);
            centerPanel.Location = new Point(0, 0);
            centerPanel.Margin = new Padding(3, 4, 3, 4);
            centerPanel.Name = "centerPanel";
            centerPanel.Size = new Size(343, 560);
            centerPanel.TabIndex = 0;
            centerPanel.Paint += centerPanel_Paint;
            // 
            // btnEquals
            // 
            btnEquals.BackColor = Color.FromArgb(0, 120, 215);
            btnEquals.Cursor = Cursors.Hand;
            btnEquals.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnEquals.ForeColor = Color.White;
            btnEquals.Location = new Point(240, 413);
            btnEquals.Margin = new Padding(3, 4, 3, 4);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(63, 67);
            btnEquals.TabIndex = 19;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = false;
            btnEquals.Click += BtnEquals_Click;
            // 
            // btnDecimal
            // 
            btnDecimal.BackColor = Color.WhiteSmoke;
            btnDecimal.Cursor = Cursors.Hand;
            btnDecimal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnDecimal.Location = new Point(166, 413);
            btnDecimal.Margin = new Padding(3, 4, 3, 4);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Size = new Size(63, 67);
            btnDecimal.TabIndex = 18;
            btnDecimal.Text = ".";
            btnDecimal.UseVisualStyleBackColor = false;
            btnDecimal.Click += NumBtn_Click;
            // 
            // btn0
            // 
            btn0.BackColor = Color.WhiteSmoke;
            btn0.Cursor = Cursors.Hand;
            btn0.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn0.Location = new Point(17, 413);
            btn0.Margin = new Padding(3, 4, 3, 4);
            btn0.Name = "btn0";
            btn0.Size = new Size(137, 67);
            btn0.TabIndex = 17;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += NumBtn_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LightGray;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnAdd.Location = new Point(240, 333);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(63, 67);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += OperatorBtn_Click;
            // 
            // btn3
            // 
            btn3.BackColor = Color.WhiteSmoke;
            btn3.Cursor = Cursors.Hand;
            btn3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn3.Location = new Point(166, 333);
            btn3.Margin = new Padding(3, 4, 3, 4);
            btn3.Name = "btn3";
            btn3.Size = new Size(63, 67);
            btn3.TabIndex = 15;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += NumBtn_Click;
            // 
            // btn2
            // 
            btn2.BackColor = Color.WhiteSmoke;
            btn2.Cursor = Cursors.Hand;
            btn2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn2.Location = new Point(91, 333);
            btn2.Margin = new Padding(3, 4, 3, 4);
            btn2.Name = "btn2";
            btn2.Size = new Size(63, 67);
            btn2.TabIndex = 14;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += NumBtn_Click;
            // 
            // btn1
            // 
            btn1.BackColor = Color.WhiteSmoke;
            btn1.Cursor = Cursors.Hand;
            btn1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn1.Location = new Point(17, 333);
            btn1.Margin = new Padding(3, 4, 3, 4);
            btn1.Name = "btn1";
            btn1.Size = new Size(63, 67);
            btn1.TabIndex = 13;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += NumBtn_Click;
            // 
            // btnSubtract
            // 
            btnSubtract.BackColor = Color.LightGray;
            btnSubtract.Cursor = Cursors.Hand;
            btnSubtract.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnSubtract.Location = new Point(240, 253);
            btnSubtract.Margin = new Padding(3, 4, 3, 4);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(63, 67);
            btnSubtract.TabIndex = 12;
            btnSubtract.Text = "-";
            btnSubtract.UseVisualStyleBackColor = false;
            btnSubtract.Click += OperatorBtn_Click;
            // 
            // btn6
            // 
            btn6.BackColor = Color.WhiteSmoke;
            btn6.Cursor = Cursors.Hand;
            btn6.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn6.Location = new Point(166, 253);
            btn6.Margin = new Padding(3, 4, 3, 4);
            btn6.Name = "btn6";
            btn6.Size = new Size(63, 67);
            btn6.TabIndex = 11;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += NumBtn_Click;
            // 
            // btn5
            // 
            btn5.BackColor = Color.WhiteSmoke;
            btn5.Cursor = Cursors.Hand;
            btn5.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn5.Location = new Point(91, 253);
            btn5.Margin = new Padding(3, 4, 3, 4);
            btn5.Name = "btn5";
            btn5.Size = new Size(63, 67);
            btn5.TabIndex = 10;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += NumBtn_Click;
            // 
            // btn4
            // 
            btn4.BackColor = Color.WhiteSmoke;
            btn4.Cursor = Cursors.Hand;
            btn4.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn4.Location = new Point(17, 253);
            btn4.Margin = new Padding(3, 4, 3, 4);
            btn4.Name = "btn4";
            btn4.Size = new Size(63, 67);
            btn4.TabIndex = 9;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += NumBtn_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.BackColor = Color.LightGray;
            btnMultiply.Cursor = Cursors.Hand;
            btnMultiply.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnMultiply.Location = new Point(240, 173);
            btnMultiply.Margin = new Padding(3, 4, 3, 4);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(63, 67);
            btnMultiply.TabIndex = 8;
            btnMultiply.Text = "*";
            btnMultiply.UseVisualStyleBackColor = false;
            btnMultiply.Click += OperatorBtn_Click;
            // 
            // btn9
            // 
            btn9.BackColor = Color.WhiteSmoke;
            btn9.Cursor = Cursors.Hand;
            btn9.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn9.Location = new Point(166, 173);
            btn9.Margin = new Padding(3, 4, 3, 4);
            btn9.Name = "btn9";
            btn9.Size = new Size(63, 67);
            btn9.TabIndex = 7;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += NumBtn_Click;
            // 
            // btn8
            // 
            btn8.BackColor = Color.WhiteSmoke;
            btn8.Cursor = Cursors.Hand;
            btn8.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn8.Location = new Point(91, 173);
            btn8.Margin = new Padding(3, 4, 3, 4);
            btn8.Name = "btn8";
            btn8.Size = new Size(63, 67);
            btn8.TabIndex = 6;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += NumBtn_Click;
            // 
            // btn7
            // 
            btn7.BackColor = Color.WhiteSmoke;
            btn7.Cursor = Cursors.Hand;
            btn7.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn7.Location = new Point(17, 173);
            btn7.Margin = new Padding(3, 4, 3, 4);
            btn7.Name = "btn7";
            btn7.Size = new Size(63, 67);
            btn7.TabIndex = 5;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += NumBtn_Click;
            // 
            // btnDivide
            // 
            btnDivide.BackColor = Color.LightGray;
            btnDivide.Cursor = Cursors.Hand;
            btnDivide.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnDivide.Location = new Point(240, 93);
            btnDivide.Margin = new Padding(3, 4, 3, 4);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(63, 67);
            btnDivide.TabIndex = 4;
            btnDivide.Text = "/";
            btnDivide.UseVisualStyleBackColor = false;
            btnDivide.Click += OperatorBtn_Click;
            // 
            // btnModulo
            // 
            btnModulo.BackColor = Color.LightGray;
            btnModulo.Cursor = Cursors.Hand;
            btnModulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnModulo.Location = new Point(166, 93);
            btnModulo.Margin = new Padding(3, 4, 3, 4);
            btnModulo.Name = "btnModulo";
            btnModulo.Size = new Size(63, 67);
            btnModulo.TabIndex = 3;
            btnModulo.Text = "%";
            btnModulo.UseVisualStyleBackColor = false;
            btnModulo.Click += OperatorBtn_Click;
            // 
            // btnBackspace
            // 
            btnBackspace.BackColor = Color.LightGray;
            btnBackspace.Cursor = Cursors.Hand;
            btnBackspace.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnBackspace.Location = new Point(91, 93);
            btnBackspace.Margin = new Padding(3, 4, 3, 4);
            btnBackspace.Name = "btnBackspace";
            btnBackspace.Size = new Size(63, 67);
            btnBackspace.TabIndex = 2;
            btnBackspace.Text = "⌫";
            btnBackspace.UseVisualStyleBackColor = false;
            btnBackspace.Click += BtnBackspace_Click;
            // 
            // btnC
            // 
            btnC.BackColor = Color.LightGray;
            btnC.Cursor = Cursors.Hand;
            btnC.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnC.Location = new Point(17, 93);
            btnC.Margin = new Padding(3, 4, 3, 4);
            btnC.Name = "btnC";
            btnC.Size = new Size(63, 67);
            btnC.TabIndex = 1;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = false;
            btnC.Click += BtnClear_Click;
            // 
            // txtDisplay
            // 
            txtDisplay.BackColor = Color.White;
            txtDisplay.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            txtDisplay.Location = new Point(17, 20);
            txtDisplay.Margin = new Padding(3, 4, 3, 4);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.ReadOnly = true;
            txtDisplay.Size = new Size(285, 61);
            txtDisplay.TabIndex = 0;
            txtDisplay.Text = "0";
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            toolTip.SetToolTip(txtDisplay, "Calculator display");
            // 
            // CalculatorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(343, 560);
            Controls.Add(centerPanel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "CalculatorForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Simple Calculator";
            WindowState = FormWindowState.Maximized;
            Resize += CalculatorForm_Resize;
            centerPanel.ResumeLayout(false);
            centerPanel.PerformLayout();
            ResumeLayout(false);

        }

        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnBackspace;
        private System.Windows.Forms.Button btnModulo;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btnDecimal;
        private System.Windows.Forms.Button btnEquals;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
