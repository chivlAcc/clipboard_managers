using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace clipboard_managers
{
    public partial class UserControl1 : UserControl
    {
        public event EventHandler AddClicked;
        public event EventHandler DeleteClicked;
        public event EventHandler StateChanged;

        public string GetTextBoxContent()
        {
            return textBox1.Text;
        }
        public void SetTextBoxContent(string text)
        {
            textBox1.Text = text;
        }

        public Color GetBackColor()
        {
            return this.BackColor;
        }
        public void SetBackColor(Color color)
        {
            this.BackColor = color;
            trackBar1.Value = (int)(color.GetHue()); // Optional: sync hue
        }

        private Color ColorFromHue(float hue)
        {
            float saturation = 1f;
            float value = 1f;

            int hi = Convert.ToInt32(Math.Floor(hue / 60)) % 6;
            float f = (float)(hue / 60 - Math.Floor(hue / 60));


            float v = value;
            float p = value * (1 - saturation);
            float q = value * (1 - f * saturation);
            float t = value * (1 - (1 - f) * saturation);

            float r = 0, g = 0, b = 0;

            switch (hi)
            {
                case 0: r = v; g = t; b = p; break;
                case 1: r = q; g = v; b = p; break;
                case 2: r = p; g = v; b = t; break;
                case 3: r = p; g = q; b = v; break;
                case 4: r = t; g = p; b = v; break;
                case 5: r = v; g = p; b = q; break;
            }

            return Color.FromArgb(
                (int)(r * 255),
                (int)(g * 255),
                (int)(b * 255)
            );
        }

        private void ButtonCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                Clipboard.SetText(textBox1.Text);
                textBox1.SelectAll(); // Optional: visually highlight
            }
        }

        public UserControl1()
        {
            InitializeComponent();
            button2.Click += (s, e) => AddClicked?.Invoke(this, EventArgs.Empty);
            button3.Click += (s, e) => DeleteClicked?.Invoke(this, EventArgs.Empty);

            trackBar1.Minimum = 0;
            trackBar1.Maximum = 360;
            trackBar1.Value = 0;
            trackBar1.Orientation = Orientation.Vertical;
            trackBar1.TickStyle = TickStyle.None;
            trackBar1.Scroll += TrackBar_Scroll; // Real-time update

            button1.Click += ButtonCopy_Click;
        }
        private void TrackBar_Scroll(object sender, EventArgs e)
        {
            this.BackColor = ColorFromHue(trackBar1.Value); // Your hue logic
            StateChanged?.Invoke(this, EventArgs.Empty);
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
