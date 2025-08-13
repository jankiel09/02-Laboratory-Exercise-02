namespace CalculatorApplication
{
    public partial class frmCalculator : Form
    {
        private event EventHandler addcalculateEvent;
        public event EventHandler removeCalculateEvent
        {
            add
            {
                addcalculateEvent += value;
                Console.WriteLine("Added the Delegate");
            }
            remove
            {
                removeCalculateEvent -= value;
                Console.WriteLine("Removed the Delegate");
            }
        }

        private CalculatorClass cal;
        double num1;
        double num2;

        public frmCalculator()
        {
            InitializeComponent();
            cal = new CalculatorClass();
            this.Text = "frmCalculator";

            cbOperator.Items.Add("-");
            cbOperator.Items.Add("+");
            cbOperator.Items.Add("*");
            cbOperator.Items.Add("/");
        }

        private void cbOperator_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            double num1;
            double num2;
            try
            {
                num1 = Convert.ToDouble(txtBoxInput1.Text);
                num2 = Convert.ToDouble(txtBoxInput2.Text);
            }
            catch
            {
                MessageBox.Show("Enter valid numbers.");
                return;
            }

            if (cbOperator.SelectedItem == null)
            {
                MessageBox.Show("Select an operator.");
                return;
            }

            string op = cbOperator.SelectedItem.ToString();
            double result = 0;

            if (op == "+")
            {
                cal.formula += cal.GetSum;
                result = cal.GetSum(num1, num2);
                lblDisplayTotal.Text = result.ToString();
                cal.formula -= cal.GetSum;
            }
            else if (op == "-")
            {
                cal.formula += cal.GetDifference;
                result = cal.GetDifference(num1, num2);
                lblDisplayTotal.Text = result.ToString();
                cal.formula -= cal.GetDifference;
            }
            else if (op == "*")
            {
                cal.formula += cal.GetProduct;
                result = cal.GetProduct(num1, num2);
                lblDisplayTotal.Text = result.ToString();
                cal.formula -= cal.GetProduct;
            }
            else if (op == "/")
            {
                if (num2 == 0)
                {
                    MessageBox.Show("Cannot divide by zero.");
                    return;
                }
                cal.formula += cal.GetQuotient;
                result = cal.GetQuotient(num1, num2);
                lblDisplayTotal.Text = result.ToString();
                cal.formula -= cal.GetQuotient;
            }
        }

        private void lblDisplayTotal_Click(object sender, EventArgs e)
        {

        }
    }
}

