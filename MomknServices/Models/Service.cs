
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class Service
    {


        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }


        private string id;
        public string ID
        {
            get { return id; }
            set { id = value; }
        }


    }

    public class ServicesList
    {


        public ServicesList()
        {
            Services = new List<Service>();
        }

        public List<Service> Services { get; set; }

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

    public class ServiceDenomination
    {


        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }


        private int id;
        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        private string serviceName;
        public string ServiceName
        {
            get { return serviceName; }
            set { serviceName = value; }
        }

        private string serviceEntity;
        public string ServiceEntity
        {
            get { return serviceEntity; }
            set { serviceEntity = value; }
        }

        private string pathClass;
        public string PathClass
        {
            get { return pathClass; }
            set { pathClass = value; }
        }

    }
}