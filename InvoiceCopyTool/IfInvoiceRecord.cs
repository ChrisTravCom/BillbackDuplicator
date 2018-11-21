using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace InvoiceDuplicate
{
    class IfInvoiceRecord
    {
        int recordNumber;
        String invoiceNumber;
        DateTime invoiceDate;
        String description32;
        String profileNumber;

        public IfInvoiceRecord( int _recordNumber,
                                String _invoiceNumber,
                                DateTime _invoiceDate,
                                String _description,
                                String _profileNumber)
        {
            recordNumber = _recordNumber;
            invoiceNumber = _invoiceNumber;
            invoiceDate = _invoiceDate;
            description32 = _description;
            if (description32.Length > 32)
                description32 = description32.Substring(32);

            profileNumber = _profileNumber;
        }

        public override String ToString()
        {
            return recordNumber.ToString().PadLeft(6, '0') + " " + invoiceNumber.PadRight(9, ' ')
                + invoiceDate.ToString("d") + " " + description32.PadRight(32, ' ') + " " + profileNumber;
        }
    }
}
