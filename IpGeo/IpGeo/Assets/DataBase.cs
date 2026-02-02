using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

public static class DatabaseHandler
{
    private static string connectionString = "Data Source=DESKTOP-P6LUSS3;Initial Catalog=IpGeo;Integrated Security=True";

    public static void ClearTable(string tableName)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            using (SqlCommand truncateCommand = new SqlCommand($"TRUNCATE TABLE {tableName};", connection))
            {
                truncateCommand.ExecuteNonQuery();
            }

            //using (SqlCommand reseedCommand = new SqlCommand($"DBCC CHECKIDENT ('{tableName}', RESEED, 0);", connection))
            //{
            //    reseedCommand.ExecuteNonQuery();
            //}
            connection.Close();
        }
    }

    public static async Task<DataTable> LoadDataAsync(string tableName)
    {
        try
        {
            return await Task.Run(() =>
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Get information about columns in the selected table
                    string columnQuery = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{tableName}'";
                    SqlDataAdapter columnAdapter = new SqlDataAdapter(columnQuery, connection);
                    DataTable columnTable = new DataTable();
                    columnAdapter.Fill(columnTable);

                    // Form the query based on table columns
                    string columns = string.Join(", ", columnTable.AsEnumerable().Select(row => row.Field<string>("COLUMN_NAME")));
                    string query = $"SELECT {columns} FROM {tableName}";

                    // Load data into a DataTable and update the DataGridView data source
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    connection.Close();

                    return dataTable;
                }
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error database: " + ex.Message);
            return null;
        }
    }

    public static  DataTable LoadData(string tableName)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Получаем информацию о столбцах выбранной таблицы
                string columnQuery = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{tableName}'";
                SqlDataAdapter columnAdapter = new SqlDataAdapter(columnQuery, connection);
                DataTable columnTable = new DataTable();
                columnAdapter.Fill(columnTable);

                // Формируем запрос на основе столбцов таблицы
                string columns = string.Join(", ", columnTable.AsEnumerable().Select(row => row.Field<string>("COLUMN_NAME")));
                string query = $"SELECT {columns} FROM {tableName}";

                // Загружаем данные в DataTable и обновляем источник данных DataGridView
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                connection.Close();

                return dataTable;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error database: " + ex.Message); return null;
        }
    }


    private static string GetColumnExpression(DataRow row)
    {
        string columnName = row.Field<string>("COLUMN_NAME");

        // Check if the column name includes "*Match"
        if (columnName.EndsWith("Match"))
        {
            // Treat it as a flag
            return $"CASE WHEN {columnName} = 1 THEN 1 ELSE 0 END AS {columnName}";
        }
        else
        {
            // Use the column name as is
            return columnName;
        }
    }


    public static void StatusChange(string tableName, string status)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string updateQuery = $@"
    UPDATE History SET status = '{status}'
    WHERE time = (
        SELECT TOP 1 time FROM History 
        WHERE status = 'started' AND tableName = @TableName
        ORDER BY time DESC
    )";



            using (SqlCommand command = new SqlCommand(updateQuery, connection))
            {
                command.Parameters.AddWithValue("@TableName", tableName);
                command.ExecuteNonQuery();

            }
        }
    }

    public static List<Record> GetAllRecords()
    {
        List<Record> records = new List<Record>();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string query = "SELECT * FROM History WHERE status = 'started' ORDER BY time DESC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Record record = new Record
                    {
                        tableName = reader["tableName"].ToString(),
                        lastValue = reader["lastValue"].ToString(),
                        status = reader["status"].ToString(),
                        time = Convert.ToInt32(reader["time"]) // Assuming time is an int in the database
                    };

                    records.Add(record);
                }

                reader.Close();
            }

            connection.Close();
        }

        return records;
    }

    public static Record GetLastRecord()
    {
        Record lastRecord = null;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string query = $"SELECT TOP 1 * FROM History WHERE status = 'started' ORDER BY time DESC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    lastRecord = new Record
                    {
                        tableName = reader["tableName"].ToString(),
                        lastValue = reader["lastValue"].ToString(),
                        status = reader["status"].ToString(),
                        time = Convert.ToInt32(reader["time"]) // Assuming time is an int in the database
                    };
                }

                reader.Close();
            }

            connection.Close();
        }

        return lastRecord;
    }

    public static void InsertNewRecord(string tableName)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            DateTime currentDate = DateTime.Now;
            int unixTimestamp = (int)(currentDate.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;


            // SQL query to insert a new row
            string insertQuery = $"INSERT INTO History (tableName, time, lastValue, status) " +
                                 $"VALUES (@TableName, @Time, @LastValue, @Status)";

            using (SqlCommand command = new SqlCommand(insertQuery, connection))
            {
                // Parameters
                command.Parameters.AddWithValue("@TableName", tableName);
                command.Parameters.AddWithValue("@Time", unixTimestamp);
                command.Parameters.AddWithValue("@LastValue", DBNull.Value); // Assuming lastValue is NULL
                command.Parameters.AddWithValue("@Status", "started"); // Assuming false for isFinished

                // Execute the query
                command.ExecuteNonQuery();
            }
        }
    }

    public static void UpdateRecord(string tableName, string newValue)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string updateQuery = $@"
    UPDATE History SET lastValue = '{newValue}'
    WHERE time = (
        SELECT TOP 1 time FROM History 
        WHERE status = 'started' AND tableName = '{tableName}'
        ORDER BY time DESC
    )";



            using (SqlCommand command = new SqlCommand(updateQuery, connection))
            {
                //command.Parameters.Add("@NewValue", SqlDbType.NVarChar, 256).Value = newValue;
                //command.Parameters.Add("@TableName", SqlDbType.NVarChar, 64).Value = tableName;
                command.ExecuteNonQuery();

            }

            connection.Close();
        }
    }

    public static void FinishRecord(string tableName)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string updateQuery = $@"
    UPDATE History SET status = @Status
    WHERE time = (
        SELECT TOP 1 time FROM History 
        WHERE status = 'started' AND tableName = @TableName
        ORDER BY time DESC
    )
";



            using (SqlCommand command = new SqlCommand(updateQuery, connection))
            {
                command.Parameters.AddWithValue("@TableName", tableName);
                command.Parameters.AddWithValue("@Status", "finished");
                command.ExecuteNonQuery();

                MessageBox.Show("Операція пройшла успішно!", "Успіх!", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
    }

    public static void UpsertData<T>(string tableName, T newData, string primaryKey)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            var properties = typeof(T).GetProperties();
            string updateColumns = string.Join(", ", properties.Select(p => $"{p.Name} = @{p.Name}"));
            string insertColumns = string.Join(", ", properties.Select(p => p.Name));
            string values = string.Join(", ", properties.Select(p => $"@{p.Name}"));

            string mergeQuery = $@"
            MERGE INTO {tableName} AS target
            USING (VALUES ({values})) AS source ({insertColumns})
            ON target.{primaryKey} = source.{primaryKey}
            WHEN MATCHED THEN
                UPDATE SET {updateColumns}
            WHEN NOT MATCHED THEN
                INSERT ({insertColumns}) VALUES ({values});
        ";

            using (SqlCommand command = new SqlCommand(mergeQuery, connection))
            {
                foreach (var property in properties)
                {
                    var value = property.GetValue(newData);
                    command.Parameters.AddWithValue($"@{property.Name}", value ?? DBNull.Value);
                }

                command.ExecuteNonQuery();

                //MessageBox.Show("updated" + mergeQuery);
            }
        }
    }



    public static void InsertData<T>(string tableName, T data)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            var properties = typeof(T).GetProperties();
            string columns = string.Join(", ", properties.Select(p => p.Name));
            string values = string.Join(", ", properties.Select(p =>
            {
                var value = p.GetValue(data);
                if (value != null)
                {
                    if (value.GetType() == typeof(float))
                    {
                        return ((float)value).ToString(CultureInfo.InvariantCulture);
                    }
                    else if (value.GetType() == typeof(int))
                    {
                        return value.ToString();
                    }
                    else if (value.GetType() == typeof(string))
                    {
                        if (value.ToString().Contains("'")) value = value.ToString().Replace("'", "''");
                        return $"'{value}'";
                    }
                    // Add more type checks if needed
                    else
                    {
                        return value.ToString(); // Handle other types as needed
                    }
                }
                else
                {
                    return "NULL";
                }
            }));


            string query = $"INSERT INTO {tableName} ({columns}) VALUES ({values})";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.ExecuteNonQuery();
                //MessageBox.Show($"Data inserted successfully into {tableName}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
    }

    public static List<T> ReadData<T>(string tableName)
    {
        List<T> result = new List<T>();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            var columns = GetColumnNames(connection, tableName);
            if (columns == null)
            {
                MessageBox.Show($"Table {tableName} does not exist or has no columns.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return result;
            }

            string query = $"SELECT * FROM {tableName}";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        T data = CreateInstance<T>(columns, reader);
                        result.Add(data);
                    }
                }
            }
        }

        if (result.Count == 0)
        {
            File.AppendAllText("D:\\C#\\2022\\IpGeo\\err.txt", "Cannot read the table + \n");
        }

        return result;
    }

    public static List<string> ReadData(string tableName, string columnName)
    {
        List<string> result = new List<string>();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            // Check if the table exists and has columns
            var columns = GetColumnNames(connection, tableName);
            if (columns == null)
            {
                MessageBox.Show($"Table {tableName} does not exist or has no columns.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return result;
            }

            // Check if the specified column exists in the table
            if (!columns.Contains(columnName))
            {
                MessageBox.Show($"Column {columnName} does not exist in table {tableName}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return result;
            }

            string query = $"SELECT {columnName} FROM {tableName}";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string value = reader[columnName].ToString();
                        result.Add(value);
                    }
                }
            }
        }

        return result;
    }



    private static T CreateInstance<T>(List<string> columns, SqlDataReader reader)
    {
        T data = Activator.CreateInstance<T>();

        foreach (var column in columns)
        {
            var property = typeof(T).GetProperty(column, BindingFlags.Public | BindingFlags.Instance);
            if (property != null && reader[column] != DBNull.Value)
            {
                // Check if the property type is nullable and the column type is not
                if (property.PropertyType.IsGenericType && property.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    // Handle nullable types
                    Type underlyingType = Nullable.GetUnderlyingType(property.PropertyType);
                    object value = Convert.ChangeType(reader[column], underlyingType);
                    property.SetValue(data, value);
                }
                else
                {
                    // Non-nullable types
                    object value = Convert.ChangeType(reader[column], property.PropertyType);
                    property.SetValue(data, value);
                }
            }
        }

        return data;
    }

    private static List<string> GetColumnNames(SqlConnection connection, string tableName)
    {
        try
        {
            //connection.Open();

            using (SqlCommand command = new SqlCommand($"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = N'{tableName}'", connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    List<string> columns = new List<string>();
                    while (reader.Read())
                    {
                        columns.Add(reader["COLUMN_NAME"].ToString());
                    }
                    return columns;
                }
            }
        }
        catch (Exception ex)
        {
            //MessageBox.Show($"Error getting column names: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return null;
        }
        finally
        {
            //connection.Close();
        }
    }

}
