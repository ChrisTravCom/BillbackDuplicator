using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace InvoiceDuplicate
{
    public partial class Licencing : Form
    {
        const int ProductCode = 09;
        const string licenceFileName = "BillbackDuplicate_Licence.txt";

        public Licencing()
        {
            InitializeComponent();
        }

        //******************************************************************************************

        public Boolean ValidateLicence()
        {
            DateTime expiryDate;
            Boolean result = ValidateLicence(out expiryDate);
            textBox1.AppendText("Enter New Licence Code and press Save" + Environment.NewLine);

            if (!result)
            {
                MessageBox.Show("Product Licence has expired or is invalid." + Environment.NewLine + "Please contact TravCom for advice", "Product Licencing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.ShowDialog();
                return false;
            }

            TimeSpan timeLeft = expiryDate.Subtract(DateTime.Today);

            if (timeLeft.TotalDays < 0)
            {
                MessageBox.Show("Product Licence has expired." + Environment.NewLine + "Please contact TravCom for advice", "Product Licencing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.ShowDialog();
                return false;
            }

            if (timeLeft.TotalDays < 45)
            {
                MessageBox.Show("Product Licence will expire in " + timeLeft.TotalDays + " days." + Environment.NewLine + "Please contact TravCom to arrange renewal", "Product Licencing", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                textBox1.AppendText("or press Close to continue with existing licence" + Environment.NewLine);
                this.ShowDialog();
            }
            return true;
        }

        //**********************************************************************************************************

        public Boolean ValidateLicence(out DateTime expiryDate)
        {
            expiryDate = new DateTime();

            string licencePath = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);
            String licenceCode;

            try
            {
                String licenceFilePath = System.IO.Path.Combine(licencePath, licenceFileName);
                StreamReader sr = new StreamReader(licenceFilePath);
                licenceCode = sr.ReadLine();
                sr.Close();
            }
            catch (Exception)
            {
                return false; //can't say anything cos window closed
            }

            return ValidateLicenceString(licenceCode, out expiryDate);
        }

        //*************************************************************************************************

        private Boolean ValidateLicenceString(String licenceCode, out DateTime expiryDate)
        {
            expiryDate = new DateTime();

            if (licenceCode == null)
                return false;

            long licenceValue;
            if (!long.TryParse(licenceCode, System.Globalization.NumberStyles.HexNumber, null, out licenceValue))
                return false;

            long timeoutDateAndProduct = licenceValue / 100;
            long receivedChecksum = licenceValue % 100;
            long calculatedCheckSum = CalculateChecksum(timeoutDateAndProduct.ToString());

            if (calculatedCheckSum != receivedChecksum)
                return false;

            long product = timeoutDateAndProduct / 100000;

            if (product != ProductCode)
                return false; //not the licence for this product

            int timeoutDate = (int)timeoutDateAndProduct % 100000;

            TimeSpan diff = new TimeSpan(timeoutDate, 0, 0, 0); //days, hours, minutes, seconds
            DateTime baseDate = new DateTime(2000, 1, 1);
            expiryDate = baseDate.Add(diff);

            return true;
        }

        /*       public String CreateLicence(String product, int year, int month, int day)
               {
                   DateTime expiryDate = new DateTime(year, month, day);
                   DateTime baseDate = new DateTime(2000, 1, 1);
                   TimeSpan diff = expiryDate.Subtract(baseDate);

                   double difference = diff.TotalDays;
                   String timeNumber = difference.ToString("00000");
                   timeNumber = product + timeNumber;

                   //String timeNumber = product + diff.TotalDays.ToString("D6"); //6 char string with leading zeroes

                   int checkSum = CalculateChecksum(timeNumber);

                   String decimalLicence = timeNumber + checkSum.ToString("00");
                   int base10LicenceNumber = Int32.Parse(decimalLicence);

                   return base10LicenceNumber.ToString("X"); //convert to hex
               }*/

        //****************************************************************************

        public int CalculateChecksum(String input)
        {
            int sum = 0;

            foreach (char character in input)
            {
                sum += Int16.Parse(character.ToString());
            }

            return sum;
        }

        //********************************************************************************************

        private void buttonOK_Click(object sender, EventArgs e)
        {
            textBox1.Clear();

            //String newLicenceCode = textBoxNewCode.Text;
            //if (textBoxNewCode.Text.Length < 5)
            //    return; //just ignore 

            DateTime expiryDate;
            if (!ValidateLicenceString(textBoxNewCode.Text, out expiryDate))
            {
                textBox1.AppendText("Sorry, new licence code is not valid" + Environment.NewLine);
                return;
            }

            if (expiryDate < DateTime.Today)
            {
                textBox1.AppendText("Sorry, new licence code has already expired" + Environment.NewLine);
                return;
            }

            string licencePath = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);
            try
            {
                String licenceFilePath = System.IO.Path.Combine(licencePath, licenceFileName);
                StreamWriter sw;
                if (File.Exists(licenceFilePath))
                    File.Delete(licenceFilePath);

                sw = File.CreateText(licenceFilePath);
                sw.WriteLine(textBoxNewCode.Text);
                sw.Close();
            }
            catch (Exception ex)
            {
                textBox1.AppendText("Failed to save code" + Environment.NewLine);
                textBox1.AppendText(ex.Message);
                return;
            }

            textBox1.Clear();
            textBox1.AppendText("Thanks, new code has been accepted" + Environment.NewLine);
            textBox1.AppendText("Please close and re-open the tool" + Environment.NewLine);
        }

        //********************************************************************************************

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

