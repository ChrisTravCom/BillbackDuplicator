using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace InvoiceDuplicate
{


    class InvoiceDisplay
    {
        String invoiceNumber;
        String profileName;
        String description;
        decimal invoiceId;



        public InvoiceDisplay(String _invoiceNumber, String _profileName, String _description, decimal _invoiceid)
        {
            invoiceNumber = _invoiceNumber;
            profileName = _profileName;
            description = _description;
            invoiceId = _invoiceid;
        }

        public String InvoiceNumber
        {
            get { return invoiceNumber; }
        }

        public String ProfileName
        {
            get { return profileName; }
        }

        public String Description
        {
            get { return Description; }
        }

        public decimal InvoiceId
        {
            get { return invoiceId; }
        }

        public override string ToString()
        {
            return invoiceNumber + " " + profileName + " " + description;
        }
    }
    
}
