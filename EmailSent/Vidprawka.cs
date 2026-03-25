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

namespace EmailSent
{
    public partial class Vidprawka : Form
    {
        public static string AllEmails = "";
        public Vidprawka()
        {
            InitializeComponent();
        }

        private void btnSendToAll_Click(object sender, EventArgs e)
        {
            List<string> spysok = new List<string>();

            foreach (DataGridViewRow r in dataGridView1.Rows)
    {
                if (r.Cells[1].Value != null)
                {
                    spysok.Add(r.Cells[1].Value.ToString());
                }
            }

            AllEmails = string.Join(",", spysok);

            SendForm f = new SendForm();
            f.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtName.Text != "" && txtEmail.Text != "")
            {
                dataGridView1.Rows.Add(txtName.Text, txtEmail.Text);

                txtName.Clear();
                txtEmail.Clear();
            }
        }
    }
}
