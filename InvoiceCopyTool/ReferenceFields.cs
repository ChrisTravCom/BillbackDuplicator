using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace InvoiceDuplicate
{
    //This class reads in the reference fields then works out where they should be applied and delivers
    //them to the appropriate field

    class ReferenceFields
    {
        private String poNumber;
        private String transactionCode;
        private String groupCode;
        private String tourCode;
        private String gsaNumber;
        private String routingCode;
        private String freeFields;

        public ReferenceFields()
        {
            //constructor with no parameters to create an empty object for where there are no configurable elements
            ClearFields();
        }

        public ReferenceFields(ConfigurableElement[] configurableElements, XmlNodeList mappingsNodeList)
        {
            ClearFields();

            foreach (ConfigurableElement refInHandoff in configurableElements)
            {
                String labelInHandoff = refInHandoff.Label;

                //now see if this has been mapped to anything in the list in config.xml

                foreach(XmlNode mappingNode in mappingsNodeList)
                {
                    XmlElement mappingElement = (XmlElement)mappingNode;
                    String labelInConfigFile = mappingElement.GetElementsByTagName("Label")[0].InnerText;

                    if (labelInConfigFile == labelInHandoff)
                    {
                        //found the match
                        String destinationField = mappingElement.GetElementsByTagName("Destination")[0].InnerText;
                        int freeFieldNumber = 0;

                        //extract free field number if present
                        if (destinationField.Length > 2)
                        {
                            if (destinationField.Substring(0, 2) == "FF")
                            {
                                freeFieldNumber = Convert.ToInt16(destinationField.Substring(2, destinationField.Length - 2));
                                destinationField = "FF"; //strip off the number
                            }
                        }

                        switch (destinationField)
                        {
                            case "PO":
                                poNumber = refInHandoff.Value;
                                break;

                            case "TC":
                                transactionCode = refInHandoff.Value;
                                break;

                            case "GRP":
                                transactionCode = refInHandoff.Value;
                                break;

                            case "TUR":
                                tourCode = refInHandoff.Value;
                                break;

                            case "GSA":
                                gsaNumber = refInHandoff.Value;
                                break;

                            case "RC":
                                routingCode = refInHandoff.Value;
                                break;

                            case "FF":
                                UpdateFreeFields(freeFieldNumber, refInHandoff.Value);
                                break;

                            default:
                                break;
                        }
                    }
                }
            }
        }
         
        //*******************************************************************************************
        private void ClearFields()
        {
            poNumber = "";
            transactionCode = "";
            groupCode = "";
            tourCode = "";
            gsaNumber = "";
            routingCode = "";
            freeFields = "";
        }

        //*******************************************************************************************
        public void UpdateFreeFields(int freeFieldNumber, String inputData)
        {
            //need to insert the correct free field into the free field string

            if (freeFieldNumber == 1)
            {
                //just put in the front 
                freeFields = inputData.Replace('/', '-') + freeFields;
                return;
            }

            Boolean locationFound = false;
            int slashCount = 0;

            for (int pos = 0; pos < freeFields.Length && !locationFound; pos++)
            {
                if (freeFields[pos] == '/')
                {
                    slashCount++;

                    if (slashCount == freeFieldNumber - 1)
                    {
                        //found the place to insert
                        freeFields = freeFields.Insert(pos + 1, inputData.Replace('/', '-'));
                        locationFound = true;
                    }
                }
            }

            if (!locationFound)
            {
                //need to add slashes to get there
                freeFields = freeFields + new String('/', freeFieldNumber - slashCount - 1) + inputData.Replace('/', '-');
            }
        }

        //********************************************************************************************

        public String PONumber
        {
            get { return this.poNumber; }
        }

        public String TourCode
        {
            get { return this.tourCode; }
        }

        public String GroupCode
        {
            get { return this.groupCode; }
        }

        public String TransactionCode
        {
            get { return this.transactionCode; }
        }

        public String GSANumber
        {
            get { return this.gsaNumber; }
        }

        public String RoutingCode
        {
            get { return this.routingCode; }
        }

        public String FreeFieldA
        {
            get
            {
                //need to only return first 250 chars
                if (freeFields.Length > 250)
                    return freeFields.Substring(0, 250);
                
                return freeFields;
            }
        }

        public String FreeFieldB
        {
            get
            {
                //need to only return chars between 251 and 500

                if (freeFields.Length <= 250)
                    return "";

                if (freeFields.Length > 500)
                    return freeFields.Substring(250, 250);

                return freeFields.Substring(250, freeFields.Length - 250);
            }
        }

        public String FreeFieldC
        {
            get
            {
                //need to only return chars between 501 and 750

                if (freeFields.Length <= 500)
                    return "";

                if (freeFields.Length > 750)
                    return freeFields.Substring(500, 250);

                return freeFields.Substring(500, freeFields.Length - 500);
            }
        }

        public String FreeFieldD
        {
            get
            {
                //need to only return chars between 750 and 1000 - lose stuff after 1000

                if (freeFields.Length <= 750)
                    return "";

                if (freeFields.Length > 1000)
                    return freeFields.Substring(750, 250);

                return freeFields.Substring(750, freeFields.Length - 750);
            }
        }
    }
}
