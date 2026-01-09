using AcrylicUI;
using AcrylicUI.Forms;
using System;
using System.Data;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Morakia
{
    public partial class Form1 : AcrylicForm
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.Manual;
            this.Left = (Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2;
            this.Top = (Screen.PrimaryScreen.WorkingArea.Height - this.Height) / 2;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;

                textBox1.Clear();
                txtDisplay.Clear();
                textBox1.Focus();
            }
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                textBox2.AppendText(txtDisplay.Text + ',');
                textBox1.Clear();
                textBox1.Focus();
            }
            if (e.KeyCode == Keys.Left)
            {
                e.SuppressKeyPress = true;
                textBox1.Text = txtDisplay.Text;
            }
            if (e.KeyCode == Keys.Up)
            {
                e.SuppressKeyPress = true;
                // Replace commas with plus signs and remove the last character
                string newText = textBox2.Text.Replace(',', '+');
                if (newText.Length > 0)
                {
                    textBox1.Text = newText.Substring(0, newText.Length - 1);
                }
            }
            else if (e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true;
                // Replace commas with minus signs and remove the last character
                string newText = textBox2.Text.Replace(',', '-');
                if (newText.Length > 0)
                {
                    textBox1.Text = '-' + newText.Substring(0, newText.Length - 1);
                }
            }


        }

        private void txtDisplay_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                txtDisplay.ForeColor = Color.Cyan;
                timer1.Start();
                Clipboard.SetText(txtDisplay.Text);
            }
            catch { }
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Left)
            {
                e.SuppressKeyPress = true;

                textBox1.SelectionStart = textBox1.Text.Length;
                textBox1.SelectionLength = 0;
                textBox1.Focus();
            }
            try
            {
                string expr = textBox1.Text.Replace("×", "*").Replace("÷", "/");
                var result = new DataTable().Compute(expr, null);
                txtDisplay.Text = result.ToString();
            }
            catch
            {

            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            textBox1.Focus();
        }

        private void txtDisplay_KeyDown(object sender, KeyEventArgs e)
        {
            textBox1.Focus();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            txtDisplay.ForeColor = Color.White;
        }
    }
}
