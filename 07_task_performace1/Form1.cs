using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _07_task_performace1
{
    public partial class Form1 : Form
    {
        private string wordToGuess = "computer";
        private StringBuilder displayWord;
        public Form1()
        {
            InitializeComponent();

            displayWord = new StringBuilder("c??????r");
            label1.Text = displayWord.ToString();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string guess = textBox1.Text.Trim(); 

            if (guess.Equals(wordToGuess, StringComparison.OrdinalIgnoreCase))
            {
                label1.Text = wordToGuess; 
                MessageBox.Show("Correct guess!");
            }
            else
            {
                listBox1.Items.Add(guess);
                MessageBox.Show("Wrong guess! Try again.");
            }

            textBox1.Clear();
            textBox1.Focus();
        }
    }
}



