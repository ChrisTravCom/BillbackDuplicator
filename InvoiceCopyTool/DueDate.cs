using System;
using System.Linq;

namespace InvoiceDuplicate
{
    public class DueDate
    {
        public enum DateType { Undefined, OldInvoiceDate, OldDueDate, DaysFromNow, CalculatedDate };

        private DateType dateType;
        private DateTime calculatedDate;
        private int daysFromNow;

        public DueDate()
        {
            dateType = DateType.CalculatedDate;
            calculatedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 10).AddMonths(1); //Default is 10th of next month
            daysFromNow = 0;
        }

        //************************************************************************************

        public Boolean CalculateDueDate(out string remarks)
        {
            remarks = "";

            System.Collections.Specialized.NameValueCollection appSettings = System.Configuration.ConfigurationManager.AppSettings;
            String dueDateFormat = appSettings.Get("DueDate");

            if (dueDateFormat == null)
            {
                remarks += "No Due Date value found in Configuration - using default setting" + Environment.NewLine;
                return true; //10th of next nonth
            }

            remarks += "Found Due Date request of \"" + dueDateFormat + "\"" + Environment.NewLine;

            dueDateFormat = dueDateFormat.ToUpper();

            if (dueDateFormat.StartsWith("TODAY"))
            {
                dateType = DateType.DaysFromNow;
                daysFromNow = 0;
                return true;
            }

            if (dueDateFormat.Contains("OLDINVOICEDATE"))
            {
                dateType = DateType.OldInvoiceDate;
                return true;
            }

            if (dueDateFormat.Contains("OLDDUEDATE"))
            {
                dateType = DateType.OldDueDate;
                return true;
            }

            if (dueDateFormat.Contains("DAYSTIME"))
            {
                string numericPart = System.Text.RegularExpressions.Regex.Match(dueDateFormat, @"\d+").Value;
                int daysToWait;
                if (!Int32.TryParse(numericPart, out daysToWait))
                {
                    remarks = "Check Config file: Could not understand the value " + dueDateFormat;
                    return false;
                }

                daysFromNow = daysToWait;
                dateType = DateType.DaysFromNow;
                return true;
            }

            DateTime proposedDueDate = DateTime.Today;
            if (dueDateFormat.Contains("NEXT"))
                proposedDueDate = proposedDueDate.AddMonths(1);

            dateType = DateType.CalculatedDate;
            string numeric = System.Text.RegularExpressions.Regex.Match(dueDateFormat, @"\d+").Value;

            int dueDay;
            if (Int32.TryParse(numeric, out dueDay))
                proposedDueDate = new DateTime(proposedDueDate.Year, proposedDueDate.Month, dueDay);
            else if (dueDateFormat.Contains("FIRST"))
                proposedDueDate = new DateTime(proposedDueDate.Year, proposedDueDate.Month, 1);
            else if (dueDateFormat.Contains("LAST"))
                proposedDueDate = new DateTime(proposedDueDate.Year, proposedDueDate.Month, 1).AddMonths(1).AddDays(-1);

            calculatedDate = proposedDueDate;
            return true;
        }

        //************************************************************************************

        public DateTime GetDueDate(DateTime invoiceDate, DateTime dueDate)
        {
            if (dateType == DateType.DaysFromNow)
                 return DateTime.Today.AddDays(daysFromNow);

            if (dateType == DateType.CalculatedDate)
                return calculatedDate;

            if (dateType == DateType.OldInvoiceDate)
                return invoiceDate;

            if (dateType == DateType.OldDueDate)
                return dueDate;

            return DateTime.Today; //default
        }

        //************************************************************************************

        public String DisplayDate()
        {
            String result = "The Due date on new invoices will be ";

            if (dateType == DateType.DaysFromNow)
            {
                if (daysFromNow == 0)
                    return result + "Today's date";
                else
                    return result + "in " + daysFromNow + " days time";
            }

            if (dateType == DateType.CalculatedDate)
                return result + calculatedDate.ToString("dd-MMM-yyyy");

            if (dateType == DateType.OldInvoiceDate)
                return result + "the Original Invoice Date";

            if (dateType == DateType.OldDueDate)
                return result + "the Original Invoice Due Date";

            return "Error: The due date has not been set";
        }
    }
}
