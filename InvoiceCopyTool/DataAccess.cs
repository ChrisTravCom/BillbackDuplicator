using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InvoiceDuplicate
{
    public enum AgencyNameType
    {
        Unknown,
        Barrhead,
        Bibby,
        CTI
    }

    public enum TravelType
    {
        UNKNOWN,
        AIR = 10,
        CAR = 11,
        HOTEL = 12,
        FERRY = 13,
        TOUR = 14,
        RAIL = 15,
        INSURANCE = 16,
        FEE = 17,
        VISAS = 18,
        MISCELLANEOUS = 30
    }

    class DataAccess
    {
        public static AgencyNameType agencyName;
 
        public static InvoiceDuplicate.TCDatabase1TableAdapters.IfInvoicesTableAdapter ifInvoicesTableAdapter;
        public static InvoiceDuplicate.TCDatabase1.IfInvoicesDataTable ifInvoicesDataTable;

        public static InvoiceDuplicate.TCDatabase1TableAdapters.IfInvoiceDetailsTableAdapter ifInvoiceDetailsTableAdapter;
        public static InvoiceDuplicate.TCDatabase1.IfInvoiceDetailsDataTable ifInvoiceDetailsDataTable;

        public static InvoiceDuplicate.TCDatabase1TableAdapters.IfPaymentsTableAdapter ifPaymentsTableAdapter;
        public static InvoiceDuplicate.TCDatabase1.IfPaymentsDataTable ifPaymentsDataTable;

        public static InvoiceDuplicate.TCDatabase1TableAdapters.SegmentsTableAdapter segmentsTableAdapter;

        public static InvoiceDuplicate.TCDatabase1TableAdapters.IfSegmentsTableAdapter ifSegmentsTableAdapter;
        public static InvoiceDuplicate.TCDatabase1.IfSegmentsDataTable ifSegmentsDataTable;

        public static InvoiceDuplicate.TCDatabase1TableAdapters.CurrenciesTableAdapter currenciesTableAdapter;
        public static InvoiceDuplicate.TCDatabase1.CurrenciesDataTable currenciesDataTable;

        public static InvoiceDuplicate.TCDatabase1TableAdapters.VendorProfilesTableAdapter vendorProfilesTableAdapter;
        public static InvoiceDuplicate.TCDatabase1TableAdapters.ClientProfilesTableAdapter clientProfilesTableAdapter;
        public static InvoiceDuplicate.TCDatabase1TableAdapters.AgentProfilesTableAdapter agentProfilesTableAdapter;
        public static InvoiceDuplicate.TCDatabase1TableAdapters.IataNumbersTableAdapter iataNumbersTableAdapter;
        public static InvoiceDuplicate.TCDatabase1TableAdapters.ARInvoicesTableAdapter arInvoicesTableAdapter;
        public static InvoiceDuplicate.TCDatabase1TableAdapters.ARInvoiceDetailsTableAdapter arInvoiceDetailsTableAdapter;
        public static InvoiceDuplicate.TCDatabase1TableAdapters.CashReceiptsTableAdapter cashReceiptsTableAdapter;
        public static InvoiceDuplicate.TCDatabase1TableAdapters.CardsTableAdapter cardsTableAdapter;
        public static InvoiceDuplicate.TCDatabase1TableAdapters.BranchesTableAdapter branchesTableAdapter;
        public static InvoiceDuplicate.TCDatabase1TableAdapters.ProductCodesTableAdapter productCodesTableAdapter;

        public static string baseCurrency = "XBT";

        System.Data.Odbc.OdbcConnection conn;

        public DataAccess()
        {
            ifInvoicesTableAdapter = new TCDatabase1TableAdapters.IfInvoicesTableAdapter();
            ifInvoicesDataTable = new TCDatabase1.IfInvoicesDataTable();

            ifInvoiceDetailsTableAdapter = new TCDatabase1TableAdapters.IfInvoiceDetailsTableAdapter();
            ifInvoiceDetailsDataTable = new TCDatabase1.IfInvoiceDetailsDataTable();

            ifPaymentsTableAdapter = new TCDatabase1TableAdapters.IfPaymentsTableAdapter();
            ifPaymentsDataTable = new TCDatabase1.IfPaymentsDataTable();

            ifSegmentsTableAdapter = new TCDatabase1TableAdapters.IfSegmentsTableAdapter();
            ifSegmentsDataTable = new TCDatabase1.IfSegmentsDataTable();

            currenciesTableAdapter = new TCDatabase1TableAdapters.CurrenciesTableAdapter();
            currenciesDataTable = new TCDatabase1.CurrenciesDataTable();

            segmentsTableAdapter = new TCDatabase1TableAdapters.SegmentsTableAdapter();
            vendorProfilesTableAdapter = new TCDatabase1TableAdapters.VendorProfilesTableAdapter();
            clientProfilesTableAdapter = new TCDatabase1TableAdapters.ClientProfilesTableAdapter();
            agentProfilesTableAdapter = new TCDatabase1TableAdapters.AgentProfilesTableAdapter();
            iataNumbersTableAdapter = new TCDatabase1TableAdapters.IataNumbersTableAdapter();
            arInvoicesTableAdapter = new TCDatabase1TableAdapters.ARInvoicesTableAdapter();
            arInvoiceDetailsTableAdapter = new TCDatabase1TableAdapters.ARInvoiceDetailsTableAdapter();
            cashReceiptsTableAdapter = new TCDatabase1TableAdapters.CashReceiptsTableAdapter();
            cardsTableAdapter = new TCDatabase1TableAdapters.CardsTableAdapter();
            branchesTableAdapter = new TCDatabase1TableAdapters.BranchesTableAdapter();
            productCodesTableAdapter = new TCDatabase1TableAdapters.ProductCodesTableAdapter();

            agencyName = AgencyNameType.Unknown;
        }

        //**************************************************************************************

        public Boolean ConnectToDatabase(TextBox textBox, string odbcName)
        {
            textBox.AppendText("Connecting to ODBC " + odbcName + "...." + Environment.NewLine);

            conn = new System.Data.Odbc.OdbcConnection();
            Boolean connected = false;

            if (!connected)
            {
                //try to use the 3nd default values - for CTI (as trusted connection does not seem good

                string username = "travcom3"; // appSettings.Get("DatabaseUserName");
                string password = "hydr@graph7";// appSettings.Get("DatabasePassword");

                String connectionCommand = "Dsn=" + odbcName + ";description=TravCom Data Source;uid=" + username + ";" + "pwd=" + password + ";";

                conn.ConnectionString = connectionCommand;

                try
                {
                    conn.Open();
                    connected = true;
                    textBox.AppendText("Connected with 3rd alternate username/password" + Environment.NewLine);
                }
                catch (Exception)
                {
                }
            }

            if (!connected)
            {
                string connectionCommand = "Dsn=" + odbcName + ";uid=;" + "Pwd=;Trusted_Connection=yes";
                conn.ConnectionString = connectionCommand;

                try
                {
                    conn.Open();
                    connected = true;
                    textBox.AppendText("Connected with Trusted Connection" + Environment.NewLine);
                }
                catch (Exception)
                {
                    //textBox1.AppendText("Failed to connect to data source " + ex.Message + Environment.NewLine);
                    //return;
                }
            }

            if (!connected)
            {
                //Now try with the default values

                string username = "sa"; // textBoxUserName.Text;
                string password = "travcom"; // textBoxPassword.Text;

                String connectionCommand = "Dsn=" + odbcName + ";description=TravCom Data Source;uid=" + username + ";" + "pwd=" + password + ";";

                conn = new System.Data.Odbc.OdbcConnection();
                conn.ConnectionString = connectionCommand;

                try
                {
                    conn.Open();
                    connected = true;
                    textBox.AppendText("Connected with Default username/password" + Environment.NewLine);
                }
                catch (Exception)
                {
                    //textBox1.AppendText("Failed to connect to data source " + ex.Message + Environment.NewLine);
                    //return;
                }
            }

            if (!connected)
            {
                //try again but this time use the 2nd default values

                string username = "sa"; // appSettings.Get("DatabaseUserName");
                string password = "latitude1962$";// appSettings.Get("DatabasePassword");

                String connectionCommand = "Dsn=" + odbcName + ";description=TravCom Data Source;uid=" + username + ";" + "pwd=" + password + ";";

                conn.ConnectionString = connectionCommand;

                try
                {
                    conn.Open();
                    connected = true;
                    textBox.AppendText("Connected with alternate username/password" + Environment.NewLine);
                }
                catch (Exception)
                {
                }
            }

            if (!connected)
            {
                //try again but this time use the 3nd default values

                string username = "travcom3"; // appSettings.Get("DatabaseUserName");
                string password = "hydr@graph7";// appSettings.Get("DatabasePassword");

                String connectionCommand = "Dsn=" + odbcName + ";description=TravCom Data Source;uid=" + username + ";" + "pwd=" + password + ";";

                conn.ConnectionString = connectionCommand;

                try
                {
                    conn.Open();
                    connected = true;
                    textBox.AppendText("Connected with 3rd alternate username/password" + Environment.NewLine);
                }
                catch (Exception)
                {
                }
            }

            if (!connected)
            {
                //try again but this time use the values from the App Config file
                //Only works if you go to Project->Add Reference, .NET, System.Configuration
                System.Collections.Specialized.NameValueCollection appSettings = System.Configuration.ConfigurationManager.AppSettings;   
                string username = appSettings.Get("DatabaseUserName");
                string password = appSettings.Get("DatabasePassword");

                String connectionCommand = "Dsn=" + odbcName + ";description=TravCom Data Source;uid=" + username + ";" + "pwd=" + password + ";";

                conn.ConnectionString = connectionCommand;

                try
                {
                    conn.Open();
                    connected = true;
                    textBox.AppendText("Connected with bespoke username/password" + Environment.NewLine);
                }
                catch (Exception)
                {
                    return false;
                }
            }

            ifInvoicesTableAdapter.Connection = conn;
            ifInvoiceDetailsTableAdapter.Connection = conn;
            ifPaymentsTableAdapter.Connection = conn;
            ifSegmentsTableAdapter.Connection = conn;
            clientProfilesTableAdapter.Connection = conn;
            vendorProfilesTableAdapter.Connection = conn;
            agentProfilesTableAdapter.Connection = conn;
            iataNumbersTableAdapter.Connection = conn;
            arInvoicesTableAdapter.Connection = conn;
            arInvoiceDetailsTableAdapter.Connection = conn;
            cashReceiptsTableAdapter.Connection = conn;
            cardsTableAdapter.Connection = conn;
            segmentsTableAdapter.Connection = conn;
            branchesTableAdapter.Connection = conn;
            productCodesTableAdapter.Connection = conn;
            currenciesTableAdapter.Connection = conn;

            return true;
        }

        //**************************************************************************************************

        public static void GetCurrencyInformation()
        {
            Object currencyCode = DataAccess.currenciesTableAdapter.GetBaseCurrencyCode();
            baseCurrency = (string)currencyCode;

            currenciesTableAdapter.Fill(currenciesDataTable);
        }

        //*************************************************************************************************

        public Boolean DetermineAgency(out string result)
        {
            result = "";

            try
            {
                TCDatabase1.BranchesDataTable branches = branchesTableAdapter.GetData();

                foreach (TCDatabase1.BranchesRow branch in branches)
                {
                    if (branch.BranchNumber == 1)
                    {
                        String upperCaseBranch = branch.AgencyName.ToUpper();

                        if (upperCaseBranch.Contains("BARRHEAD"))
                            agencyName = AgencyNameType.Barrhead;

                        if (upperCaseBranch.Contains("BIBBY"))
                            agencyName = AgencyNameType.Bibby;

                        if (upperCaseBranch.Contains("CTI ") || upperCaseBranch.Equals("CTI")) //Worried other clients might have 'cti' inside their names
                            agencyName = AgencyNameType.CTI;
                    }
                }
            }
            catch (Exception ex)
            {
                result = ex.Message;

                if (ex.InnerException != null)
                    result += Environment.NewLine + ex.InnerException;

                return false;
            }

            return true;
        }

        //************************************************************************************************

        public void CloseDBConnection()
        {
            if (conn != null)
            {
                if (conn.State == System.Data.ConnectionState.Open)
                    conn.Close();
            }
        }

        //***********************************************************************************************

        public static Boolean GetTravelType(int productCode, out TravelType travelType)
        {
            travelType = TravelType.UNKNOWN;

            TCDatabase1.ProductCodesDataTable matchingEntries = productCodesTableAdapter.GetDataByProductCode(productCode);

            if (matchingEntries == null)
                return false;

            if (matchingEntries.Count < 1)
                return false;

            travelType = (TravelType)matchingEntries[0].TravelType;
            return true;
        }

        //*************************************************************************************************

        public static Boolean ConvertCurrencyToBase(String originalCurrencyCode, out decimal exchangeRate, out String newCurrencyCode)
        {
            newCurrencyCode = originalCurrencyCode;
            exchangeRate = 1;

            Object rate = currenciesTableAdapter.GetExchangeRate(originalCurrencyCode);

            if (rate == null)
                return false;

            newCurrencyCode = baseCurrency;
            exchangeRate = Convert.ToDecimal(rate);
            return true;
        }
    }
}
