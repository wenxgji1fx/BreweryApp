using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace BreweryApp.Data
{
    public static class DbHelper
    {
        private static readonly string connectionString =
            @"Server=WENXGJI1FX;Database=Kurs.Beer.Hramov;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
