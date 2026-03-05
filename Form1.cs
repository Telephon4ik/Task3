using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonGreeting_Click(object sender, EventArgs e)
        {
            string name = textBoxInput.Text;
            SayHelloTo(name);
        }

        private void buttonTest1_Click(object sender, EventArgs e)
        {
            SayHelloTo("Tom");
        }

        private void buttonTest2_Click(object sender, EventArgs e)
        {
            SayHelloTo("Bob");
        }

        private void buttonTest3_Click(object sender, EventArgs e)
        {
            SayHelloTo("Alice");
        }

        private void SayHelloTo(string name)
        {
            labelGreeting.Text = "Hello, " + name + "!";
        }
    }
}
