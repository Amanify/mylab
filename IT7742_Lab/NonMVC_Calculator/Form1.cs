using System;
using System.Windows.Forms;

namespace NonMVC_Calculator
{
    // ===============================================================
    // EXERCISE 1: Simple Windows Forms Calculator WITHOUT MVC
    // The UI, data, and logic are ALL tightly coupled inside the Form.
    // ===============================================================
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Button click - business logic is embedded directly in the View (Form)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Read input directly from UI
                int num1 = int.Parse(txtNumber1.Text);
                int num2 = int.Parse(txtNumber2.Text);

                // Business logic mixed with UI code
                int result = num1 + num2;

                // Update UI directly
                lblResult.Text = "Result: " + result.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }
    }
}
