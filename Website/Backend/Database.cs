using Npgsql;
using System.Net;
using Webserver.Services;

namespace Webserver.Backend
{
    public class Database
    {
        Configuration C = new Configuration();
        string connectionString = "";

        public async Task ExecuteCommand(string Command, string?[] variables, string?[] values)
        {
            connectionString = C.ReadConfigValue("Database:ConnectionString");
            await using var dataSource = NpgsqlDataSource.Create(connectionString);
            await using var connection = await dataSource.OpenConnectionAsync();
            await using var command = new NpgsqlCommand(Command, connection);
            if (variables != null && values != null)
            {
                for (int i = 0; i < variables.Length; i++)
                {
                    object v = values[i];
                    if (v is string sv && int.TryParse(sv, out int iv)) v = iv;
                    command.Parameters.AddWithValue(variables[i], v);
                }
            }
            try
            {
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        public async Task ExecuteCommandWithJson(string Command, string?[] variables, string?[] values, string json, string jsonvariable)
        {
            connectionString = C.ReadConfigValue("Database:ConnectionString");
            await using var dataSource = NpgsqlDataSource.Create(connectionString);
            await using var connection = await dataSource.OpenConnectionAsync();
            await using var command = new NpgsqlCommand(Command, connection);
            if (variables != null && values != null)
            {
                for (int i = 0; i < variables.Length; i++)
                {
                    object v = values[i];
                    if (v is string sv && int.TryParse(sv, out int iv)) v = iv;
                    command.Parameters.AddWithValue(variables[i], v);
                    object jv = json;
                    if (jv is string sj && int.TryParse(sj, out int ij)) jv = ij;
                    command.Parameters.AddWithValue(jsonvariable, jv);
                }
            }
            try
            {
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }


        public async Task<string> ExecuteCommandWithReturn(string Command, string[] variables, string[] values)
        {
            connectionString = C.ReadConfigValue("Database:ConnectionString");
            await using var dataSource = NpgsqlDataSource.Create(connectionString);
            await using var connection = await dataSource.OpenConnectionAsync();
            await using var command = new NpgsqlCommand(Command, connection);


            if (variables != null && values != null)
            {
                for (int i = 0; i < variables.Length; i++)
                {
                    object v = values[i];
                    if (v is string sv && int.TryParse(sv, out int iv)) v = iv;
                    command.Parameters.AddWithValue(variables[i], v);
                }
            }
            try
            {
                await using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var val = reader.GetValue(0);
                    if (val is Array arr)
                        return string.Join(",", arr.Cast<object>());
                    return val.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return "";
        }

        public async Task<int> ExecuteCommandWithIntReturn(string Command, string?[] variables, string?[] values)
        {
            connectionString = C.ReadConfigValue("Database:ConnectionString");
            await using var dataSource = NpgsqlDataSource.Create(connectionString);
            await using var connection = await dataSource.OpenConnectionAsync();
            await using var command = new NpgsqlCommand(Command, connection);
            if (variables != null && values != null)
            {
                for (int i = 0; i < variables.Length; i++)
                {
                    object v = values[i];
                    if (v is string sv && int.TryParse(sv, out int iv)) v = iv;
                    command.Parameters.AddWithValue(variables[i], v);
                }
            }
            try
            {
                await using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return reader.GetInt32(0);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return 0;
        }
    }
}
