namespace Assignment_4._1._2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtNum1;
        private System.Windows.Forms.TextBox txtNum2;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btnDivide;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            txtResult = new TextBox();
            btnAdd = new Button();
            btnSubtract = new Button();
            btnMultiply = new Button();
            btnDivide = new Button();

            // txtNum1
            txtNum1.Location = new Point(30, 30);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(100, 23);

            // txtNum2
            txtNum2.Location = new Point(30, 70);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(100, 23);

            // txtResult
            txtResult.Location = new Point(30, 110);
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(100, 23);
            txtResult.ReadOnly = true;

            // btnAdd
            btnAdd.Location = new Point(160, 30);
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;

            // btnSubtract
            btnSubtract.Location = new Point(160, 70);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Text = "Subtract";
            btnSubtract.Click += btnSubtract_Click;

            // btnMultiply
            btnMultiply.Location = new Point(160, 110);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Text = "Multiply";
            btnMultiply.Click += btnMultiply_Click;

            // btnDivide
            btnDivide.Location = new Point(160, 150);
            btnDivide.Name = "btnDivide";
            btnDivide.Text = "Divide";
            btnDivide.Click += btnDivide_Click;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 200);
            Controls.Add(txtNum1);
            Controls.Add(txtNum2);
            Controls.Add(txtResult);
            Controls.Add(btnAdd);
            Controls.Add(btnSubtract);
            Controls.Add(btnMultiply);
            Controls.Add(btnDivide);
            Name = "Form1";
            Text = "Calculator";
        }
    }
}
