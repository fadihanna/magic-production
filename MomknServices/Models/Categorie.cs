
using System.Collections.Generic;


namespace MomknServices.Models
{
    public class Categorie
    {


        private int categorienumber;
        public int CategorieNumber
        {
            get { return categorienumber; }
            set { categorienumber = value; }
        }


        private string id;
        public string ID
        {
            get { return id; }
            set { id = value; }
        }


    }

    public class CategoriesList
    {


        public CategoriesList()
        {
            Categories = new List<Categorie>();
        }

        public List<Categorie> Categories { get; set; }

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