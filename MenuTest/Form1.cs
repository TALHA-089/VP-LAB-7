using System;
using System.Drawing;
using System.Windows.Forms;

namespace MenuTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Attach event handlers
            blackToolStripMenuItem.Click += blackToolStripMenuItem_Click;
            blueToolStripMenuItem.Click += blueToolStripMenuItem_Click;
            redToolStripMenuItem.Click += redToolStripMenuItem_Click;
            greenToolStripMenuItem.Click += greenToolStripMenuItem_Click;

            timesToolStripMenuItem.Click += timesToolStripMenuItem_Click;
            courierToolStripMenuItem.Click += courierToolStripMenuItem_Click;
            comicToolStripMenuItem.Click += comicToolStripMenuItem_Click;
            boldToolStripMenuItem.Click += boldToolStripMenuItem_Click;
            italicToolStripMenuItem.Click += italicToolStripMenuItem_Click;
        }

        // ---------------------- COLOR METHODS ----------------------

        private void ClearColor()
        {
            blackToolStripMenuItem.Checked = false;
            blueToolStripMenuItem.Checked = false;
            redToolStripMenuItem.Checked = false;
            greenToolStripMenuItem.Checked = false;
        }

        private void blackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            displayLabel.ForeColor = Color.Black;
            blackToolStripMenuItem.Checked = true;
        }

        private void blueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            displayLabel.ForeColor = Color.Blue;
            blueToolStripMenuItem.Checked = true;
        }

        private void redToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            displayLabel.ForeColor = Color.Red;
            redToolStripMenuItem.Checked = true;
        }

        private void greenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            displayLabel.ForeColor = Color.Green;
            greenToolStripMenuItem.Checked = true;
        }

        // ---------------------- FONT METHODS ----------------------

        private void ClearFont()
        {
            timesToolStripMenuItem.Checked = false;
            courierToolStripMenuItem.Checked = false;
            comicToolStripMenuItem.Checked = false;
        }

        private void timesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearFont();
            timesToolStripMenuItem.Checked = true;
            displayLabel.Font = new Font("Times New Roman", displayLabel.Font.Size, displayLabel.Font.Style);
        }

        private void courierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearFont();
            courierToolStripMenuItem.Checked = true;
            displayLabel.Font = new Font("Courier New", displayLabel.Font.Size, displayLabel.Font.Style);
        }

        private void comicToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearFont();
            comicToolStripMenuItem.Checked = true;
            displayLabel.Font = new Font("Comic Sans MS", displayLabel.Font.Size, displayLabel.Font.Style);
        }

        private void boldToolStripMenuItem_Click(object sender, EventArgs e)
        {
            boldToolStripMenuItem.Checked = !boldToolStripMenuItem.Checked;
            displayLabel.Font = new Font(displayLabel.Font, displayLabel.Font.Style ^ FontStyle.Bold);
        }

        private void italicToolStripMenuItem_Click(object sender, EventArgs e)
        {
            italicToolStripMenuItem.Checked = !italicToolStripMenuItem.Checked;
            displayLabel.Font = new Font(displayLabel.Font, displayLabel.Font.Style ^ FontStyle.Italic);
        }
    }
}
