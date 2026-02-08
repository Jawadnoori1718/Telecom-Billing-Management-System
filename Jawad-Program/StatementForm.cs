using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static WindowsFormsApp4.SupportFile;

namespace WindowsFormsApp4
{
    public partial class StatementForm : Form
    {


        private PrintDocument printDocument = new PrintDocument();




        public static int CNbOfMinutes;
        public static int CNbofText;
        public static int CNbofData;

        double planCost;
        //double callCost;
        //double textCost;
        //double dataCost;
        //double VATCost;
        //double totalIncVAT;
        //double totalExVAT;




        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Get the Graphics object from the PrintPageEventArgs
            Graphics graphics = e.Graphics;

            // Set the font and brush for rendering text
            Font font = new Font("Arial", 12);
            SolidBrush brush = new SolidBrush(Color.Black);

            // Render the content on the page
            int yPosition = 50; // Start position for rendering text
            int lineSpacing = 30; // Spacing between lines

            // Render customer details
            graphics.DrawString("Customer Name: " + lblCustomer.Text, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("Customer Address: " + lblCustomerAddress.Text, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("Customer Phone: " + lblCustomerPhone.Text, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("Customer Plan: " + lblCustomerPlan.Text, font, brush, 50, yPosition);
            yPosition += lineSpacing;

            // Render usage details
            graphics.DrawString("Minutes Used: " + numMinutes.Value, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("Texts Used: " + numText.Value, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("Data Used: " + numData.Value, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("Month: " + cmbMonth.SelectedItem, font, brush, 50, yPosition);
            yPosition += lineSpacing;

            // Render cost details
            graphics.DrawString("Plan Cost: " + txtTariffCost.Text, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("Extra Call Cost: " + txtMinutesCost.Text, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("Extra Text Cost: " + txtTextsCost.Text, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("Extra Data Cost: " + txtDataCost.Text, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("Total Ex VAT: " + lblTotalExVAT.Text, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("VAT: " + lblVAT.Text, font, brush, 50, yPosition);
            yPosition += lineSpacing;
            graphics.DrawString("Total Inc VAT: " + lblTotalIncVAT.Text, font, brush, 50, yPosition);

            // Dispose of the resources
            font.Dispose();
            brush.Dispose();
        }







        public StatementForm()
        {
            InitializeComponent();
        }

        private void StatementForm_Load(object sender, EventArgs e)
        {
            // allocating memory for the arrays in CostByMonth---Very important
            for (int i = 0; i < SupportFile.StudentList.Length; i++)
            { SupportFile.StudentList[i].month = new SupportFile.student.CostByMonth[12]; }
           
            
            SupportFile.PopulateCustomers(ref cmbSelectCustomer, ref SupportFile.StudentList);



            lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void cmbSelectCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbBill.SelectedIndex = -1;
            cmbMonth.SelectedIndex = -1;
            numMinutes.Value = 0;
            numText.Value = 0;
            numData.Value = 0;
            txtTariffCost.Text = "";
            txtDataCost.Text = "";
            txtDataCost.Text = "";
            txtTextsCost.Text = "";
            txtMinutesCost.Text = "";
            lblVAT.Text = "";
            lblTotalIncVAT.Text = "";
            lblTotalExVAT.Text = "";

            SupportFile.ShowCustomer(cmbSelectCustomer.SelectedIndex);
            lblCustomer.Text = CustomerForm.CName;
            lblCustomerAddress.Text = CustomerForm.CAddress;
            lblCustomerPhone.Text = CustomerForm.CPhone;
            lblCustomerPlan.Text = CustomerForm.CPlan;
            txtTariffCost.Text= CustomerForm.CPlan;

            cmbMonth.Refresh();

            lblCustomerPlan.Text = CustomerForm.CPlan;
            calculate_Plan_Cost();

            cmbMonth.Refresh();

            ClearBillDetails();

        }

        private void numMinutes_ValueChanged(object sender, EventArgs e)
        {
            

        }





        private double CalculateMinutesCost(int minutesUsed)
        {
            const int minutesAllowed = 500;
            const double extraMinuteCost = 0.2;

            if (minutesUsed <= minutesAllowed)
                return 0;
            else
                return (minutesUsed - minutesAllowed) * extraMinuteCost;
        }

        private double CalculateTextsCost(int textsUsed)
        {
            const int textsAllowed = 500;
            const double extraTextCost = 0.1;

            if (textsUsed <= textsAllowed)
                return 0;
            else
                return (textsUsed - textsAllowed) * extraTextCost;
        }

        private double CalculateDataCost(int dataUsed)
        {
            const int dataAllowed = 500;
            const double extraDataCost = 0.5;

            if (dataUsed <= dataAllowed)
                return 0;
            else
                return (dataUsed - dataAllowed) * extraDataCost;
        }







        private void btmAddBill_Click(object sender, EventArgs e)
        {

          

          CNbOfMinutes = Convert.ToInt32(numMinutes.Text);
          CNbofText = Convert.ToInt32(numText.Text);
          CNbofData = Convert.ToInt32(numData.Text);
          
          SupportFile.TakeData(ref SupportFile.StudentList, cmbSelectCustomer.SelectedIndex, cmbMonth.SelectedIndex);
            SupportFile.saveData(SupportFile.StudentList);
        }

        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            SupportFile.ShowCustomerbill(cmbSelectCustomer.SelectedIndex, cmbMonth.SelectedIndex);
            numMinutes.Text = CNbOfMinutes.ToString();
            numText.Text = CNbofText.ToString();
            numData.Text = CNbofData.ToString();

            ClearBillDetails();
        }


        private void ClearBillDetails()
        {
            txtMinutesCost.Text = "-----";
            txtTextsCost.Text = "-----";
            txtDataCost.Text = "-----";
            lblVAT.Text = "-----";
            lblTotalExVAT.Text = "-----";
            lblTotalIncVAT.Text = "-----";
        }



        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbSelectCustomer.SelectedIndex = -1;
            cmbBill.SelectedIndex = -1;
            cmbMonth.SelectedIndex = -1;
            numMinutes.Value = 0;
            numText.Value = 0;
            numData.Value = 0;
            txtTariffCost.Text = "";
            txtMinutesCost.Text = "-----";
            txtTextsCost.Text = "-----";
            txtDataCost.Text = "-----";
            lblVAT.Text = "-----";
            lblTotalExVAT.Text = "-----";
            lblTotalIncVAT.Text = "-----";
            lblCustomer.Text = "";
            lblCustomerAddress.Text = "";
            lblCustomerPhone.Text = "";
            lblCustomerPlan.Text = "";
        }

        private void calculate_Plan_Cost()
        {
            switch (lblCustomerPlan.Text)
            {
                case "3G":
                    planCost = 10;
                    break;
                case "4G":
                    planCost = 20;
                    break;
                case "5G":
                    planCost = 30;
                    break;
                default:
                    planCost = 0;
                    break;
            }

            txtTariffCost.Text = $"£{planCost}";
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Label11_Click(object sender, EventArgs e)
        {

        }

        private void grpBill_Enter(object sender, EventArgs e)
        {

        }

        private void lblCustomerAddress_Click(object sender, EventArgs e)
        {

        }

        private void txtTariffCost_Click(object sender, EventArgs e)
        {

        }

        private void lblTariff_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculateBill_Click(object sender, EventArgs e)
        {
            int minutesUsed = (int)numMinutes.Value;
            int textsUsed = (int)numText.Value;
            int dataUsed = (int)numData.Value;

            double minutesCost = CalculateMinutesCost(minutesUsed);
            double textsCost = CalculateTextsCost(textsUsed);
            double dataCost = CalculateDataCost(dataUsed);

            txtMinutesCost.Text = $"£{minutesCost:F2}";
            txtTextsCost.Text = $"£{textsCost:F2}";
            txtDataCost.Text = $"£{dataCost:F2}";

            double totalExVAT = planCost + minutesCost + textsCost + dataCost;
            double vat = totalExVAT * 0.2;
            double totalIncVAT = totalExVAT + vat;

            lblTotalExVAT.Text = $"£{totalExVAT:F2}";
            lblVAT.Text = $"£{vat:F2}";
            lblTotalIncVAT.Text = $"£{totalIncVAT:F2}";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }


        private void btnBackToMainMenu_Click(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click_1(object sender, EventArgs e)
        {

        }

        private void PrintStatement()
        {
            // Add an event handler for the PrintPage event
            printDocument.PrintPage += printDocument_PrintPage;

            // Show the PrintDialog to allow the user to select a printer
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                // If the user clicked the Print button, start the printing process
                printDocument.Print();
            }
        }

        private void btnPrint_Click_2(object sender, EventArgs e)
        {
            PrintStatement();
        }
    }
}
