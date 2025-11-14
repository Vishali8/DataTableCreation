using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataTableCreation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                DataTable dataTable = new DataTable();
                /* DataColumn ID = new DataColumn("ID");
                 ID.DataType = typeof(int);
                 ID.Unique = true;
                 ID.AllowDBNull = false;
                 ID.AutoIncrement = true;
                 ID.AutoIncrementSeed = 101;
                 ID.AutoIncrementStep = 1;*/
                DataColumn ID = new DataColumn
                {
                    DataType = typeof(int),
                    ColumnName = "ID",
                    Unique = true,
                    AllowDBNull = false,
                    AutoIncrement = true,
                    AutoIncrementSeed = 101,
                    AutoIncrementStep = 1
                };
                dataTable.Columns.Add(ID);

                DataColumn Name = new DataColumn("Name");
                Name.DataType = typeof(string);
                Name.Unique = false;
                Name.AllowDBNull = false;
                dataTable.Columns.Add(Name);

                DataColumn Email = new DataColumn("Email");
                Email.DataType = typeof(string);
                Email.Unique = false;
                Email.AllowDBNull = true;
                dataTable.Columns.Add(Email);

                dataTable.PrimaryKey = new DataColumn[] { ID };

                DataRow row1 = dataTable.NewRow();               
                row1["Name"] = "VIshali";
                row1["Email"] = "rvishali1997@gmail.com";
                dataTable.Rows.Add(row1);

                dataTable.Rows.Add(null, "aravind", "arvintwist@gmail.com");

                foreach (DataRow row in dataTable.Rows)
                {
                    Console.WriteLine(row[0] + ", " + row[1] + ", " + row[2]);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadKey();
        
        }
    }
}
