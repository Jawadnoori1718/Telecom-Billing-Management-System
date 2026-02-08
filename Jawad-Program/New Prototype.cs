using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    
    
    
    
    
    public partial class MainForm : Form
    {
        CustomerForm dd = new CustomerForm();
        //public static student[] StudentList = new student[1];
        public MainForm()
        {
            InitializeComponent();
        }
       

        private void button1_Click(object sender, EventArgs e)
        {
            
            //loaddata(ref StudentList);

            //// allocating memory for the arrays in CostByMonth---Very important
            //for (int i = 0; i < StudentList.Length; i++)
            //    StudentList[i].month = new student.CostByMonth[12];
            //addStudent(ref StudentList);



        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            CustomerForm dd = new CustomerForm();
            dd.Show();
        }

        private void btnAddBill_Click(object sender, EventArgs e)
        {
            StatementForm SForm = new StatementForm();
            SForm.Show();
        }

       

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAddCustomer_MouseHover(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.CornflowerBlue;
        }

        private void btnAddCustomer_MouseLeave(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.LightSteelBlue;
        }
    }
}
