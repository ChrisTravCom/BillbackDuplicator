using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.IO;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Text;

//Installation - Follow wizard to install program
//If program can't connect to database, check odbc name, database username/password in .config file in install folder

//V1.0a  
//Changed to reload interface tables after each write so I don't get duplicate "-1" ID references

//V1.0b
//Default interface in config.xml is now H
//Added entries in xml file to choose the product codes for uk and international hotels
//Always set VAT on Commission on 0
//Agent code  - now look in Interface Code first then agent ID to determine the correct agent number

//V1.1a
//Rework of Hotelzon program

//V1.2
//remove autoPrintFlag from ARInvoices - this is not a standard column in TC Database

//V1.3
//set listbox data to null then back to list to force it to refresh
//Fill each interface datatable just before duplication to prevent complaint of duplicate -1 value for key
//Posting month is just the current month and year
//Allow searching on Description
//Note: Seen nulls in profile and email address data - seems wrong to existing catch is good
//Clear search boxes after duplication

//v1.4
//Put back the missing Invoice Date
//Round currencies to two decimal places

//V1.5
//Use credit card on clients file rather than one used for original guarantee

//V1.6
//New default password processing

//V1.7
//Get card details from vCard view to cope with encryption
//Update Assembly details so it should install over old versions
//Debug now off by default
//Now returns to correct size after minimize to tray
//Added program Icon

//V1.8
//Add check box to allow copy of all rows not just vouchers subject to following rules.....
//Add named ODBC in config file
//Make proper use of optional username/password in config file
//Corrected assembly name to match program name
//Now install into "TravCom" folder

//v1.9
//Removed UpdateDate from Cash Receipts, Profiles, ARInvoiceDetails to work with older databases

//V2.1
//Added comment to config fiel to explain use of AddAllByDefault flag
//Rebuild within VS2012
//Add ZeroOutCommission flag to config - if true then no commission appears on Sale

//V2.2
//Rebuild in VS2013
//Add Licensing
//Fix assembly file version at 1.0
//Default to Debug off (can change in config file)
//Fix icon in form

//V2.3
//New config file option to allow original voucher to appear in interface (alongside the new sale line)

//V2.4
//Use Cards rather than vCards so we pickup encrypted/unencrypted values as appropriate (needed for DB Version 10.32 onwards)
//add a config line so due date can be configured (previously fixed at 10th of next month).
//Show busy cursor during searches

//V2.5
//Not Issued

//V2.6
//Add Visual Licence Code Replacement
//If copying voucher add a suffix to Ticket/Confirmation Number to make it unique

//V2.7
//Feature for Barrhead - but in all versins to keep Generic
//If FF20 contains 0HTLB or 1HTLB then substitute this with 0HTLBB or 1HTLBB, respectively in new Sale Line Only (not voucher)

//V2.8
//Also change 0CARB to 0CARBB and 1CARB to 1CARBB

//V2.9
//Change for V2.7, 2.8 needs to be on Voucher not the Sale because invoice template needs to be able to see difference between "B" and "BB" vouchers

//V3.1
//Make code remember user's last settings for check boxes.
//Add Check boxes for turning on/off billback and keep voucher after billback
//Move DB Access to seperate class
//Sort out the tab-stops

//V3.2
//Allow Nulls in Travel and Return Dates for Voucher to be created
//Allow control of destination interface by user
//Clear TextBox before each duplication to prevent confusion of old and new messages

//V3.3
//Use correct value to set CC details to inHouse in new sale
//Strip off any duplicated card company letters from start of CC Number
//Determine AgencyName from Branch Table to permit agency specific features (in future)
//Copy across VoucherRate and RateType into new sale

//V3.4
//Add Trusted DB connection
//Remove all refernences to [TravCom] in DB connections

//V3.5
//Trap all possible DBNull records in ARInvoices during Copy

//V3.6
//Back to having the extra B on CARB and HTLB in the new sale line rather than the voucher

//V3.7
//For Barrhead, add Invoice Number as suffix in the Source Field
//Trap Nulls in ARInvoice Details where observed

//V3.8
//Put back the try/catch I left commented out in V3.7

//V3.9
//Add Bibby to list of clients that get old invoice number added to Source
//Note all users get the FF20 billback manipulation

//V3.10 (16/02/16)
//More error checking when getting branch
//Handle DB connections for additional client 

//V3.11 (16/02/16)
//Trusted connection at CTI seems not to work so check their normal login first
//Annoying becuase this slows down others when connecting :(

//V4.0 (08/07/16)
//New Feature to allow Sale Vendor number to be changed during billback

//V4.1
//Put original InvoiceDetailID in "Original Invoice Field" for SALE generated from Voucher so we can track back to the precise row data came from in Crystal Reports

//V4.2 (20/02/18)
//AP14 Option to default billbacks from original currency to GBP

//AP7 Drop-down for vendor numbers - not done as this would need management of list contents
//Instead now validate vendor number at time of entry and show vendor name for confirmation to help reduce errors
//Improved response upon startup


//V4.3 (25/05/18)
//New Deafult Vendor Number for vouchers using combo boxes

//V4.4 (04/06/18)
//When adding payment to new invoice, make sure payment currency and amount matches invoice currency and amount

//V5.0
//Move to VS2017 and Save to GIT
//New Install Project



//Still to do (maybe)
//AP16 Add VAT to hotel billbacks (where applicable) - under consideration  - not implemented in this release.


//---------------------------------------------------------------------------------------------------------------------------

[assembly: AssemblyVersion("5.0")] //This one defines the version on screen use first two digits (Major, Minor)
[assembly: AssemblyFileVersion("5.0")] //this one defines the folder used to save data in the registry

namespace InvoiceDuplicate
{
    public partial class Form1 : Form
    {
        enum CheckForBillbackCode {DontCheck, Check};

        String destinationInterfaceInConfigFile;
        String destinationInterface;
        Boolean debugStatus;
        Boolean zeroOutCommission;
        DueDate dueDate;
        String odbcName;

        List<InvoiceDisplay> displayedInvoices;

        DataAccess dataAccess = new DataAccess();

        public Form1()
        {
            InitializeComponent();

            zeroOutCommission = false; //unless different value subsequently read from config file
            debugStatus = false;

            Licencing licenceHandler = new Licencing();
            if (!licenceHandler.ValidateLicence())
            {
                toolStripStatusLabel1.Text = "Invalid Licence";
                buttonSearch.Enabled = false;
                return;
            }

            Application.DoEvents();
            LoadConfiguration();


            Version assemblyVersion = Assembly.GetEntryAssembly().GetName().Version;
            String versionText = assemblyVersion.Major + "." + assemblyVersion.Minor;
            this.Text = "TravCom Billback Invoice Duplicator " + versionText;
            toolStripStatusLabel1.Text = "Please Wait....";

            this.Show();
            Application.DoEvents();

            if (!dataAccess.ConnectToDatabase(textBox1, odbcName))
            {
                toolStripStatusLabel1.Text = "Failed to connect to Database - check app.config settings";
                buttonSearch.Enabled = false;
                return;
            }

            textBox1.AppendText("Connected" + Environment.NewLine);

            string result;

            if (!dataAccess.DetermineAgency(out result))
            {

                textBox1.AppendText(result + Environment.NewLine);
                return;
            }

            DataAccess.GetCurrencyInformation();
            SetCheckBoxes();

            toolStripStatusLabel1.Text = "Connected to TravCom database via ODBC '"+ odbcName + "'";
            buttonDuplicate.Enabled = false;

            // Create the ToolTip and associate with the Form container.
            ToolTip toolTip1 = new ToolTip();

            // Set up the delays for the ToolTip.
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 1000;
            toolTip1.ReshowDelay = 500;
            // Force the ToolTip text to be displayed whether or not the form is active.
            toolTip1.ShowAlways = true;

            //this.textBoxNewVendor1.Validating += new System.ComponentModel.CancelEventHandler(this.textBoxNewVendor1_Validating);  //Handler for error reporting 
            buttonClose.CausesValidation = false; //Don't want to check everything is valid, just want to close

            dueDate = new DueDate();
            displayedInvoices = new List<InvoiceDisplay>();

            String remarks;
            if (dueDate.CalculateDueDate(out remarks))
                textBox1.AppendText(Environment.NewLine + dueDate.DisplayDate() + " (This can be changed from the config file)" + Environment.NewLine);
            else
                textBox1.AppendText(remarks + Environment.NewLine);

            comboBoxNewVendor1.Items.Add(""); //the blank option as first entry
            Object savedValue = System.Windows.Forms.Application.UserAppDataRegistry.GetValue("DefaultNewVendor1");
            if (savedValue != null)
            {
                comboBoxNewVendor1.Items.Add(savedValue.ToString());
            }

            comboBoxNewVendor2.Items.Add(""); //the blank option as first entry
            savedValue = System.Windows.Forms.Application.UserAppDataRegistry.GetValue("DefaultNewVendor2");
            if (savedValue != null)
            {
                comboBoxNewVendor2.Items.Add(savedValue.ToString());
            }
            
            comboBoxNewVendor3.Items.Add(""); //the blank option as first entry
            savedValue = System.Windows.Forms.Application.UserAppDataRegistry.GetValue("DefaultNewVendor3");
            if (savedValue != null)
            {
                comboBoxNewVendor3.Items.Add(savedValue.ToString());
            }
        }

        //*****************************************************************************************************
        //Reads the configuration from the config.xml file in the install folder

        private void LoadConfiguration()
        {
            XmlDocument doc = new XmlDocument();

            try
            {
                String fileLocation = System.Reflection.Assembly.GetExecutingAssembly().Location;
                String directory = Path.GetDirectoryName(fileLocation);
                doc.Load(directory + @"\" + "CONFIG.XML");
            }
            catch (Exception ex)
            {
                textBox1.AppendText("Trying to open config.xml" + ex.Message);
            }

            try
            {
                XmlNodeList dbNodeList = doc.GetElementsByTagName("Debug");
                XmlNode dbNode = dbNodeList[0];
                XmlElement dbElement = (XmlElement)dbNode;
                String dbString = dbElement.InnerText;

                debugStatus = (dbString.ToUpper() == "TRUE");
            }
            catch (Exception ex)
            {
                textBox1.AppendText("Trying to read config Debug status " + ex.Message);
            }

            try
            {
                XmlNodeList interfaceNodeList = doc.GetElementsByTagName("DestinationInterface");
                XmlNode interfaceNode = interfaceNodeList[0];
                XmlElement interfaceElement = (XmlElement)interfaceNode;
                destinationInterfaceInConfigFile = interfaceElement.InnerText.Substring(0, 1); //Don't want multiple characters
            }
            catch (Exception ex)
            {
                textBox1.AppendText("Trying to read config destination interface: " + ex.Message);
            }

            try
            {
                XmlNodeList zeroCommissionList = doc.GetElementsByTagName("ZeroOutCommission");
                XmlNode zeroCommissionNode = zeroCommissionList[0];
                XmlElement zeroCommissionElement = (XmlElement)zeroCommissionNode;
                String zeroCommissionString = zeroCommissionElement.InnerText;

                zeroOutCommission = (zeroCommissionString.ToUpper() == "TRUE");
            }
            catch (Exception ex)
            {
                textBox1.AppendText("Trying to read zero commission config setting " + ex.Message);
            }

            //Only works if you go to Project->Add Reference, .NET, System.Configuration
            System.Collections.Specialized.NameValueCollection appSettings = System.Configuration.ConfigurationManager.AppSettings;

            odbcName = appSettings.Get("ODBCName");

            if (odbcName == null)
            {
                //not found so use normal one
                odbcName = "TravCom";
            }

            textBox1.AppendText("All configuration has been read in" + Environment.NewLine);
        }

        //************************************************************************

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            TCDatabase1.ARInvoicesDataTable matchingInvoices = null;
            listBox1.SelectedItems.Clear(); //nothing selected
            buttonDuplicate.Enabled = false;
            displayedInvoices.Clear(); //nothing in list
            toolStripStatusLabel1.Text = "";
            this.Cursor = Cursors.WaitCursor;

            if (textBoxInvoiceToBeDuplicatedNumber.Text.Length > 2)
            {
                //invoice number present so use that
                textBoxInvoiceToBeDuplicatedNumber.Text = textBoxInvoiceToBeDuplicatedNumber.Text.PadLeft(8, '0');

                String invoiceToCopy = textBoxInvoiceToBeDuplicatedNumber.Text;

                matchingInvoices = DataAccess.arInvoicesTableAdapter.GetDataByInvoiceNumber(invoiceToCopy);
            }
            else if (textBoxDescription.Text.Length > 0)
            {
                if (Regex.IsMatch(textBoxDescription.Text, @"^[a-zA-Z0-9_/ ]+$"))
                {
                    //try with passenger name

                    textBox1.AppendText(Environment.NewLine + "Trying passenger " + textBoxDescription.Text + " ");
                    String searchString = "%" + textBoxDescription.Text + "%";
                    matchingInvoices = DataAccess.arInvoicesTableAdapter.GetDataByDescription(searchString); 
                }
                else
                {
                    toolStripStatusLabel1.Text = "Illegal character in search string";
                }
            }

            Boolean matchesFound = false;

            if (matchingInvoices != null)
            {
                if (matchingInvoices.Count > 0)
                {
                    foreach (TCDatabase1.ARInvoicesRow matchingInvoice in matchingInvoices)
                    {
                        InvoiceDisplay nextInvoice = new InvoiceDisplay(matchingInvoice.InvoiceNumber,
                            matchingInvoice.ProfileNumber, matchingInvoice.Description, matchingInvoice.InvoiceID);

                        displayedInvoices.Add(nextInvoice);
                    }
                    listBox1.DataSource = null; //force it to see change and so refresh screen
                    listBox1.DataSource = displayedInvoices;

                    listBox1.SelectedItems.Clear();
                    matchesFound = true;
                }
            }
            
            if (!matchesFound)
            {
                textBox1.AppendText(Environment.NewLine + "Could not find any matching invoices");
                listBox1.DataSource = displayedInvoices; //clear the list box as well
                listBox1.DataSource = null;
                listBox1.Hide();
                listBox1.Show();
            }

            this.Cursor = Cursors.Default;
        }

        //****************************************************************************

        private void buttonClose_Click(object sender, EventArgs e)
        {
            dataAccess.CloseDBConnection();
            comboBoxNewVendor1.CausesValidation = false; //breaks out of any pending validation 
            comboBoxNewVendor2.CausesValidation = false; //breaks out of any pending validation 
            comboBoxNewVendor3.CausesValidation = false; //breaks out of any pending validation 
            AutoValidate = System.Windows.Forms.AutoValidate.Disable;
            Close();
        }

        //*****************************************************************************

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This tool duplicates already-posted invoices and places the duplicate in the Interface."
                + Environment.NewLine
                + "Select the invoice to be duplicated and press Search. The matching invoices are displayed."
                + Environment.NewLine
                + "Use the check box buttons to select duplication options - hover over the buttons for more details"
                + Environment.NewLine + Environment.NewLine
                + "To Change the Vendor Number on the new sale line (but leave the Vendor Name unchanged)"
                + " enter the desired vendor number in the 'Change this to' box"
                + Environment.NewLine + Environment.NewLine + Environment.NewLine
                + "Highlight the Invoice to be duplicated from the list and press the Duplicate button",
                "Duplication Tool Help", //Caption
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //********************************************************************************

        private void buttonDuplicate_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
                return; //nothing selected!

            textBox1.Clear();
            textBox1.Text = "Duplicating..." + Environment.NewLine;
            Application.DoEvents();

            decimal invoiceToCopyId = displayedInvoices[listBox1.SelectedIndex].InvoiceId;

            try
            {
                TCDatabase1.ARInvoicesDataTable matchingInvoices = DataAccess.arInvoicesTableAdapter.GetDataByInvoiceId(invoiceToCopyId);

                if (matchingInvoices.Count == 0)
                {
                    String invoiceToCopy = displayedInvoices[listBox1.SelectedIndex].InvoiceNumber;
                    textBox1.AppendText(Environment.NewLine + "Could not find invoice " + invoiceToCopy);
                    return;
                }

                DataAccess.ifInvoicesTableAdapter.Fill(DataAccess.ifInvoicesDataTable); //get latest data to stop duplicate -1 key error
                DataAccess.ifInvoiceDetailsTableAdapter.Fill(DataAccess.ifInvoiceDetailsDataTable);
                DataAccess.ifPaymentsTableAdapter.Fill(DataAccess.ifPaymentsDataTable);

                TCDatabase1.ARInvoicesRow existingInvoice = matchingInvoices[0];
                if (debugStatus)
                    textBox1.AppendText(Environment.NewLine + "Found " + existingInvoice.InvoiceID);

                TCDatabase1.IfInvoicesRow newInvoiceRecord = DataAccess.ifInvoicesDataTable.NewIfInvoicesRow();

                newInvoiceRecord.InvoiceID = -1; //set to default so it causes a new one to be created
                newInvoiceRecord.InvoiceNumber = "DEFAULT";

                int? highestRecordNumberSoFar = (int?)DataAccess.ifInvoicesTableAdapter.GetHighestRecordNumber(destinationInterface);
                int newRecordNumber = 0;
                if (!highestRecordNumberSoFar.HasValue)
                    newRecordNumber = 1;
                else
                    newRecordNumber = highestRecordNumberSoFar.Value + 1;

                //Get traveller - needs to be more complex as there could be 0 travellers.

                //String traveller1 = importedHandoff.Travellers[0].TravellerLastname.ToUpper() + "/"
                //    + importedHandoff.Travellers[0].TravellerFirstname.ToUpper()
                //    + importedHandoff.Travellers[0].TravellerTitle.ToString().ToUpper();

                newInvoiceRecord.Record = newRecordNumber;
                newInvoiceRecord.IfMenu = destinationInterface;
                newInvoiceRecord.TransactionType = 0;
                newInvoiceRecord.InvoiceNumber = "DEFAULT";
                newInvoiceRecord.IataNumber = existingInvoice.IataNumber;
                newInvoiceRecord.BranchNumber = existingInvoice.BranchNumber;
                newInvoiceRecord.Division = existingInvoice.Division;
                newInvoiceRecord.ProfileNumber = existingInvoice.ProfileNumber;
                newInvoiceRecord.ProfileName = (!existingInvoice.IsProfileNameNull()) ? existingInvoice.ProfileName : "";

                newInvoiceRecord.ProfileAddress = (!existingInvoice.IsProfileAddressNull()) ? existingInvoice.ProfileAddress : "";
                newInvoiceRecord.ProfilePhoneNumber = "";   //Does not exist in ArInvoices
                newInvoiceRecord.ProfileEmail = (!existingInvoice.IsProfileEmailNull()) ? existingInvoice.ProfileEmail : "";
                newInvoiceRecord.Department = (!existingInvoice.IsDepartmentNull()) ? existingInvoice.Department : "";
                newInvoiceRecord.BookingDate = existingInvoice.BookingDate; 
                newInvoiceRecord.InvoiceDate = DateTime.Today.Date;
                newInvoiceRecord.DueDate = dueDate.GetDueDate(existingInvoice.InvoiceDate, existingInvoice.DueDate);
                newInvoiceRecord.Description = (!existingInvoice.IsDescriptionNull()) ? existingInvoice.Description : "";
                //String travComAgent = GetTravComAgentNumber(importedHandoff.Booker.BookerInternalId);
                newInvoiceRecord.BookingAgentNumber = (!existingInvoice.IsBookingAgentNumberNull()) ? existingInvoice.BookingAgentNumber : "";
                newInvoiceRecord.TicketingAgentNumber = (!existingInvoice.IsTicketingAgentNumberNull()) ? existingInvoice.TicketingAgentNumber : "";
                newInvoiceRecord.OSAgentNumber1 = (!existingInvoice.IsOSAgentNumber1Null()) ? existingInvoice.OSAgentNumber1 : "";
                newInvoiceRecord.OSAgentNumber2 = (!existingInvoice.IsOSAgentNumber2Null()) ? existingInvoice.OSAgentNumber2 : "";
                newInvoiceRecord.RecordLocator = (!existingInvoice.IsRecordLocatorNull()) ? existingInvoice.RecordLocator : "";
                newInvoiceRecord.InvoiceGroup = (!existingInvoice.IsInvoiceGroupNull()) ? existingInvoice.InvoiceGroup : "";
                newInvoiceRecord.InvoiceRemarks = (!existingInvoice.IsInvoiceRemarksNull()) ? existingInvoice.InvoiceRemarks : "";
                newInvoiceRecord.PrivateRemarks = (!existingInvoice.IsPrivateRemarksNull()) ? existingInvoice.PrivateRemarks : "";
                newInvoiceRecord.PostNow = false;
                newInvoiceRecord.Refresh = false;

                //Save the IFInvoice Record

                DataAccess.ifInvoicesDataTable.AddIfInvoicesRow(newInvoiceRecord);
                DataAccess.ifInvoicesTableAdapter.Update(newInvoiceRecord);
                newInvoiceRecord.AcceptChanges();

                //Now see what invoice details records need to be copied

                TCDatabase1.ARInvoiceDetailsDataTable matchingDetailsRecords = DataAccess.arInvoiceDetailsTableAdapter.GetInvoiceDetailsByInvoiceId(existingInvoice.InvoiceID);

                textBox1.AppendText(Environment.NewLine + "Found " + matchingDetailsRecords.Count + " details records ");

                //Now find the new IFInvoice record to see what it's ID is
                TCDatabase1.IfInvoicesDataTable newInvoices = DataAccess.ifInvoicesTableAdapter.GetInvoiceByRecordNumber(newRecordNumber, destinationInterface);

                if (newInvoices.Count != 1)
                {
                    textBox1.AppendText(Environment.NewLine + "Problem with creation of new Invoice record" + newRecordNumber);
                    return;
                }

                decimal newInvoiceRecordID = newInvoices[0].InvoiceID;

                if (debugStatus == true)
                    textBox1.AppendText(Environment.NewLine + "New invoice ID is " + newInvoiceRecordID);

                foreach (TCDatabase1.ARInvoiceDetailsRow existingDetailsRecord in matchingDetailsRecords)
                {
                    if (existingDetailsRecord.SubmitTo == 2)
                    {
                        //This is a Voucher

                        if (checkBoxPerformBillback.Checked == false)
                        {
                            //just copy the voucher as-is as no billback to be performed
                            CopyAcrossExistingInvoiceLine(existingDetailsRecord, newInvoiceRecordID, newRecordNumber, CheckForBillbackCode.DontCheck, existingInvoice.InvoiceNumber);
                        }
                        else
                        {
                            if (existingDetailsRecord.TransactionType == 1)
                            {
                                CreateNewInvoiceDetailsSaleFromVoucher(existingDetailsRecord, newInvoiceRecordID, newRecordNumber, existingInvoice, CheckForBillbackCode.Check);

                                if (checkBoxKeepVoucher.Checked)
                                    CopyAcrossExistingInvoiceLine(existingDetailsRecord, newInvoiceRecordID, newRecordNumber, CheckForBillbackCode.DontCheck, existingInvoice.InvoiceNumber);
                            } //end if transaction == 1
                        }//end of else is not billback
                    } // end if submit to == 2
                    else if (checkBoxAddAllLines.Checked == true)
                    {
                        //not a voucher and these lines are checked for processing
                        CopyAcrossExistingInvoiceLine(existingDetailsRecord, newInvoiceRecordID, newRecordNumber, CheckForBillbackCode.DontCheck, existingInvoice.InvoiceNumber);
                        
                    }
                }
                textBox1.AppendText(Environment.NewLine + "Created new Invoice as Record " + newInvoices[0].Record + " in interface " + destinationInterface);
                textBoxDescription.Text = "";
                textBoxInvoiceToBeDuplicatedNumber.Text = "";
            }
            catch(Exception ex)
            {
                textBox1.AppendText("Invoice processing failed " + ex.Message);
            }
        }

        //**********************************************************************
        private Boolean MatchingClientInDatabase(String profileNumber, out TCDatabase1.ClientProfilesRow clientProfile)
        {
            //Try to work out the profile from our profiles table

            TCDatabase1.ClientProfilesDataTable matchingProfilesTable = DataAccess.clientProfilesTableAdapter.GetClientByInterfaceCode(profileNumber);
            if (matchingProfilesTable.Count > 0)
            {
                //match has been foundc
                clientProfile = matchingProfilesTable[0];
                return true;
            }

            //Not found in interface code so try again using profile number (padded with zeroes)

            matchingProfilesTable = DataAccess.clientProfilesTableAdapter.GetClientByProfileNumber(profileNumber.PadLeft(10, '0'));
            if (matchingProfilesTable.Count > 0)
            {
                //match has been found
                clientProfile = matchingProfilesTable[0];
                return true;
            }

            clientProfile = null;
            return false;
        }

        //**********************************************************************

        private Boolean MatchingVendorInDatabase(String profileNumber, out TCDatabase1.VendorProfilesRow vendorProfile)
        {
            //Try to work out the profile from our profiles table

            TCDatabase1.VendorProfilesDataTable matchingProfilesTable = DataAccess.vendorProfilesTableAdapter.GetVendorByInterfaceCode(profileNumber);
            if (matchingProfilesTable.Count > 0)
            {
                //match has been found
                vendorProfile = matchingProfilesTable[0];
                return true;
            }

            //Not found in interface code so try again using profile number (padded with zeroes)

            matchingProfilesTable = DataAccess.vendorProfilesTableAdapter.GetVendorByProfileNumber(profileNumber.PadLeft(8, '0'));
            if (matchingProfilesTable.Count > 0)
            {
                //match has been found
                vendorProfile = matchingProfilesTable[0];
                return true;
            }

            vendorProfile = null;
            return false;
        }

        //**************************************************************************************************

        private Boolean MatchingAgentInDatabase(String agentNumber, out TCDatabase1.AgentProfilesRow agentProfile)
        {
            //Try to work out the profile from our profiles table

            TCDatabase1.AgentProfilesDataTable matchingProfilesTable = DataAccess.agentProfilesTableAdapter.GetAgentByInterfaceCode(agentNumber);
            if (matchingProfilesTable.Count > 0)
            {
                //match has been found
                agentProfile = matchingProfilesTable[0];
                return true;
            }

            //not found by interface so try by profile number

            matchingProfilesTable = DataAccess.agentProfilesTableAdapter.GetAgentByProfileNumber(agentNumber.PadLeft(6, '0'));
            if (matchingProfilesTable.Count > 0)
            {
                //match has been found
                agentProfile = matchingProfilesTable[0];
                return true;
            }

            agentProfile = null;
            return false;
        }

        //**************************************************************************************************

        private String CreditCardTypePrefix(String cardNumber)
        {
            if (cardNumber.Length < 12)
                return ""; //not a valid card

            String firstDigit = cardNumber.Substring(0, 1);
            String prefix = cardNumber.Substring(0, 2);

            if (firstDigit == "0" || firstDigit == "2" || firstDigit == "7" || firstDigit == "8" || firstDigit == "9")
            {
                return ""; //unknown card type
            }

            if (firstDigit == "4")
                return "VI";

            if (firstDigit == "5" || firstDigit == "6")
                return "MC"; //6 = Maestro

            if (firstDigit == "3")
            {
                if (prefix == "30" || prefix == "36")
                    return "DC";

                if (prefix == "34" || prefix == "37")
                    return "AX";

                return "";
            }

            if (firstDigit == "1")
                return "TP";

            return ""; //default
        }

        //***************************************************************************************************

        private Boolean ConvertCardExpirationDate(String expirationInfo, out DateTime expirationDate)
        {
            expirationDate = new DateTime(); //blank

            if (expirationInfo.Length < 5)
                return false; //too short

            String[] dateComponents = expirationInfo.Split('/');
            if (dateComponents.Count() != 2)
                return false; //should be just month and year

            int month;
            int year;

            if (!Int32.TryParse(dateComponents[0], out month))
                return false; //bad month

            if (month < 1 || month > 12)
                return false;

            if (!Int32.TryParse(dateComponents[1], out year))
                return false; //bad year

            if (year < 100)
                year += 2000;

            if (year < 2000 || year > 2099)
                return false;

            expirationDate = new DateTime(year, month, 1);
            return true;
        }

        //**************************************************************************************************

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
                return; //nothing selected

            UpdateVendorModifcationDetails(displayedInvoices[listBox1.SelectedIndex].InvoiceId);
            //textBox1.AppendText("Selected index" + listBox1.SelectedIndex + Environment.NewLine);

            //textBox1.AppendText("Selected Invoice is " + displayedInvoices[listBox1.SelectedIndex].InvoiceNumber + Environment.NewLine);
            buttonDuplicate.Enabled = true;
        }

        //***************************************************************************************************

        private void CreateNewInvoiceDetailsSaleFromVoucher(TCDatabase1.ARInvoiceDetailsRow existingDetailsRecord,
            decimal newInvoiceRecordID, int newRecordNumber, TCDatabase1.ARInvoicesRow existingInvoice, CheckForBillbackCode billbackCheckStatus)
        {
            //This method is called to process an existing Voucher into a sale

            //Ignore refund vouchers - maybe there is no such thing but best to be sure
            textBox1.AppendText(Environment.NewLine + "Voucher details record " + existingDetailsRecord.PassengerName);

            //now add the invoice details records

            TCDatabase1.IfInvoiceDetailsRow newInvoiceDetailsRecord = DataAccess.ifInvoiceDetailsDataTable.NewIfInvoiceDetailsRow();

            newInvoiceDetailsRecord.InvoiceID = newInvoiceRecordID;
            newInvoiceDetailsRecord.ReservationID = existingDetailsRecord.ReservationID;
            newInvoiceDetailsRecord.TransactionType = 1;
            newInvoiceDetailsRecord.TransactionDate = DateTime.Today.Date;
            newInvoiceDetailsRecord.PostingMonth = DateTime.Today.Year * 100 + DateTime.Today.Month;
            newInvoiceDetailsRecord.SubmitTo = 1; //now want it to be a sale
            newInvoiceDetailsRecord.VendorNumber = ApplyCorrectVendorNumber(existingDetailsRecord.VendorNumber);
            newInvoiceDetailsRecord.VendorName = existingDetailsRecord.VendorName;
            newInvoiceDetailsRecord.VendorFax = existingDetailsRecord.VendorFax;
            newInvoiceDetailsRecord.VendorEmail = (!existingDetailsRecord.IsVendorEmailNull()) ? existingDetailsRecord.VendorEmail : "";
            newInvoiceDetailsRecord.VendorAddress = existingDetailsRecord.VendorAddress;
            newInvoiceDetailsRecord.VendorPhone = existingDetailsRecord.VendorPhone;

            newInvoiceDetailsRecord.ProductCode = existingDetailsRecord.ProductCode;
            newInvoiceDetailsRecord.ChainCode = existingDetailsRecord.ChainCode;
            newInvoiceDetailsRecord.PropertyCode = existingDetailsRecord.PropertyCode;
            newInvoiceDetailsRecord.CommissionClientNumber = existingDetailsRecord.CommissionClientNumber;
            newInvoiceDetailsRecord.AgencyCCCardNumber = ""; //does not exist in ARInvoiceDetails table
            newInvoiceDetailsRecord.AgencyCCVendorNumber = existingDetailsRecord.AgencyCCVendorNumber;
            newInvoiceDetailsRecord.VatCode = existingDetailsRecord.VatCode;

            //Currency calculations are all done in Hotel Currency


            newInvoiceDetailsRecord.PassengerName = existingDetailsRecord.PassengerName;
            newInvoiceDetailsRecord.ValidatingCarrier = existingDetailsRecord.ValidatingCarrier;
            newInvoiceDetailsRecord.TicketNumber = existingDetailsRecord.TicketNumber;
            newInvoiceDetailsRecord.ETicket = existingDetailsRecord.ETicket;
            newInvoiceDetailsRecord.Exchange = existingDetailsRecord.Exchange;
            newInvoiceDetailsRecord.ADM = existingDetailsRecord.ADM;
            newInvoiceDetailsRecord.OriginalTicket = existingDetailsRecord.OriginalTicket;

            //new for V4.1 if voucher then save original InvoiceDetailID 
            newInvoiceDetailsRecord.OriginalInvoice = existingDetailsRecord.InvoiceDetailID.ToString("#");
            
            //New for V4.2 convert to base currency if option has been selected
            decimal exchangeRate = 1;
            string currencyCode = existingDetailsRecord.CurrencyCode;

            if (checkBoxConvertVoucherCurrencyOnBillback.Checked)
            {
                if (!DataAccess.ConvertCurrencyToBase(existingDetailsRecord.CurrencyCode, out exchangeRate, out currencyCode))
                {
                    textBox1.AppendText(Environment.NewLine + "Voucher currency has not been changed. Details for " + currencyCode + " cound not be found" + Environment.NewLine);
                    //still carry on using original values
                }
            }

            newInvoiceDetailsRecord.CurrencyCode = currencyCode;
            newInvoiceDetailsRecord.PublishedFare = Math.Round(existingDetailsRecord.PublishedFare * exchangeRate, 2);
            newInvoiceDetailsRecord.SellingFare = Math.Round(existingDetailsRecord.SellingFare * exchangeRate, 2);
            newInvoiceDetailsRecord.ReferenceFare = Math.Round(existingDetailsRecord.ReferenceFare * exchangeRate, 2);
            newInvoiceDetailsRecord.LowFare = Math.Round(existingDetailsRecord.LowFare * exchangeRate, 2);
            newInvoiceDetailsRecord.Tax1 = Math.Round(existingDetailsRecord.Tax1 * exchangeRate, 2);
            newInvoiceDetailsRecord.Tax2 = Math.Round(existingDetailsRecord.Tax2 * exchangeRate, 2);
            newInvoiceDetailsRecord.Tax3 = Math.Round(existingDetailsRecord.Tax3 * exchangeRate, 2);
            newInvoiceDetailsRecord.Tax4 = Math.Round(existingDetailsRecord.Tax4 * exchangeRate, 2);
            newInvoiceDetailsRecord.Penalty = Math.Round(existingDetailsRecord.Penalty * exchangeRate, 2);

            if (existingDetailsRecord.CurrencyCode != currencyCode)
            {
                //has been converted so recalculate gross amount
                newInvoiceDetailsRecord.GrossAmount = newInvoiceDetailsRecord.SellingFare + newInvoiceDetailsRecord.Tax1 + newInvoiceDetailsRecord.Tax2;
                newInvoiceDetailsRecord.GrossAmount += newInvoiceDetailsRecord.Tax3 + newInvoiceDetailsRecord.Tax4 + newInvoiceDetailsRecord.Penalty;
            }
            else
            {
                //stick with original
                newInvoiceDetailsRecord.GrossAmount = Math.Round(existingDetailsRecord.GrossAmount, 2);
            }

            if (zeroOutCommission) //want no commission when converting a voucher to a sale
            {
                newInvoiceDetailsRecord.CommissionAmount = 0;
                newInvoiceDetailsRecord.VatOnCommission = 0;
                newInvoiceDetailsRecord.PstOnCommission = 0;
                newInvoiceDetailsRecord.PenaltyCommission = 0;
            }
            else
            {
                newInvoiceDetailsRecord.CommissionAmount = Math.Round(existingDetailsRecord.CommissionAmount * exchangeRate, 2);
                newInvoiceDetailsRecord.VatOnCommission = Math.Round(existingDetailsRecord.VatOnCommission * exchangeRate, 2);
                newInvoiceDetailsRecord.PstOnCommission = Math.Round(existingDetailsRecord.PstOnCommission * exchangeRate, 2);
                newInvoiceDetailsRecord.PenaltyCommission = Math.Round(existingDetailsRecord.PenaltyCommission * exchangeRate, 2);
            }

            newInvoiceDetailsRecord.NetFare = Math.Round(existingDetailsRecord.NetFare * exchangeRate, 2);
            newInvoiceDetailsRecord.NetFareValueCode = existingDetailsRecord.NetFareValueCode;
            newInvoiceDetailsRecord.BookingAgentCommission = Math.Round(existingDetailsRecord.BookingAgentCommission * exchangeRate, 2);
            newInvoiceDetailsRecord.TicketingAgentCommission = Math.Round(existingDetailsRecord.TicketingAgentCommission * exchangeRate, 2);
            newInvoiceDetailsRecord.OSAgentCommission1 = Math.Round(existingDetailsRecord.OSAgentCommission1 * exchangeRate, 2);
            newInvoiceDetailsRecord.OSAgentCommission2 = Math.Round(existingDetailsRecord.OSAgentCommission2 * exchangeRate, 2);
            newInvoiceDetailsRecord.International = existingDetailsRecord.International;
            newInvoiceDetailsRecord.ExceptionCode = existingDetailsRecord.ExceptionCode;
            newInvoiceDetailsRecord.GSANumber = existingDetailsRecord.GSANumber;
            newInvoiceDetailsRecord.PurchaseOrder = existingDetailsRecord.PurchaseOrder;

            if (billbackCheckStatus == CheckForBillbackCode.Check)
            {
                //Need to search Free Fields for HTLB and alter to HTLBB 
                String[] modfiedFreeFields = ModifyHTLB(existingDetailsRecord.FreeFieldA,
                   existingDetailsRecord.FreeFieldB, existingDetailsRecord.FreeFieldC, existingDetailsRecord.FreeFieldD);

                newInvoiceDetailsRecord.FreeFieldA = modfiedFreeFields[0];
                newInvoiceDetailsRecord.FreeFieldB = modfiedFreeFields[1];
                newInvoiceDetailsRecord.FreeFieldC = modfiedFreeFields[2];
                newInvoiceDetailsRecord.FreeFieldD = modfiedFreeFields[3];
            }
            else
            {
                //just keep as they were

                newInvoiceDetailsRecord.FreeFieldA = existingDetailsRecord.FreeFieldA;
                newInvoiceDetailsRecord.FreeFieldB = existingDetailsRecord.FreeFieldB;
                newInvoiceDetailsRecord.FreeFieldC = existingDetailsRecord.FreeFieldC;
                newInvoiceDetailsRecord.FreeFieldD = existingDetailsRecord.FreeFieldD;
            }

            newInvoiceDetailsRecord.RoutingCode = existingDetailsRecord.RoutingCode;
            newInvoiceDetailsRecord.TourCode = existingDetailsRecord.TourCode;
            newInvoiceDetailsRecord.GroupCode = existingDetailsRecord.GroupCode;
            newInvoiceDetailsRecord.TransactionCode = existingDetailsRecord.TransactionCode;
            newInvoiceDetailsRecord.Source = AppendBillbackSuffix(existingDetailsRecord.Source, existingInvoice.InvoiceNumber);

            if (existingDetailsRecord.IsTravelDateNull()) //don't try to read null or it will throw exception
                newInvoiceDetailsRecord.SetTravelDateNull();
            else
                newInvoiceDetailsRecord.TravelDate = existingDetailsRecord.TravelDate;

            if (existingDetailsRecord.IsReturnDateNull()) //don't try to read null or it will throw exception
                newInvoiceDetailsRecord.SetReturnDateNull();
            else
                newInvoiceDetailsRecord.ReturnDate = existingDetailsRecord.ReturnDate;

            newInvoiceDetailsRecord.NumberOfDays = existingDetailsRecord.NumberOfDays;
            newInvoiceDetailsRecord.NumberOfPassengers = existingDetailsRecord.NumberOfPassengers;
            newInvoiceDetailsRecord.NumberOfItems = existingDetailsRecord.NumberOfItems;
            newInvoiceDetailsRecord.ItemType = existingDetailsRecord.ItemType;
            newInvoiceDetailsRecord.CityCode = existingDetailsRecord.CityCode;
            newInvoiceDetailsRecord.VoucherRate = Math.Round(existingDetailsRecord.VoucherRate * exchangeRate, 2);
            newInvoiceDetailsRecord.RateType = existingDetailsRecord.RateType;
            newInvoiceDetailsRecord.Status = 0;
            newInvoiceDetailsRecord.VoucherStatus = 0;
            newInvoiceDetailsRecord.APDueDate = DateTime.Today.Date;

            //Save the IFInvoiceDetails Record

            DataAccess.ifInvoiceDetailsDataTable.AddIfInvoiceDetailsRow(newInvoiceDetailsRecord);
            DataAccess.ifInvoiceDetailsTableAdapter.Update(newInvoiceDetailsRecord);
            newInvoiceDetailsRecord.AcceptChanges();

            //Now find the new IFDetails Invoice record to see what it's ID is

            TCDatabase1.IfInvoiceDetailsDataTable newInvoiceDetails = DataAccess.ifInvoiceDetailsTableAdapter.GetDataByInvoiceID(newInvoiceRecordID);

            if (newInvoiceDetails.Count == 0)
            {
                textBox1.AppendText(Environment.NewLine + "Problem with creation of new Invoice Details record " + newRecordNumber);
                return;
            }

            int newestRecord = newInvoiceDetails.Count - 1; //record 0 is the first

            //now see if there is a card on file to make the payment to 

            TCDatabase1.CardsDataTable matchingCardsOnFile = DataAccess.cardsTableAdapter.GetDataByProfileNumber(existingInvoice.ProfileNumber);

            if (matchingCardsOnFile.Count > 0)
            {
                //found one or more default cards

                //reload payments - seems to be necessary to stop -1 ID error
                DataAccess.ifPaymentsTableAdapter.Fill(DataAccess.ifPaymentsDataTable);

                TCDatabase1.IfPaymentsRow newPaymentsRecord = DataAccess.ifPaymentsDataTable.NewIfPaymentsRow();

                TCDatabase1.CardsRow clientDefaultCardDetails = matchingCardsOnFile[0];
                decimal newInvoiceDetailsRecordID = newInvoiceDetails[newestRecord].InvoiceDetailID;

                newPaymentsRecord.InvoiceDetailID = newInvoiceDetailsRecordID;
                newPaymentsRecord.FormOfPayment = 2; //In House
                newPaymentsRecord.AccountNumber = "";
                newPaymentsRecord.BankNumber = "";
                newPaymentsRecord.CCID = clientDefaultCardDetails.CCID;
                newPaymentsRecord.Reference = "";

                //If encrypted then want 10 Xs between csrd company and the last 4 unmasked digits
                //If unencrypted then want card company and full card number

                string cardNumber = clientDefaultCardDetails.CardNumber;
                if (cardNumber.Length >= 3)
                {
                    if (cardNumber.Substring(2).StartsWith("X"))
                    {
                        //Want card company + 10 Xs + last 4 digits
                        cardNumber = clientDefaultCardDetails.CardCompany + "XXXXXXXXXX"
                                                                        + cardNumber.Substring(cardNumber.Length - 4, 4); //encrypted
                    }
                    else
                        cardNumber = clientDefaultCardDetails.CardCompany + clientDefaultCardDetails.CardNumber; // unencrypted
                }

                newPaymentsRecord.Reference = CleanUpCardNumber(cardNumber);
                newPaymentsRecord.ExpirationDate = clientDefaultCardDetails.ExpirationDate;
                newPaymentsRecord.CardHolder = clientDefaultCardDetails.CardHolder;
                newPaymentsRecord.AuthorizationNumber = "";

                //V4.4 Make sure payment currency and amount matches invoice currency and amount
                newPaymentsRecord.Amount = Math.Round(newInvoiceDetailsRecord.GrossAmount, 2);
                newPaymentsRecord.CurrencyCode = newInvoiceDetailsRecord.CurrencyCode;

                //Save the IFPaymentsDetails Record

                DataAccess.ifPaymentsDataTable.AddIfPaymentsRow(newPaymentsRecord);
                DataAccess.ifPaymentsTableAdapter.Update(newPaymentsRecord);
                newPaymentsRecord.AcceptChanges();
            }
        }

        //****************************************************************************************************************

        private String CleanUpCardNumber(string cardNumber)
        {
            //strip off multiple card types which sometime get into card
            //sometimes card number has a "VI" (or two) and together with card company field this results in duplications

            Boolean clean = false;

            while (cardNumber.Length >= 4 && !clean)
            {
                if (cardNumber.Substring(0, 2) != cardNumber.Substring(2,2))
                    clean = true;
                else
                {
                    //matching so could be a duplicate card company
                    if (!cardNumber.Substring(0,2).All(Char.IsLetter))
                        clean = true; //not letters so could be real card number eg 4242..
                    else
                    {
                        //Might be "XX" which is OK as a card details
                        if (cardNumber.Substring(0, 2) == "XX")
                            clean = true;
                        else
                            cardNumber = cardNumber.Substring(2); //strip off first two chars the go round again
                    }
                }
            }

            return cardNumber;
        }

        //******************************************************************************************************************

        private string AppendBillbackSuffix(string source, string invoiceNumber)
        {
            //add -BILLBACK to original source
            //Max 30 chars
            //Old need hyphen if something there already

            //For Barrhead add Invoice Number Instead

            string suffix = "";

            if (DataAccess.agencyName == AgencyNameType.Barrhead || DataAccess.agencyName == AgencyNameType.Bibby)
                suffix = invoiceNumber;     
            else
                suffix = "BILLBACK";

            if (source.Length == 0)
                return suffix;

            string newSource = source + "-" + suffix;

            if (newSource.Length > 30)
                newSource = newSource.Substring(newSource.Length - 30, 30);

            return newSource;
        }

        //***************************************************************************************************************

        private void CopyAcrossExistingInvoiceLine(TCDatabase1.ARInvoiceDetailsRow existingDetailsRecord,
                        decimal newInvoiceRecordID, int newRecordNumber, CheckForBillbackCode billbackCheckStatus, string invoiceNumber)
        {

            //This method is called to copy an exisitng sale or vouche into a new line of the same type.

            String transactionType = (existingDetailsRecord.TransactionType == 1) ? "Sale" : "Refund";

            textBox1.AppendText(Environment.NewLine + transactionType + " details record " + existingDetailsRecord.PassengerName);

            TCDatabase1.IfInvoiceDetailsRow newInvoiceDetailsRecord = DataAccess.ifInvoiceDetailsDataTable.NewIfInvoiceDetailsRow();

            newInvoiceDetailsRecord.InvoiceID = newInvoiceRecordID;
            newInvoiceDetailsRecord.ReservationID = existingDetailsRecord.ReservationID;
            newInvoiceDetailsRecord.TransactionType = existingDetailsRecord.TransactionType;
            newInvoiceDetailsRecord.TransactionDate = DateTime.Today.Date;
            newInvoiceDetailsRecord.PostingMonth = DateTime.Today.Year * 100 + DateTime.Today.Month;
            newInvoiceDetailsRecord.SubmitTo = existingDetailsRecord.SubmitTo;
            newInvoiceDetailsRecord.VendorNumber = existingDetailsRecord.VendorNumber;
            newInvoiceDetailsRecord.VendorName = existingDetailsRecord.VendorName;
            newInvoiceDetailsRecord.VendorFax = existingDetailsRecord.VendorFax;
            newInvoiceDetailsRecord.VendorEmail = (!existingDetailsRecord.IsVendorEmailNull()) ? existingDetailsRecord.VendorEmail : "";
            newInvoiceDetailsRecord.VendorAddress = existingDetailsRecord.VendorAddress;
            newInvoiceDetailsRecord.VendorPhone = existingDetailsRecord.VendorPhone;
            newInvoiceDetailsRecord.ProductCode = existingDetailsRecord.ProductCode;
            newInvoiceDetailsRecord.ChainCode = existingDetailsRecord.ChainCode;
            newInvoiceDetailsRecord.PropertyCode = (!existingDetailsRecord.IsPropertyCodeNull()) ? existingDetailsRecord.PropertyCode : "";
            newInvoiceDetailsRecord.CommissionClientNumber = existingDetailsRecord.CommissionClientNumber;
            newInvoiceDetailsRecord.AgencyCCCardNumber = ""; //This value does not exist in the ARInvoiceDetails Table
            newInvoiceDetailsRecord.AgencyCCVendorNumber = existingDetailsRecord.AgencyCCVendorNumber;
            newInvoiceDetailsRecord.VatCode = existingDetailsRecord.VatCode;
            newInvoiceDetailsRecord.CurrencyCode = existingDetailsRecord.CurrencyCode;
            newInvoiceDetailsRecord.PassengerName = existingDetailsRecord.PassengerName;
            newInvoiceDetailsRecord.ValidatingCarrier = existingDetailsRecord.ValidatingCarrier;
            newInvoiceDetailsRecord.ETicket = existingDetailsRecord.ETicket;
            newInvoiceDetailsRecord.Exchange = existingDetailsRecord.Exchange;
            newInvoiceDetailsRecord.ADM = existingDetailsRecord.ADM;
            newInvoiceDetailsRecord.OriginalTicket = existingDetailsRecord.OriginalTicket;
            newInvoiceDetailsRecord.OriginalInvoice = existingDetailsRecord.OriginalInvoice;
            newInvoiceDetailsRecord.PublishedFare = Math.Round(existingDetailsRecord.PublishedFare, 2);
            newInvoiceDetailsRecord.SellingFare = Math.Round(existingDetailsRecord.SellingFare, 2);
            newInvoiceDetailsRecord.ReferenceFare = Math.Round(existingDetailsRecord.ReferenceFare, 2);
            newInvoiceDetailsRecord.LowFare = Math.Round(existingDetailsRecord.LowFare, 2);
            newInvoiceDetailsRecord.Tax1 = Math.Round(existingDetailsRecord.Tax1, 2);
            newInvoiceDetailsRecord.Tax2 = Math.Round(existingDetailsRecord.Tax2, 2);
            newInvoiceDetailsRecord.Tax3 = Math.Round(existingDetailsRecord.Tax3, 2);
            newInvoiceDetailsRecord.Tax4 = Math.Round(existingDetailsRecord.Tax4, 2);
            newInvoiceDetailsRecord.Penalty = Math.Round(existingDetailsRecord.Penalty, 2);
            newInvoiceDetailsRecord.GrossAmount = Math.Round(existingDetailsRecord.GrossAmount, 2);

            newInvoiceDetailsRecord.CommissionAmount = Math.Round(existingDetailsRecord.CommissionAmount, 2);
            newInvoiceDetailsRecord.VatOnCommission = Math.Round(existingDetailsRecord.VatOnCommission, 2);
            newInvoiceDetailsRecord.PstOnCommission = Math.Round(existingDetailsRecord.PstOnCommission, 2);
            newInvoiceDetailsRecord.PenaltyCommission = Math.Round(existingDetailsRecord.PenaltyCommission, 2);
            newInvoiceDetailsRecord.NetFare = Math.Round(existingDetailsRecord.NetFare, 2);
            newInvoiceDetailsRecord.NetFareValueCode = existingDetailsRecord.NetFareValueCode;
            newInvoiceDetailsRecord.BookingAgentCommission = Math.Round(existingDetailsRecord.BookingAgentCommission, 2);
            newInvoiceDetailsRecord.TicketingAgentCommission = Math.Round(existingDetailsRecord.TicketingAgentCommission, 2);
            newInvoiceDetailsRecord.OSAgentCommission1 = Math.Round(existingDetailsRecord.OSAgentCommission1, 2);
            newInvoiceDetailsRecord.OSAgentCommission2 = Math.Round(existingDetailsRecord.OSAgentCommission2, 2);
            newInvoiceDetailsRecord.International = existingDetailsRecord.International;
            newInvoiceDetailsRecord.ExceptionCode = existingDetailsRecord.ExceptionCode;
            newInvoiceDetailsRecord.GSANumber = existingDetailsRecord.GSANumber;
            newInvoiceDetailsRecord.PurchaseOrder = existingDetailsRecord.PurchaseOrder;

            if (billbackCheckStatus == CheckForBillbackCode.Check)
            {
                //Need to search Free Fields for HTLB and alter to HTLBB 
                String[] modfiedFreeFields = ModifyHTLB(existingDetailsRecord.FreeFieldA,
                   existingDetailsRecord.FreeFieldB, existingDetailsRecord.FreeFieldC, existingDetailsRecord.FreeFieldD);

                newInvoiceDetailsRecord.FreeFieldA = modfiedFreeFields[0];
                newInvoiceDetailsRecord.FreeFieldB = modfiedFreeFields[1];
                newInvoiceDetailsRecord.FreeFieldC = modfiedFreeFields[2];
                newInvoiceDetailsRecord.FreeFieldD = modfiedFreeFields[3];
            }
            else
            {
                //just keep as they were

                newInvoiceDetailsRecord.FreeFieldA = existingDetailsRecord.FreeFieldA;
                newInvoiceDetailsRecord.FreeFieldB = existingDetailsRecord.FreeFieldB;
                newInvoiceDetailsRecord.FreeFieldC = (!existingDetailsRecord.IsFreeFieldCNull()) ? existingDetailsRecord.FreeFieldC : ""; //old upgraded DB
                newInvoiceDetailsRecord.FreeFieldD = (!existingDetailsRecord.IsFreeFieldDNull()) ? existingDetailsRecord.FreeFieldD : "";
            }

            newInvoiceDetailsRecord.RoutingCode = existingDetailsRecord.RoutingCode;
            newInvoiceDetailsRecord.TourCode = existingDetailsRecord.TourCode;
            newInvoiceDetailsRecord.GroupCode = existingDetailsRecord.GroupCode;
            newInvoiceDetailsRecord.TransactionCode = existingDetailsRecord.TransactionCode;

            String source = (!existingDetailsRecord.IsSourceNull()) ? existingDetailsRecord.Source : "";
            newInvoiceDetailsRecord.Source = AppendBillbackSuffix(source, invoiceNumber); 

            newInvoiceDetailsRecord.TicketNumber = existingDetailsRecord.TicketNumber; //put original there for now

            //need to determine a new ticket suffix to suit result if this is a voucher

            if (newInvoiceDetailsRecord.SubmitTo == 2)
            {
                string ticketToAppend = existingDetailsRecord.TicketNumber;
                if (ticketToAppend.Length > 20)
                    ticketToAppend = ticketToAppend.Substring(0, 19);

                Boolean foundGoodSuffix = false;

                for (int suffix = 64 + 1; suffix <= 64 + 26 && !foundGoodSuffix; suffix++)
                {
                    char suffixChar = (char)suffix;
                    string newTicketNumber = ticketToAppend + suffixChar;

                    TCDatabase1.ARInvoiceDetailsDataTable matchingDetails
                        = DataAccess.arInvoiceDetailsTableAdapter.GetVoucherByPassengerNameAndTicketNumber(existingDetailsRecord.PassengerName, newTicketNumber);

                    if (matchingDetails.Count == 0)
                    {
                        newInvoiceDetailsRecord.TicketNumber = newTicketNumber;
                        foundGoodSuffix = true;
                    }
                }

                if (!foundGoodSuffix)
                    textBox1.AppendText(Environment.NewLine + "Warning cannot allocate unique ticket number to voucher. Voucher will not post");
            }

            if (existingDetailsRecord.IsTravelDateNull()) //don't try to read null or it will throw exception
                newInvoiceDetailsRecord.SetTravelDateNull();
            else
                newInvoiceDetailsRecord.TravelDate = existingDetailsRecord.TravelDate;

            if (existingDetailsRecord.IsReturnDateNull()) //don't try to read null or it will throw exception
                newInvoiceDetailsRecord.SetReturnDateNull();
            else
                newInvoiceDetailsRecord.ReturnDate = existingDetailsRecord.ReturnDate;

            newInvoiceDetailsRecord.NumberOfDays = existingDetailsRecord.NumberOfDays;
            newInvoiceDetailsRecord.NumberOfPassengers = existingDetailsRecord.NumberOfPassengers;
            newInvoiceDetailsRecord.NumberOfItems = existingDetailsRecord.NumberOfItems;
            newInvoiceDetailsRecord.ItemType = existingDetailsRecord.ItemType;
            newInvoiceDetailsRecord.CityCode = existingDetailsRecord.CityCode;
            newInvoiceDetailsRecord.VoucherRate = existingDetailsRecord.VoucherRate;
            newInvoiceDetailsRecord.RateType = existingDetailsRecord.RateType;
            newInvoiceDetailsRecord.Status = existingDetailsRecord.Status;
            newInvoiceDetailsRecord.VoucherStatus = existingDetailsRecord.VoucherStatus;
            newInvoiceDetailsRecord.APDueDate = DateTime.Today.Date;

            //Save the IFInvoiceDetails Record
            DataAccess.ifInvoiceDetailsDataTable.AddIfInvoiceDetailsRow(newInvoiceDetailsRecord);
            DataAccess.ifInvoiceDetailsTableAdapter.Update(newInvoiceDetailsRecord);
            newInvoiceDetailsRecord.AcceptChanges();

            //now see if this record has any segments to be copied over

            //TCDatabase1.ARInvoiceDetailsDataTable matchingDetailsRecords = arInvoiceDetailsTableAdapter.GetInvoiceDetailsByInvoiceId(existingInvoice.InvoiceID);
            TCDatabase1.SegmentsDataTable matchingSegmentsRecords = DataAccess.segmentsTableAdapter.GetSegmentsByInvoiceDetailID(existingDetailsRecord.InvoiceDetailID);

            textBox1.AppendText(Environment.NewLine + "Found " + matchingSegmentsRecords.Count + " segment records ");

            //Now find the new IFDetails Invoice record to see what it's ID is

            TCDatabase1.IfInvoiceDetailsDataTable newIfInvoiceDetails = DataAccess.ifInvoiceDetailsTableAdapter.GetDataByInvoiceID(newInvoiceRecordID);

            if (newIfInvoiceDetails.Count == 0)
            {
                textBox1.AppendText(Environment.NewLine + "Problem with creation of new Invoice Details record " + newRecordNumber);
                return;
            }

            int newestRecord = newIfInvoiceDetails.Count - 1; //record 0 is the first

            decimal newInvoiceDetailRecordID = newIfInvoiceDetails[newestRecord].InvoiceDetailID;

            if (debugStatus == true)
                textBox1.AppendText(Environment.NewLine + "New invoice Detail Record ID is " + newInvoiceDetailRecordID);

            foreach (TCDatabase1.SegmentsRow existingSegmentsRecord in matchingSegmentsRecords)
            {
                TCDatabase1.IfSegmentsRow newIfSegmentsRecord = DataAccess.ifSegmentsDataTable.NewIfSegmentsRow();

                newIfSegmentsRecord.InvoiceDetailID = newIfInvoiceDetails[newestRecord].InvoiceDetailID;
                newIfSegmentsRecord.LegNumber = existingSegmentsRecord.LegNumber;
                newIfSegmentsRecord.DepartureCityCode = existingSegmentsRecord.DepartureCityCode;
                newIfSegmentsRecord.DepartureInfo = existingSegmentsRecord.DepartureInfo;
                newIfSegmentsRecord.ArrivalCityCode = existingSegmentsRecord.ArrivalCityCode;
                newIfSegmentsRecord.ArrivalInfo = existingSegmentsRecord.ArrivalInfo;
                newIfSegmentsRecord.AirlineCode = existingSegmentsRecord.AirlineCode;
                newIfSegmentsRecord.FlightNumber = existingSegmentsRecord.FlightNumber;
                newIfSegmentsRecord.ClassOfService = existingSegmentsRecord.ClassOfService;
                newIfSegmentsRecord.XO = existingSegmentsRecord.XO;
                newIfSegmentsRecord.DI = existingSegmentsRecord.DI;
                newIfSegmentsRecord.FareBasis = existingSegmentsRecord.FareBasis;
                newIfSegmentsRecord.LegPrice = existingSegmentsRecord.LegPrice;
                newIfSegmentsRecord.Mileage = existingSegmentsRecord.Mileage;

                //Save the IFInvoiceDetails Record
                DataAccess.ifSegmentsDataTable.AddIfSegmentsRow(newIfSegmentsRecord);
                DataAccess.ifSegmentsTableAdapter.Update(newIfSegmentsRecord);
                newIfSegmentsRecord.AcceptChanges();
            }
        }

        //**************************************************************************************************************

        String[] ModifyHTLB(String freeFieldsA, String freeFieldsB, String freeFieldsC, String freeFieldsD)
        {
            //Looks at the Free Fields and if FF20 contains 0HTLB or 1HTLB then replaces that with 0HTLBB or 1HTLBB respectively
            //Looks at the Free Fields and if FF20 contains 0CARTLB or 1CARB then replaces that with 0CARBB or 1CARBB respectively

            //Load output with input to start with as this is the most likely outcome
            String[] outputFreeFields = new String[4];
            outputFreeFields[0] = freeFieldsA;
            outputFreeFields[1] = freeFieldsB;
            outputFreeFields[2] = freeFieldsC;
            outputFreeFields[3] = freeFieldsD;

            String allFreeFields = "/" + freeFieldsA + freeFieldsB + freeFieldsC + freeFieldsD; //leading slash gers FF1 into array [1]
            String[] individualFreeFields = allFreeFields.Split('/');

            if (individualFreeFields.GetUpperBound(0) < 20)
                return outputFreeFields; //return the default as FF20 does not exist; (FF20 is 21st entry in array but as count from zero it is ubound 20)

            string ff20 = individualFreeFields[20];
            Boolean changeMade = false;

            Match carBookingMatch = new Regex(@"[01]CARB").Match(ff20);
            Match carBillbackMatch = new Regex(@"[01]CARBB").Match(ff20);
            
            if (carBookingMatch.Success && !carBillbackMatch.Success)
            {
                //Found what we want so make the change and reformat the freefields
                individualFreeFields[20] = individualFreeFields[20].Replace("CARB", "CARBB");
                changeMade = true;
            }

            Match hotelBookingMatch = new Regex(@"[01]HTLB").Match(ff20);
            Match hotelBillbackMatch = new Regex(@"[01]HTLBB").Match(ff20);

            if (hotelBookingMatch.Success && !hotelBillbackMatch.Success)
            {
                //Found what we want so make the change and reformat the freefields
                individualFreeFields[20] = individualFreeFields[20].Replace("HTLB", "HTLBB");
                changeMade = true;
            }

            if (!changeMade)
                return outputFreeFields; // nothing happened

            //Need to reformat free fields into 250 byte groups

            StringBuilder newAllFreeFields = new StringBuilder();
            for (int field = 1; field <= individualFreeFields.GetUpperBound(0); field++)
            {
                newAllFreeFields.Append("/" + individualFreeFields[field]);
            }

            String newAllFreeFieldsString = newAllFreeFields.ToString().Substring(1); //Substring drop the preceeding slash

            if (newAllFreeFieldsString.Length <= 250)
            {
                outputFreeFields[0] = newAllFreeFieldsString;
                return outputFreeFields;
            }

            outputFreeFields[0] = newAllFreeFieldsString.Substring(0, 250);
            if (newAllFreeFieldsString.Length <= 500)
            {
                outputFreeFields[1] = newAllFreeFieldsString.Substring(250);
                return outputFreeFields;
            }

            outputFreeFields[1] = newAllFreeFieldsString.Substring(250, 250);
            if (newAllFreeFieldsString.Length <= 750)
            {
                outputFreeFields[2] = newAllFreeFieldsString.Substring(500);
                return outputFreeFields;
            }

            outputFreeFields[2] = newAllFreeFieldsString.Substring(500, 250);
            outputFreeFields[3] = newAllFreeFieldsString.Substring(750);

            if (outputFreeFields[3].Length > 250)
                outputFreeFields[3] = outputFreeFields[3].Substring(0, 250);

            return outputFreeFields;
        }

        //********************************************************************************************************

        private void SetCheckBoxes()
        {
            Object result = System.Windows.Forms.Application.UserAppDataRegistry.GetValue("PerformBillback");
            if (result != null)
            {
                Boolean boxState = false;
                if (Boolean.TryParse((String)result, out boxState))
                    checkBoxPerformBillback.Checked = boxState;
            }
            else
                checkBoxPerformBillback.Checked = true;

            toolTip1.SetToolTip(this.checkBoxPerformBillback, "When selected, vouchers on the original invoice will be converted to sale lines on the new invoice");

            result = System.Windows.Forms.Application.UserAppDataRegistry.GetValue("ConvertVoucherCurrencyOnBillback");
            if (result != null)
            {
                Boolean boxState = false;
                if (Boolean.TryParse((String)result, out boxState))
                   checkBoxConvertVoucherCurrencyOnBillback.Checked = boxState;
            }
            else
                checkBoxConvertVoucherCurrencyOnBillback.Checked = true;

            checkBoxConvertVoucherCurrencyOnBillback.Text = "Upon billback, convert non-" + DataAccess.baseCurrency + " vouchers to " + DataAccess.baseCurrency + " sales";
            toolTip1.SetToolTip(this.checkBoxConvertVoucherCurrencyOnBillback, "When selected, vouchers on the original invoice will be converted to sale lines in the Base Currency");

            result = System.Windows.Forms.Application.UserAppDataRegistry.GetValue("AddAllInvoiceLines");
            if (result != null)
            {
                Boolean boxState = false;
                if (Boolean.TryParse((String)result, out boxState))
                    checkBoxAddAllLines.Checked = boxState;
            }
            else
                checkBoxAddAllLines.Checked = false;

            toolTip1.SetToolTip(this.checkBoxAddAllLines, "When selected, all lines on the original invoice (not just Vouchers) will be transferred to the new invoice");

            SetKeepVoucherCheckBox();
            toolTip1.SetToolTip(this.checkBoxKeepVoucher, "This is only aplicable when billback is selected.\nWhen selected, a copy of the voucher is also kept in the new invoice.");

            result = System.Windows.Forms.Application.UserAppDataRegistry.GetValue("DestinationInterface");
            if (result == null)
            {
                //not set in users area so use value from Config File
                comboBoxDestination.SelectedItem = destinationInterfaceInConfigFile;
            }
            else
                comboBoxDestination.SelectedItem = result;

            toolTip1.SetToolTip(this.comboBoxDestination, "This is the TravCom interface where the new Invoice will be placed.");

            groupBoxSaleVendorModification.Enabled = checkBoxPerformBillback.Checked; //V4.0 Set it to match 
        }

        //***********************************************************************************************************

        private void SetKeepVoucherCheckBox()
        {
            //This should be greyed and empty if we are not performing billback
            if (!checkBoxPerformBillback.Checked)
            {
                checkBoxKeepVoucher.Checked = false;
                checkBoxKeepVoucher.Enabled = false;
                return;
            }

            //If not performing billback then enable it and use value from registry to set it correctly

            checkBoxKeepVoucher.Enabled = true;

            Object result = System.Windows.Forms.Application.UserAppDataRegistry.GetValue("KeepVoucherAfterBillback");
            if (result != null)
            {
                Boolean boxState = false;
                if (Boolean.TryParse((String)result, out boxState))
                    checkBoxKeepVoucher.Checked = boxState;
            }
            else
                checkBoxKeepVoucher.Checked = false;
        }

        //***********************************************************************************************************

        private void SetConvertVoucherCurrencyCheckBox()
        {
            //This should be greyed and empty if we are not performing billback
            if (!checkBoxPerformBillback.Checked)
            {
                checkBoxConvertVoucherCurrencyOnBillback.Checked = false;
                checkBoxConvertVoucherCurrencyOnBillback.Enabled = false;
                return;
            }

            //If not performing billback then enable it and use value from registry to set it correctly

            checkBoxConvertVoucherCurrencyOnBillback.Enabled = true;

            Object result = System.Windows.Forms.Application.UserAppDataRegistry.GetValue("ConvertVoucherCurrencyOnBillback");
            if (result != null)
            {
                Boolean boxState = false;
                if (Boolean.TryParse((String)result, out boxState))
                    checkBoxConvertVoucherCurrencyOnBillback.Checked = boxState;
            }
            else
                checkBoxConvertVoucherCurrencyOnBillback.Checked = false;
        }
        //*************************************************************************************************************

        private void checkBoxAddAllLines_CheckStateChanged(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.UserAppDataRegistry.SetValue("AddAllInvoiceLines", checkBoxAddAllLines.Checked == true);
        }

        //**************************************************************************************************************

        private void checkBoxKeepVoucher_CheckStateChanged(object sender, EventArgs e)
        {
            //Only record changes if we are in billback
            if (checkBoxPerformBillback.Checked)
                System.Windows.Forms.Application.UserAppDataRegistry.SetValue("KeepVoucherAfterBillback", checkBoxKeepVoucher.Checked == true);
        }

        //**************************************************************************************************************

        private void checkBoxConvertVoucherCurrencyOnBillback_CheckStateChanged(object sender, EventArgs e)
        {
            //Only record changes if we are in billback
            if (checkBoxPerformBillback.Checked)
                System.Windows.Forms.Application.UserAppDataRegistry.SetValue("ConvertVoucherCurrencyOnBillback", checkBoxConvertVoucherCurrencyOnBillback.Checked == true);
        }
        
        //****************************************************************************************************************

        private void checkBoxPerformBillback_CheckStateChanged(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.UserAppDataRegistry.SetValue("PerformBillback", checkBoxPerformBillback.Checked == true);

            SetKeepVoucherCheckBox(); //This depends upon Billback state
            SetConvertVoucherCurrencyCheckBox(); //This depends upon Billback state

            groupBoxSaleVendorModification.Enabled = checkBoxPerformBillback.Checked; //V4.0 Set it to match 
        }

        //*******************************************************************************************************************

        private void comboBoxDestination_SelectedIndexChanged(object sender, EventArgs e)
        {
            destinationInterface = (String)comboBoxDestination.SelectedItem;
            System.Windows.Forms.Application.UserAppDataRegistry.SetValue("DestinationInterface", destinationInterface);
        } 

        //******************************************************************************************

        private void UpdateVendorModifcationDetails(decimal invoiceID)
        {
            labelCurrentVendor1.Text = "No Vouchers Found";
            textBoxCurrentVendor1.Text = "";
            labelNewVendor1.Visible = false;
            comboBoxNewVendor1.Visible = false;

            labelCurrentVendor2.Text = "";
            textBoxCurrentVendor2.Text = "";
            labelNewVendor2.Visible = false;
            comboBoxNewVendor2.Visible = false;

            labelCurrentVendor3.Text = "";
            textBoxCurrentVendor3.Text = "";
            labelNewVendor3.Visible = false;
            comboBoxNewVendor3.Visible = false;

            TCDatabase1.ARInvoiceDetailsDataTable matchingDetailsRecords = DataAccess.arInvoiceDetailsTableAdapter.GetInvoiceDetailsByInvoiceId(invoiceID);
            int displayedRowNumber = 1;
            System.Globalization.TextInfo textInfo = new System.Globalization.CultureInfo("en-US", false).TextInfo;

            foreach (TCDatabase1.ARInvoiceDetailsRow row in matchingDetailsRecords)
            {
                if (row.SubmitTo == 2)
                {
                    TravelType travelType = TravelType.UNKNOWN;

                    if (DataAccess.GetTravelType(row.ProductCode, out travelType))
                    {

                        String displayedInformation =  row.VendorNumber + " " + textInfo.ToTitleCase(row.VendorName.ToLower()); 
                         
                        if (travelType == TravelType.HOTEL)
                            displayedInformation = "Current Hotel Vendor = " + displayedInformation;
                        else if (travelType == TravelType.CAR)
                            displayedInformation = "Current Car Vendor = " + displayedInformation;

                        if (displayedRowNumber == 1)
                        {
                            labelCurrentVendor1.Text = displayedInformation;
                            textBoxCurrentVendor1.Text = row.VendorNumber;
                            labelNewVendor1.Visible = true;
                            labelNewVendor1.Text = "Change Vendor to:";
                            comboBoxNewVendor1.Visible = true;
                            comboBoxNewVendor1.SelectedIndex = 0; //show first entry
                            displayedRowNumber++;
                        }

                        if (displayedRowNumber == 2 && row.VendorNumber != textBoxCurrentVendor1.Text)
                        {
                            labelCurrentVendor2.Text = displayedInformation;
                            textBoxCurrentVendor2.Text = row.VendorNumber;
                            labelNewVendor2.Visible = true;
                            labelNewVendor2.Text = "Change Vendor to:";
                            comboBoxNewVendor2.Visible = true;
                            comboBoxNewVendor2.SelectedIndex = 0; //show first entry
                            displayedRowNumber++;
                        }

                        if (displayedRowNumber == 3 && row.VendorNumber != textBoxCurrentVendor1.Text && row.VendorNumber != textBoxCurrentVendor2.Text)
                        {
                            labelCurrentVendor3.Text = displayedInformation;
                            textBoxCurrentVendor3.Text = row.VendorNumber;
                            labelNewVendor3.Visible = true;
                            labelNewVendor3.Text = "Change Vendor to:";
                            comboBoxNewVendor3.Visible = true;
                            comboBoxNewVendor3.SelectedIndex = 0; //show first entry
                            displayedRowNumber++;
                        }
                    }
                }
            }
        }

        //***************************************************************************************

        private Boolean IsNewVendorNumberValid(string vendorNumberUnderTest, out string remarks)
        {
            TCDatabase1.VendorProfilesDataTable vendorProfiles = DataAccess.vendorProfilesTableAdapter.GetVendorByProfileNumber(vendorNumberUnderTest);
            remarks = "";

            if (vendorProfiles == null)
            {
                remarks = "Vendor " + vendorNumberUnderTest + " not found" + Environment.NewLine;
                return false;
            }

            if (vendorProfiles.Count < 1)
            {
                remarks = "Vendor " + vendorNumberUnderTest + " not found" + Environment.NewLine;
                return false;
            }

            remarks = vendorProfiles[0].FullName;
            return true;
        }

        //*************************************************************************************

        private string ApplyCorrectVendorNumber(string currentVendorNumber)
        {
            //See if vendor number has been overridden by a modified number

            if (textBoxCurrentVendor1.Text == currentVendorNumber && comboBoxNewVendor1.Text != "")
                return comboBoxNewVendor1.Text;

            if (textBoxCurrentVendor2.Text == currentVendorNumber && comboBoxNewVendor2.Text != "")
                return comboBoxNewVendor2.Text;

            if (textBoxCurrentVendor3.Text == currentVendorNumber && comboBoxNewVendor3.Text != "")
                return comboBoxNewVendor3.Text;

            return currentVendorNumber; //no change
        }

        //**********************************************************

        private void comboBoxNewVendor1_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (comboBoxNewVendor1.Text != "" )
            {
                string remarks = "";
                comboBoxNewVendor1.Text = comboBoxNewVendor1.Text.PadLeft(8, '0').ToUpper();
                comboBoxNewVendor1.Text = comboBoxNewVendor1.Text.Substring(comboBoxNewVendor1.Text.Length - 8, 8); //truncate to 8 if too long
                if (!IsNewVendorNumberValid(comboBoxNewVendor1.Text, out remarks))
                {
                    e.Cancel = true; //Cancel as not valid
                    this.errorProvider1.SetError(comboBoxNewVendor1, remarks);
                    labelNewVendor1.Text = "Change Vendor to:";
                }
                else
                {
                    labelNewVendor1.Text = remarks.ToLower(); //Show vendor name for information
                }
            }
        }

        private void comboBoxNewVendor1_Validated(object sender, EventArgs e)
        {
            this.errorProvider1.SetError(comboBoxNewVendor1, ""); //All clear now

            if (comboBoxNewVendor1.Text != "" && comboBoxNewVendor1.Text != null)
            {
                if (comboBoxNewVendor1.Text != (String)System.Windows.Forms.Application.UserAppDataRegistry.GetValue("DefaultNewVendor1"))
                {
                    System.Windows.Forms.Application.UserAppDataRegistry.SetValue("DefaultNewVendor1", comboBoxNewVendor1.Text);
                    comboBoxNewVendor1.Items.Clear(); //reload contents to make this the new default
                    comboBoxNewVendor1.Items.Add("");
                    comboBoxNewVendor1.Items.Add(comboBoxNewVendor1.Text);
                }
            }
        }

        //**************************************************

        private void comboBoxNewVendor2_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (comboBoxNewVendor2.Text != "")
            {
                string remarks = "";
                comboBoxNewVendor2.Text = comboBoxNewVendor2.Text.PadLeft(8, '0').ToUpper();
                comboBoxNewVendor2.Text = comboBoxNewVendor2.Text.Substring(comboBoxNewVendor2.Text.Length - 8, 8); //truncate to 8 if too long
                if (!IsNewVendorNumberValid(comboBoxNewVendor2.Text, out remarks))
                {
                    e.Cancel = true; //Cancel as not valid
                    this.errorProvider1.SetError(comboBoxNewVendor2, remarks);
                    labelNewVendor2.Text = "Change Vendor to:";
                }
                else
                {
                    labelNewVendor2.Text = remarks.ToLower(); //Show vendor name for information
                }
            }
        }

        private void comboBoxNewVendor2_Validated(object sender, EventArgs e)
        {
            this.errorProvider1.SetError(comboBoxNewVendor2, ""); //All clear now

            if (comboBoxNewVendor2.Text != "" && comboBoxNewVendor2.Text != null)
            {
                if (comboBoxNewVendor2.Text != (String)System.Windows.Forms.Application.UserAppDataRegistry.GetValue("DefaultNewVendor2"))
                {
                    System.Windows.Forms.Application.UserAppDataRegistry.SetValue("DefaultNewVendor2", comboBoxNewVendor2.Text);
                    comboBoxNewVendor2.Items.Clear(); //reload contents to make this the new default
                    comboBoxNewVendor2.Items.Add("");
                    comboBoxNewVendor2.Items.Add(comboBoxNewVendor2.Text);
                }
            }
        }

        //**********************************************************

        private void comboBoxNewVendor3_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (comboBoxNewVendor3.Text != "")
            {
                string remarks = "";
                comboBoxNewVendor3.Text = comboBoxNewVendor3.Text.PadLeft(8, '0').ToUpper();
                comboBoxNewVendor3.Text = comboBoxNewVendor3.Text.Substring(comboBoxNewVendor3.Text.Length - 8, 8); //truncate to 8 if too long
                if (!IsNewVendorNumberValid(comboBoxNewVendor3.Text, out remarks))
                {
                    e.Cancel = true; //Cancel as not valid
                    this.errorProvider1.SetError(comboBoxNewVendor3, remarks);
                    labelNewVendor3.Text = "Change Vendor to:";
                }
                else
                {
                    labelNewVendor3.Text = remarks.ToLower(); //Show vendor name for information
                }
            }
        }

        private void comboBoxNewVendor3_Validated(object sender, EventArgs e)
        {
            this.errorProvider1.SetError(comboBoxNewVendor3, ""); //All clear now

            if (comboBoxNewVendor3.Text != "" && comboBoxNewVendor3.Text != null)
            {
                if (comboBoxNewVendor3.Text != (String)System.Windows.Forms.Application.UserAppDataRegistry.GetValue("DefaultNewVendor3"))
                {
                    System.Windows.Forms.Application.UserAppDataRegistry.SetValue("DefaultNewVendor3", comboBoxNewVendor3.Text);
                    comboBoxNewVendor3.Items.Clear(); //reload contents to make this the new default
                    comboBoxNewVendor3.Items.Add("");
                    comboBoxNewVendor3.Items.Add(comboBoxNewVendor3.Text);
                }
            }
        }

        //**************************************************
    }         
}
