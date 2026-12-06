using System.Drawing;
using System.Windows.Forms;
namespace Lab01
{
    partial class Form1
    {
        private TextBox txtFirst, txtSecond;
        private Label lblResult, lblFirst, lblSecond, lblResultTitle;
        private Button btnAdd, btnSubtract, btnMultiply, btnDivide, btnClear;
        private void InitializeComponent()
        {
            txtFirst = new TextBox();
            txtSecond = new TextBox();
            lblResult = new Label();
            lblFirst = new Label();
            lblSecond = new Label();
            lblResultTitle = new Label();
            btnAdd = new Button();
            btnSubtract = new Button();
            btnMultiply = new Button();
            btnDivide = new Button();
            btnClear = new Button();
            SuspendLayout();
            txtFirst.Name = "txtFirst"; txtFirst.Location = new Point(150, 30); txtFirst.Size = new Size(200, 25); txtFirst.TabIndex = 0;
            txtSecond.Name = "txtSecond"; txtSecond.Location = new Point(150, 70); txtSecond.Size = new Size(200, 25); txtSecond.TabIndex = 1;
            lblFirst.Name = "lblFirst"; lblFirst.Text = "First number"; lblFirst.Location = new Point(20, 33); lblFirst.AutoSize = true;
            lblSecond.Name = "lblSecond"; lblSecond.Text = "Second number"; lblSecond.Location = new Point(20, 73); lblSecond.AutoSize = true;
            btnAdd.Name = "btnAdd"; btnAdd.Text = "+"; btnAdd.Location = new Point(20, 120); btnAdd.Size = new Size(75, 32); btnAdd.TabIndex = 2; btnAdd.Click += btnAdd_Click;
            btnSubtract.Name = "btnSubtract"; btnSubtract.Text = "-"; btnSubtract.Location = new Point(105, 120); btnSubtract.Size = new Size(75, 32); btnSubtract.TabIndex = 3; btnSubtract.Click += btnSubtract_Click;
            btnMultiply.Name = "btnMultiply"; btnMultiply.Text = "*"; btnMultiply.Location = new Point(190, 120); btnMultiply.Size = new Size(75, 32); btnMultiply.TabIndex = 4; btnMultiply.Click += btnMultiply_Click;
            btnDivide.Name = "btnDivide"; btnDivide.Text = "/"; btnDivide.Location = new Point(275, 120); btnDivide.Size = new Size(75, 32); btnDivide.TabIndex = 5; btnDivide.Click += btnDivide_Click;
            lblResultTitle.Name = "lblResultTitle"; lblResultTitle.Text = "Result:"; lblResultTitle.Location = new Point(20, 178); lblResultTitle.AutoSize = true;
            lblResult.Name = "lblResult"; lblResult.Text = "—"; lblResult.Location = new Point(150, 178); lblResult.AutoSize = true;
            btnClear.Name = "btnClear"; btnClear.Text = "Clear"; btnClear.Location = new Point(20, 220); btnClear.Size = new Size(330, 32); btnClear.TabIndex = 6; btnClear.Click += btnClear_Click;
            Controls.AddRange(new Control[] { lblFirst, lblSecond, txtFirst, txtSecond, btnAdd, btnSubtract, btnMultiply, btnDivide, lblResultTitle, lblResult, btnClear });
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(375, 275);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lab 01 Calculator";
            Name = "Form1";
            AcceptButton = btnAdd;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}