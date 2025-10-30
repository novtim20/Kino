using Kino.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkingBD;

namespace Kino.Classes
{
    public class AfishaContext:Afisha
    {
        public AfishaContext(int id, int name,string film,DateTime time, int price):base(id,name,film,time,price) { }
        public static List<AfishaContext> Afishas()
        {
            List<AfishaContext> afishas = new List<AfishaContext>();
            MySqlConnection connection = WorkingBD.Connection.OpenConnection();
            MySqlDataReader afishaQuery = WorkingBD.Connection.Query("SELECT * FROM airlines.kino;", connection);
            while (afishaQuery.Read())
            {
                afishas.Add(new AfishaContext(
                    afishaQuery.GetInt32(1),
                    afishaQuery.GetInt32(2),
                    afishaQuery.GetString(3),
                    afishaQuery.GetDateTime(4),
                    afishaQuery.GetInt32(5)
                    ));
            }
            WorkingBD.Connection.CloseConnection(connection);

            return afishas;
        }
        public void Add()
        {
            string SQL = "INSERT INTO " +
                            "`afisha`(" +
                                "`id`, " +
                                "`name_kinoteatr`, " +
                                "`film`, " +
                                "`time`, " +
                                "`price`) " +
                            "VALUES (" +
                                $"{this.nameA}, " +
                                $"{this.Id}, " +
                                $"'{this.film}', " +
                                $"'{this.tme.ToString("yyyy-MM-dd HH:mm:ss")}', " +
                                $"{this.price})";
            MySqlConnection connection = Connection.OpenConnection();
            Connection.Query(SQL, connection);
            Connection.CloseConnection(connection);
        }
        public void Update()
        {
            string SQL = "UPDATE " +
                            "`afisha` " +
                         "SET " +
                            $"`id`={this.nameA}, " +
                            $"`name_kinoteatr`='{this.Id}', " +
                            $"`film`='{this.film}', " +
                            $"`time`='{this.tme.ToString("yyyy-MM-dd HH:mm:ss")}', " +
                            $"`price`='{this.price}' " +
                         "WHERE " +
                            $"`id`='{this.Id}'";
            MySqlConnection connection = Connection.OpenConnection();
            Connection.Query(SQL, connection);
            Connection.CloseConnection(connection);
        }
        public void Delete()
        {
            string SQL = $"DELETE FROM `afisha` WHERE `id` = {this.Id}";
            MySqlConnection connection = Connection.OpenConnection();
            Connection.Query(SQL, connection);
            Connection.CloseConnection(connection);
        }
    }
}

