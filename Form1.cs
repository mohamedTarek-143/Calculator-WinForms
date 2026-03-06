using System;
using System.Windows.Forms;

namespace MyCalculator
{
    public partial class MainForm : Form
    {

        string total;
        char option;
        float num1, num2;
        

        public MainForm()
        {
            InitializeComponent();
           
        }

      

        
       

        // Number buttons (0-9)
        private void NumberButtonClicked(object sender, EventArgs e)
        {
            Button bt = (Button)sender;

            tbOperation.Text += bt.Tag.ToString();
          

        }

        // Decimal point
        private void btnPoint_Click(object sender, EventArgs e)
        {
            Button bt = (Button)sender;

            tbOperation.Text += bt.Tag.ToString();
        }

        // Operator buttons (+ - * /)
        private void btnOperator_Click(object sender, EventArgs e)
        {
            if(tbOperation.Text != "")
            {
                
                Button btn = (Button)sender;
                num1 = float.Parse(tbOperation.Text);
                option = char.Parse(btn.Tag.ToString());
                tbUnder.Text = num1.ToString() + option;
                tbOperation.Text = "";
            }
            else
            {
                MessageBox.Show("Empty");
            }




        }

        // Equals button
        private void btnEqual_Click(object sender, EventArgs e)
        {
            //should probalby check if not empty before parsing but skip for now
            if(tbOperation.Text != "")
            {
                num2 = float.Parse(tbOperation.Text);

                switch (option)
                {
                    case '+':
                        total = (num1 + num2).ToString();
                        break;
                    case '-':
                        total = (num1 - num2).ToString();
                        break;
                    case '*':
                        total = (num1 * num2).ToString();
                        break;
                    case '/':
                        total = (num1 / num2).ToString();
                        break;

                }
                tbOperation.Text = total;
                tbUnder.Text += num2.ToString() + " = " + total;
            }
            else
            {
                MessageBox.Show("Empty");
            }
            
           
        }

        // Clear / All Clear
        private void btnAC_Click(object sender, EventArgs e)
        {
            num1 = 0;
            num2 = 0;
            tbOperation.Text = "";
            total = "";
            tbUnder.Text = "";
        }

       
    }
}