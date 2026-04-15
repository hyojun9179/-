using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 투두리스트
{
    public partial class Form1 : Form
    {   

        string todoList = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           todoList = textBox1.Text;
           checkedListBox1.Items.Add(todoList);
           textBox1.Text = "";
        }
    }
}
