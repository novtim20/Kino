using Kino.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkingBD;

namespace Kino.Classes
{
    public class KinoteatrContext : Kinoteatr
    {
        public KinoteatrContext(int id,string name, int kol_zal, int kol_mest) : base(id,name, kol_zal, kol_mest) { }
        public static List<KinoteatrContext> kinoteatrs()
        {
            List<KinoteatrContext> kinoteatrs = new List<KinoteatrContext>();
            MySqlConnection connection = WorkingBD.Connection.OpenConnection();
            MySqlDataReader kinoteatrQuery = WorkingBD.Connection.Query("SELECT * FROM airlines.tickets;", connection);
            while (kinoteatrQuery.Read())
            {
                kinoteatrs.Add(new KinoteatrContext(
                    kinoteatrQuery.GetInt32(1),
                    kinoteatrQuery.GetString(2),
                    kinoteatrQuery.GetInt32(3),
                    kinoteatrQuery.GetInt32(4)
                    ));
            }
            WorkingBD.Connection.CloseConnection(connection);

            return kinoteatrs;
        }
        public void Add()
        {
            string SQL = "INSERT INTO " +
                    "`kinoteatr`(" +
                            "`name`, " +
                            "`count_zal`, " +
                            "`count`) " +
                        "VALUES " +
                            $"('{this.name}', " +
                            $"'{this.kol_zal}', " +
                            $"'{this.kol_mest}')";
            MySqlConnection connection = Connection.OpenConnection();
            Connection.Query(SQL, connection);
            Connection.CloseConnection(connection);
        }

        public void Update()
        {
            string SQL = "UPDATE " +
                            "`kinoteatr` " +
                            "SET " +
                            $"`name`='{this.name}', " +
                            $"`count_zal`={this.kol_zal}, " +
                            $"`count`={this.kol_mest} " +
                            "WHERE " +
                            $"`id`='{this.id}'";
            MySqlConnection connection = Connection.OpenConnection();
            Connection.Query(SQL, connection);
            Connection.CloseConnection(connection);
        }

        public void Delete()
        {
            string SQL = $"DELETE FROM `kinoteatr` WHERE `id` = {this.id}";
            MySqlConnection connection = Connection.OpenConnection();
            Connection.Query(SQL, connection);
            Connection.CloseConnection(connection);
        }
    }

}

