
namespace MomknServices.Models
{
    public class WEReport
    {


        private string ReturnCode;
        public string Code
        {
            get { return ReturnCode; }
            set { ReturnCode = value; }
        }

        private string returnMessage;
        public string Message
        {
            get { return returnMessage; }
            set { returnMessage = value; }
        }

        private string totalPrice;
        public string TotalPrice
        {
            get { return totalPrice; }
            set { totalPrice = value; }
        }

        private string clientPhone;
        public string ClientPhone
        {
            get { return clientPhone; }
            set { clientPhone = value; }
        }



        private string addedTime;
        public string AddedTime
        {
            get { return addedTime; }
            set { addedTime = value; }
        }

        private string WEInvoiceNum;
        public string SimbaReceipt 
        {
            get { return WEInvoiceNum; }
            set { WEInvoiceNum = value; }
        }

        private string mokmnRequestId;
        public string RequestId
        {
            get { return mokmnRequestId; }
            set { mokmnRequestId = value; }
        }

        private string mokmnInvoiceId;
        public string MokmnInvoiceId
        {
            get { return mokmnInvoiceId; }
            set { mokmnInvoiceId = value; }
        }


        private string tel_code;
        public string Tel_code
        {
            get { return tel_code; }
            set { tel_code = value; }
        }

        private string tel_number;
        public string Tel_number
        {
            get { return tel_number; }
            set { tel_number = value; }
        }

        private string provider_response;
        public string WEResponse
        {
            get { return provider_response; }
            set { provider_response = value; }
        }

     

       
       
    }
}