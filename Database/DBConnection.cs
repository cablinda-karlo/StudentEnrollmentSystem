using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace StudentEnrollmentSystem.Database
{
    public class DBConnection
    {
        private MySqlConnection conn;

        public MySqlConnection GetConnection()
        {
            conn = new MySqlConnection(
                "server=localhost;" +
                "port=3306;" +
                "database=enrollment_db;" +
                "uid=root;" +
                "pwd=;"
            );

            return conn;
        }
    }
}