using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CalculatorPrivateAssembly;

namespace BasicCalculator
{
    public partial class Form1 : Form
    {

        BasicComputation basicComputation = new BasicComputation();
        
        public Form1()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, EventArgs e)
        {

            double firstNum = Convert.ToDouble(Num1Text.Text);
            double secondNum = Convert.ToDouble(Num2Text.Text);

            if (OperationCB.SelectedIndex == 0)
            {
                double answer = CalculatorPrivateAssembly.BasicComputation.Addition(firstNum, secondNum);

                TotalLabel.Text = "TOTAL: " + answer.ToString();

            }
            else if (OperationCB.SelectedIndex == 1)
            {
                double answer = CalculatorPrivateAssembly.BasicComputation.Subtraction(firstNum, secondNum);

                TotalLabel.Text = "TOTAL: " + answer.ToString();
            }
            else if (OperationCB.SelectedIndex == 2)
            {
                double answer = CalculatorPrivateAssembly.BasicComputation.Multiplication(firstNum, secondNum);

                TotalLabel.Text = "TOTAL: " + answer.ToString();
            }
            else if (OperationCB.SelectedIndex == 3)
            {
                double answer = CalculatorPrivateAssembly.BasicComputation.Division(firstNum, secondNum);

                TotalLabel.Text = "TOTAL: " + answer.ToString();

            }

        }
    }
}
