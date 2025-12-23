using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DDRigMonitoring.Utility;
using System.Data.SqlClient;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.WebPages;
using System.Web.UI.WebControls;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.UI.WebControls.WebParts;
using System.Runtime.InteropServices.ComTypes;
using System.Text.RegularExpressions;
using System.Reflection.Emit;
using Newtonsoft.Json.Linq;
using System.Data.SqlTypes;
using System.Runtime.InteropServices;
using static System.Net.WebRequestMethods;
using System.Web.Services.Description;
using InitWeb.Models;
namespace InitWeb.Business_logic
{
    public class DDRigBS
    {
        private Database database;
        public DDRigBS()
        {
            database = new Database(Database.Source.REDBOW, Database.Catalog.Thailis);
        }

        public List<RigModel> GetAllRigs(String Line)
        {


            DataTable tmpTable = new DataTable();
            List<RigModel> result = new List<RigModel>();
            
            string queryStr;

            //queryStr = "select  NameRig, Ltrim(RTRIM(StatBtn)) as 'StatBtn', CellNo, StartUpdate From DDRigTstLog where NameRig ='" + Line + "' order by CellNo ";
            queryStr = "select  rtl.NameRig, Ltrim(RTRIM(rtl.StatBtn)) as 'StatBtn', rtl.CellNo,rcd.CellName , rtl.StartUpdate From DDRigTstLog rtl " +
                       "inner join DDRigCellDesc rcd on rtl.CellNo = rcd.CellNo where rtl.NameRig ='" + Line + "' order by rtl.CellNo ";
            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new RigModel
                    {
                        NameRig = row["NameRig"].ToString(),
                        CellNo = row["CellName"].ToString(),
                        StatBtn = row["StatBtn"].ToString(),
                        StartUpdate = row["StartUpdate"].ToTypeDateTIme()


                    });

                }
            }

            return result;
        

    }


    public List<RigBarModel> GetBarcStat(String Location)
        {


            DataTable tmpTable = new DataTable();
            List<RigBarModel> result = new List<RigBarModel>();

            string queryStr;

            
            queryStr = "select CASerial1, CASerial2, Status, Text1, Text2 from DDRigBarcMange where Location ='" + Location + "'  ";
            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new RigBarModel
                    {
                        CASerial1 = row["CASerial1"].ToString(),
                        CASerial2 = row["CASerial2"].ToString(),
                        Status = row["Status"].ToString(),
                        Text1 = row["Text1"].ToString(),
                        Text2 = row["Text2"].ToString(),


                    });

                }
            }

            return result;
        }

    }
}