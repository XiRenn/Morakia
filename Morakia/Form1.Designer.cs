namespace Morakia
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            textBox1 = new TextBox();
            txtDisplay = new TextBox();
            textBox2 = new TextBox();
            label1 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.BackColor = Color.Black;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Rockwell Condensed", 13.8F, FontStyle.Bold);
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(13, 159);
            textBox1.Margin = new Padding(2, 3, 2, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(371, 28);
            textBox1.TabIndex = 5;
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1.KeyDown += textBox1_KeyDown;
            textBox1.KeyUp += textBox1_KeyUp;
            // 
            // txtDisplay
            // 
            txtDisplay.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtDisplay.BackColor = Color.Black;
            txtDisplay.BorderStyle = BorderStyle.None;
            txtDisplay.Font = new Font("Rockwell Condensed", 13.8F, FontStyle.Bold);
            txtDisplay.ForeColor = Color.White;
            txtDisplay.Location = new Point(13, 111);
            txtDisplay.Margin = new Padding(2, 3, 2, 3);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(371, 28);
            txtDisplay.TabIndex = 6;
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            txtDisplay.KeyDown += txtDisplay_KeyDown;
            txtDisplay.MouseDoubleClick += txtDisplay_MouseDoubleClick;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox2.BackColor = Color.Black;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Rockwell Condensed", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.White;
            textBox2.Location = new Point(13, 14);
            textBox2.Margin = new Padding(2, 3, 2, 3);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(371, 78);
            textBox2.TabIndex = 7;
            textBox2.TextAlign = HorizontalAlignment.Right;
            textBox2.KeyDown += textBox2_KeyDown;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label1.BackColor = Color.DimGray;
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(383, 146);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(18, 3);
            label1.TabIndex = 8;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(397, 203);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(txtDisplay);
            Controls.Add(textBox1);
            Font = new Font("JetBrains Mono", 10.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(0, 0);
            Margin = new Padding(4, 3, 4, 3);
            MaximumSize = new Size(1440, 700);
            MinimumSize = new Size(300, 250);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Morakia_Calc";
            TopMost = true;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBox1;
        private TextBox txtDisplay;
        private TextBox textBox2;
        private Label label1;
        private System.Windows.Forms.Timer timer1;
    }
}
