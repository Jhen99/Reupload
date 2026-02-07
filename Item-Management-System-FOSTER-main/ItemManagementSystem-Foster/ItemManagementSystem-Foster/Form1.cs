using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ItemManagementSystem_Foster
{
    public partial class Form1 : Form
    {
        Dictionary<string, int> _items = new Dictionary<string, int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            try
            {
                int code = Convert.ToInt32(txtCode.Text);
                string name = txtName.Text;

                _items.Add(name, code);

                lsbDisplay.Items.Add(name + ": " + code);

                txtCode.Clear();
                txtName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message + "\n" + ex.StackTrace);
            }

        }

        private void clearAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lsbDisplay.Items.Clear();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1.ActiveForm.Close();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                int code = Convert.ToInt32(txtCode.Text);
                string name = txtName.Text;

                _items.Add(name, code);

                lsbDisplay.Items.Add(name + ": " + code);

                txtCode.Clear();
                txtName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message + "\n" + ex.StackTrace);
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (lsbDisplay.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an item.");
            }
            else 
            {
                lsbDisplay.Items.RemoveAt(lsbDisplay.SelectedIndex);
            }
        }
    }
}
