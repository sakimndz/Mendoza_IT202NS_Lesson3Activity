using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            foreach (Control c in tableLayoutPanel1.Controls)
            {
                if (c is TextBox txt)
                {
                    txt.Enter += Input_Enter;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        #region Event Handlers
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void mode_combobox(object sender, EventArgs e)
        {

        }

        private void course1desc_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnComputeFees_Click(object sender, EventArgs e)
        {
            ComputeFees();
        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbProgram_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnClearStuInfo_Click(object sender, EventArgs e)
        {
            Clear_StudentInfo();
        }

        private void btnClearSched_Click(object sender, EventArgs e)
        {
            Clear_Schedule();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region Logic
        private void UpdateCreds(object sender, EventArgs e)
        {
            TextBox senderBox = (TextBox)sender;
            string rowId = senderBox.Tag.ToString();

            TextBox txtA = (TextBox)this.Controls.Find("txtLecUnits" + rowId, true).FirstOrDefault();
            TextBox txtB = (TextBox)this.Controls.Find("txtLabUnits" + rowId, true).FirstOrDefault();
            TextBox txtRes = (TextBox)this.Controls.Find("txtCredUnits" + rowId, true).FirstOrDefault();

            if (txtA != null && txtB != null && txtRes != null)
            {
                int.TryParse(txtA.Text, out int lec);
                int.TryParse(txtB.Text, out int lab);

                txtRes.Text = (lec + lab).ToString();
            }
        }

        private void TCreds(object sender, EventArgs e)
        {
            int totalcreds = 0;

            foreach (Control c in tableLayoutPanel1.Controls)
            {
                if(tableLayoutPanel1.GetColumn(c) == 6)
                {
                    int.TryParse(c.Text, out int cred);
                    totalcreds += cred;
                }
            }

            txtTotalCreds.Text = totalcreds.ToString();
        }

        private void InputReset(object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (string.IsNullOrEmpty(txt.Text))
            {
                txt.Text = "0";
            }
        }
        private void Input_Enter(object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            this.BeginInvoke((MethodInvoker)delegate
            {
                txt.SelectAll();
            });
        }

        private void ComputeFees()
        {
            double lab_units = 0;
            double lec_units = 0;

            foreach (Control c in tableLayoutPanel1.Controls)
            {
                if (tableLayoutPanel1.GetColumn(c) == 5)
                {
                    double.TryParse(c.Text, out double unit);
                    lab_units += unit;
                }

                if (tableLayoutPanel1.GetColumn(c) == 4)
                {
                    double.TryParse(c.Text, out double unit);
                    lec_units += unit;
                }
            }

            double lab_fee = lab_units * 2500.00;
            double cisco_fee = 4500.00;
            double booklet_fee = 450.00;
            double sap_fee = 2000.00;

            double total_misc = lab_fee + cisco_fee + booklet_fee + sap_fee;
            double total_tui = lec_units * 1500.00;

            double installment = (total_tui + total_misc - 8000 + 1000) / 3;

            txtTuition.Text = total_tui.ToString();
            txtMisc.Text = total_misc.ToString();
            txtComLab.Text = lab_fee.ToString();
            txtSAP.Text = sap_fee.ToString();
            txtCisco.Text = cisco_fee.ToString();
            txtBooklet.Text = booklet_fee.ToString();
            txtTotalOth.Text = total_misc.ToString();
            txtTotal.Text = (total_misc + total_tui).ToString();
            txtMoP.Text = "Installment";
            txtInstallCh.Text = "1000";
            txtDP.Text = "8000";
            txtInstall1.Text = (Math.Round(installment,2)).ToString();
            txtInstall2.Text = (Math.Round(installment, 2)).ToString();
            txtInstall3.Text = (Math.Round(installment, 2)).ToString();
            txtAmountDue.Text = (total_tui + total_misc - 7000).ToString();
            txtGrandTotal.Text = (total_misc + total_tui + 1000).ToString();
        }

        private void Clear_StudentInfo()
        {
            foreach (Control c in grpStudentInfo.Controls)
            {
                if (c is TextBox txt)
                {
                    txt.Clear();
                }

                if (c is ComboBox cmb)
                {
                    cmb.SelectedIndex = -1;
                }
            }
        }

        private void Clear_Schedule()
        {
            foreach (Control c in tableLayoutPanel1.Controls)
            {
                if (c is TextBox txt)
                {
                    txt.Clear();
                }
            }
        }
        #endregion
    }
}
