using Microsoft.Data.SqlClient;
using RegistrationApp.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace RegistrationApp.DAL
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public List<UserRegistration> GetAllUsers()
        {
            var list = new List<UserRegistration>();

            using (var con = GetConnection())
            using (var cmd = new SqlCommand("UserInformation", con))
            {

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "SELECT");

                con.Open();

                using (var dr = cmd.ExecuteReader())
                {

                    while (dr.Read())
                    {

                        list.Add(new UserRegistration
                        {

                            Id = dr["Id"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Id"]),

                            Name = dr["Name"].ToString(),

                            Email = dr["Email"].ToString(),

                            Phone = dr["Phone"].ToString(),

                            Address = dr["Address"] == DBNull.Value ? "" : dr["Address"].ToString(),

                            StateId = dr["StateId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["StateId"]),

                            CityId = dr["CityId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CityId"])

                        });

                    }

                }

            }

            return list;
        }
        public UserRegistration GetUserById(int id)
        {
            using (var con = GetConnection())
            using (var cmd = new SqlCommand("UserInformation", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "UPDATE");
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new UserRegistration
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Name = dr["Name"].ToString(),
                            Email = dr["Email"].ToString(),
                            Phone = dr["Phone"].ToString(),
                            Address = dr["Address"].ToString(),
                            StateId = Convert.ToInt32(dr["StateId"]),
                            CityId = Convert.ToInt32(dr["CityId"])
                        };
                    }
                }
            }
            return null;
        }

        public void InsertUser(UserRegistration user)
        {
            using (var con = GetConnection())
            using (var cmd = new SqlCommand("UserInformation", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "INSERT");

                cmd.Parameters.AddWithValue("@Name", user.Name);

                cmd.Parameters.AddWithValue("@Email", user.Email);

                cmd.Parameters.AddWithValue("@Phone", user.Phone);

                cmd.Parameters.AddWithValue("@Address",
                user.Address ?? "");

                cmd.Parameters.AddWithValue("@StateId",
                user.StateId);

                cmd.Parameters.AddWithValue("@CityId",
                user.CityId);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }
        public void UpdateUser(UserRegistration user)
        {
            using (var con = GetConnection())
            using (var cmd = new SqlCommand("UserInformation", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "UPDATE");

                cmd.Parameters.AddWithValue("@Id", user.Id);

                cmd.Parameters.AddWithValue("@Name", user.Name);

                cmd.Parameters.AddWithValue("@Email", user.Email);

                cmd.Parameters.AddWithValue("@Phone", user.Phone);

                cmd.Parameters.AddWithValue("@Address",
                user.Address ?? "");

                cmd.Parameters.AddWithValue("@StateId",
                user.StateId);

                cmd.Parameters.AddWithValue("@CityId",
                user.CityId);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteUser(int id)
        {
            using (var con = GetConnection())
            using (var cmd = new SqlCommand("UserInformation", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "DELETE");

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public List<StateModel> GetStates()
        {
            var list = new List<StateModel>();

            using (var con = GetConnection())

            using (var cmd = new SqlCommand("UserInformation", con))
            {

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "ShowState");

                con.Open();

                using (var dr = cmd.ExecuteReader())
                {

                    while (dr.Read())
                    {

                        list.Add(new StateModel
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            StateName = dr["StateName"].ToString()
                        });

                    }

                }

            }

            return list;
        }

        public List<CityModel> GetCitiesByState(int stateId)
        {
            var list = new List<CityModel>();

            using (var con = GetConnection())

            using (var cmd = new SqlCommand("UserInformation", con))
            {

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "ShowCity");

                cmd.Parameters.AddWithValue("@StateId", stateId);

                con.Open();

                using (var dr = cmd.ExecuteReader())
                {

                    while (dr.Read())
                    {

                        list.Add(new CityModel
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            CityName = dr["CityName"].ToString()
                        });

                    }

                }

            }

            return list;
        }
    }
}