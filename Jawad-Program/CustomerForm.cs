using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WindowsFormsApp4.MainForm;

namespace WindowsFormsApp4
{
    public partial class CustomerForm : Form
    {
        StatementForm SForm =new StatementForm();
        public static string CName;
        public static string CAddress;
        public static string CPhone;
        public static string CPlan;





        public CustomerForm()
        {
            InitializeComponent();
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            // Validate customer name
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please enter a valid customer name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check if customer name contains only numbers
            if (txtCustomerName.Text.All(char.IsDigit))
            {
                MessageBox.Show("Customer name cannot contain only numbers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check if customer name already exists
            if (SupportFile.StudentList.Any(s => s.name == txtCustomerName.Text))
            {
                MessageBox.Show("Customer with the same name already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate customer address
            if (string.IsNullOrWhiteSpace(txtCustomerAddress.Text))
            {
                MessageBox.Show("Please enter a valid customer address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate customer phone number
            string phonePattern = @"^\d{11}$"; // Regular expression pattern for a 10-digit phone number
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtCustomerPhone.Text, phonePattern))
            {
                MessageBox.Show("Please enter a valid 11-digit phone number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate plan type
            if (cmbPlanType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a plan type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Save customer data
            CName = txtCustomerName.Text;
            CAddress = txtCustomerAddress.Text;
            CPhone = txtCustomerPhone.Text;
            CPlan = cmbPlanType.Text;
            SupportFile.loaddata(ref SupportFile.StudentList);
            for (int i = 0; i < SupportFile.StudentList.Length; i++)
                SupportFile.StudentList[i].month = new SupportFile.student.CostByMonth[12];
            SupportFile.addStudent(ref SupportFile.StudentList);

            // Clear input fields
            txtCustomerName.Clear();
            txtCustomerAddress.Clear();
            txtCustomerPhone.Clear();
            cmbPlanType.SelectedIndex = -1;

            MessageBox.Show("Customer added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void btnAddBill_Click(object sender, EventArgs e)
        {
            StatementForm SForm = new StatementForm();
            SForm.Show();
        }

        private void dtpCustomerDoB_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void cmbPlanType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPlanType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a plan type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CPlan = cmbPlanType.Text;
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            SupportFile.PopulateCustomers(ref ComboBox1, ref SupportFile.StudentList);
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CustomerForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Hide();
            this.Parent = null;

        }

        private void ComboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

            SupportFile.ShowCustomer(ComboBox1.SelectedIndex);
            txtCustomerName.Text = CName;
            txtCustomerAddress.Text = CAddress;
            txtCustomerPhone.Text = CPhone;
            cmbPlanType.SelectedItem = CPlan;

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void grpCustomer_Enter(object sender, EventArgs e)
        {

        }
    }
}
