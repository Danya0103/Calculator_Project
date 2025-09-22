using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace Calculator_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double firstNumber = 0;
        double secondNumber = 0;
        string operation = "";

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
            
        }
        private void DigitButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            textBox1.Text += btn.Text;
        }

        private void DigitOperationButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            operation = btn.Text;
            firstNumber = Convert.ToDouble(textBox1.Text);
            textBox1.Clear();
            // textBox - List<Character> {'a', 'b'}

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonDot_Click(object sender, EventArgs e)
        {
           

            if (!textBox1.Text.Contains("."))
            {
                textBox1.Text += ".";
            }

            else
            {
                MessageBox.Show("Dot already in TextBox");
            }
        }

        private void buttonEquals_Click(object sender, EventArgs e)
        {
            secondNumber = Convert.ToDouble(textBox1.Text);
            textBox1.Clear();

            double result = 0;

            switch (operation)
            {
                case "+": result = firstNumber + secondNumber; break;
                case "-": result = firstNumber - secondNumber; break;
                case "*": result = firstNumber * secondNumber; break;               
                case "/":

                    if (secondNumber != 0) {

                        result = firstNumber / secondNumber; break;

                    }

                    else {

                        MessageBox.Show("Error"); break;

                    }
            }

            textBox1.Text = result.ToString("0.###", CultureInfo.InvariantCulture); 

             // switch(порівння){
             // case "+": dii; break;
             // case "-: dii; break;
             // default: (else)

        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            firstNumber = 0;
            secondNumber = 0;
            operation = "";
        }

        private void buttonErase_Click(object sender, EventArgs e)
        {
            if(textBox1.Text.Length != 0)
            {
                // "245" erase "24" erase "2" erase ""
                // "245" = string[] ["2", "4", "5"] 

                // "abracadabra" - substring(length - 2, .length)
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
        }
    }
}
