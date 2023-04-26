
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Models;
using MomknServices.Classes;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class ReturnPlaceController : ApiController
    {
        DataTable DtMsg;


        [ActionName("PointsCategorie")]
        [HttpGet]
        [Tokenization]
        public PlaceList GetGovernment(string Language = "ar")
        {
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;


            PlaceList plList = new PlaceList();
            try
            {

                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, CommandType.StoredProcedure, "SelectGovernment");

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if (ds.Tables[0].Rows[i][0].ToString() == "0")
                        continue;
                    Place pl = new Place();

                    pl.Name = ds.Tables[0].Rows[i][1].ToString();
                    pl.ID = ds.Tables[0].Rows[i][0].ToString();

                    plList.Places.Add(pl);
                }

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                }
             





            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
               
            }
            plList.Code = DtMsg.Rows[0][0].ToString();
            plList.Message = DtMsg.Rows[0][1].ToString();

            return plList;

        }


        [HttpGet]
        [Tokenization]
        public PlaceList GetCity(string place, string Language = "ar")
        {
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;


            PlaceList plList = new PlaceList();
            try
            {

                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, "SelectCity",place);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    if (ds.Tables[0].Rows[i][0].ToString() == "0")
                        continue;
                    Place pl = new Place();

                    pl.Name = ds.Tables[0].Rows[i][1].ToString();
                    pl.ID = ds.Tables[0].Rows[i][0].ToString();

                    plList.Places.Add(pl);
                }

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                }




            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            plList.Code = DtMsg.Rows[0][0].ToString();
            plList.Message = DtMsg.Rows[0][1].ToString();

            return plList;

        }

     

   

       
    }
}
