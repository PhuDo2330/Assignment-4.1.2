using Assignment_4._1._2.Assignment_4._1._1;
using System;
using System.Windows.Forms;

namespace Assignment_4._1._2
{
    public partial class Form1 : Form
    {
        private ICalculator calculator = new MyMath();

        public Form1()
        {
            InitializeComponent();
        }

        private double GetInput(TextBox txt)
        {
            if (!double.TryParse(txt.Text.Trim(), out double result))
            {
                throw new Exception("Invalid input: " + txt.Name);
            }
            return result;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                double a = GetInput(txtNum1);
                double b = GetInput(txtNum2);
                double result = calculator.Add(a, b);
                txtResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            try
            {
                double a = GetInput(txtNum1);
                double b = GetInput(txtNum2);
                double result = calculator.Subtract(a, b);
                txtResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            try
            {
                double a = GetInput(txtNum1);
                double b = GetInput(txtNum2);
                double result = calculator.Multiply(a, b);
                txtResult.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            try
            {
                double a = GetInput(txtNum1);
                double b = GetInput(txtNum2);
                double result = calculator.Divide(a, b);
                txtResult.Text = result.ToString();
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Cannot divide by zero.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
