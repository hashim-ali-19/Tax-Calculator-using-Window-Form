namespace taxcalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        private void radioButton5_CheckedChanged(object sender, EventArgs e)
       {
       }
       private void btnCalculate_Click(object sender, EventArgs e)
       {
            double amount, tax = 0;
            amount = Convert.ToDouble(txtNumber.Text);
            if (radioButton5.Checked)
            {          
               tax = amount * 0.05;
           }
           else if (radioButton10.Checked)
           {
               tax = amount * 0.10;
           }
           txtResult.Text = tax.ToString();
        }
        private void btnReset_Click(object sender, EventArgs e)
        { 
            txtNumber.Clear();
           txtResult.Clear();
      }
        private void btnExit_Click(object sender, EventArgs e)
      {
     Application.Exit();
       }
      }
}
