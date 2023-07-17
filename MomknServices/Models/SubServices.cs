
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class SubService
    {


        private string serviceName;
        public string ServiceName
        {
            get { return serviceName; }
            set { serviceName = value; }
        }


        private double price;
        public double Price
        {
            get { return price; }
            set { price = value; }
        }


        private string serviceId;
        public string ServiceId
        {
            get { return serviceId; }
            set { serviceId = value; }
        }

        private int count;
        public int Count
        {
            get { return count; }
            set { count = value; }
        }

    }

    public class SubServiceList
    {


        public SubServiceList()
        {
            Services = new List<SubService>();
        }

        public List<SubService> Services { get; set; }

        private string code;

        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string message;

        public string Message
        {
            get { return message; }
            set { message = value; }
        }



    }

    public class GovernorateServices
    {

        public GovernorateServices()
        {
            Service = new List<ServiceList>();
        }



        private int id;

        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        private string categoryName;
        public string CategoryName
        {
            get { return categoryName; }
            set { categoryName = value; }
        }

        public List<ServiceList> Service { get; set; }



    }

    public class ServiceList
    {
        private string billerID;
        public string BillerID
        {
            get { return billerID; }
            set { billerID = value; }
        }

        private string serviceName;
        public string ServiceName
        {
            get { return serviceName; }
            set { serviceName = value; }
        }

        private string categoryID;
        public string CategoryID
        {
            get { return categoryID; }
            set { categoryID = value; }
        }
    }

    public class GovernorateCategory
    {
        public GovernorateCategory()
        {
            GovernorateServices = new List<GovernorateServices>();
        }

        public List<GovernorateServices> GovernorateServices { get; set; }

        private string code;

        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        private string message;

        public string Message
        {
            get { return message; }
            set { message = value; }
        }

    }
}