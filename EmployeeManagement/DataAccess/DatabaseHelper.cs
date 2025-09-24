using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using EmployeeManagement.Models;

namespace EmployeeManagement.DataAccess
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper(string customConnectionString = null)
        {
            if (!string.IsNullOrEmpty(customConnectionString))
            {
                connectionString = customConnectionString;
            }
            else
            {
                connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            }
        }

        public bool TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection failed: {ex.Message}", "Database Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public List<Employee> GetEmployees(int? statusId = null, int? depId = null, int? postId = null, string lastNamePart = null)
        {
            var employees = new List<Employee>();
            
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    using (var command = new SqlCommand("GetPersons", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        command.Parameters.AddWithValue("@StatusId", statusId ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@DepId", depId ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@PostId", postId ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@LastNamePart", string.IsNullOrEmpty(lastNamePart) ? (object)DBNull.Value : lastNamePart);
                        
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                employees.Add(new Employee
                                {
                                    Id = reader.GetInt32("id"),
                                    FullName = reader.GetString("FullName"),
                                    StatusName = reader.GetString("StatusName"),
                                    DepName = reader.GetString("DepName"),
                                    PostName = reader.GetString("PostName"),
                                    DateEmploy = reader.GetDateTime("date_employ"),
                                    DateUneploy = reader.IsDBNull("date_uneploy") ? (DateTime?)null : reader.GetDateTime("date_uneploy")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving employees: {ex.Message}", "Database Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return employees;
        }

        public List<StatisticsData> GetEmployStats(int statusId, DateTime dateFrom, DateTime dateTo)
        {
            var stats = new List<StatisticsData>();
            
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    using (var command = new SqlCommand("GetEmployStats", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@StatusId", statusId);
                        command.Parameters.AddWithValue("@DateFrom", dateFrom);
                        command.Parameters.AddWithValue("@DateTo", dateTo);
                        
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                stats.Add(new StatisticsData
                                {
                                    Date = reader.GetDateTime("EmployDate"),
                                    Count = reader.GetInt32("EmployeeCount")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving employment statistics: {ex.Message}", "Database Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return stats;
        }

        public List<StatisticsData> GetUnemployStats(int statusId, DateTime dateFrom, DateTime dateTo)
        {
            var stats = new List<StatisticsData>();
            
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    using (var command = new SqlCommand("GetUnemployStats", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@StatusId", statusId);
                        command.Parameters.AddWithValue("@DateFrom", dateFrom);
                        command.Parameters.AddWithValue("@DateTo", dateTo);
                        
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                stats.Add(new StatisticsData
                                {
                                    Date = reader.GetDateTime("UnemployDate"),
                                    Count = reader.GetInt32("EmployeeCount")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving unemployment statistics: {ex.Message}", "Database Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return stats;
        }

        public List<KeyValuePair<int, string>> GetStatuses()
        {
            var statuses = new List<KeyValuePair<int, string>>();
            
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    using (var command = new SqlCommand("SELECT id, name FROM status ORDER BY name", connection))
                    {
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                statuses.Add(new KeyValuePair<int, string>(
                                    reader.GetInt32("id"), 
                                    reader.GetString("name")));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving statuses: {ex.Message}", "Database Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return statuses;
        }

        public List<KeyValuePair<int, string>> GetDepartments()
        {
            var departments = new List<KeyValuePair<int, string>>();
            
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    using (var command = new SqlCommand("SELECT id, name FROM deps ORDER BY name", connection))
                    {
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                departments.Add(new KeyValuePair<int, string>(
                                    reader.GetInt32("id"), 
                                    reader.GetString("name")));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving departments: {ex.Message}", "Database Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return departments;
        }

        public List<KeyValuePair<int, string>> GetPosts()
        {
            var posts = new List<KeyValuePair<int, string>>();
            
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    using (var command = new SqlCommand("SELECT id, name FROM posts ORDER BY name", connection))
                    {
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                posts.Add(new KeyValuePair<int, string>(
                                    reader.GetInt32("id"), 
                                    reader.GetString("name")));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving posts: {ex.Message}", "Database Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return posts;
        }
    }
}
