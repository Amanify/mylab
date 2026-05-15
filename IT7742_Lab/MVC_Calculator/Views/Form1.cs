using System;
using System.Windows.Forms;
using MVC_Calculator.Controllers;

namespace MVC_Calculator.Views
{
    // ===============================================================
    // VIEW
    // Only handles UI events and display.
    // ALL business logic is delegated to the Controller.
    // ===============================================================
    public partial class Form1 : Form
    {
        private readonly CalculatorController _controller;

        public Form1()
        {
            InitializeComponent();
            _controller = new CalculatorController();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ExecuteOperation(() => _controller.Add(txtNumber1.Text, txtNumber2.Text));
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            ExecuteOperation(() => _controller.Subtract(txtNumber1.Text, txtNumber2.Text));
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            ExecuteOperation(() => _controller.Multiply(txtNumber1.Text, txtNumber2.Text));
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            ExecuteOperation(() => _controller.Divide(txtNumber1.Text, txtNumber2.Text));
        }

        // Helper to keep the View clean: just calls the controller
        // and displays the result or an error message.
        private void ExecuteOperation(Func<string> operation)
        {
            try
            {
                string result = operation();
                lblResult.Text = "Result: " + result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
