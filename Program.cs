using System;
using System.Data.Common;
using System.Diagnostics;
using System.Threading.Tasks;


namespace FactoryProvider
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            string providerName;
            string connectionString;

            while (true)
            {
                Console.WriteLine("\nРабота с базой 'Овощи и Фрукты'");
                Console.WriteLine("1. SQL Server");
                Console.WriteLine("2. SQLite");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите СУБД: ");

                string dbChoice = Console.ReadLine();

                if (dbChoice == "0") break;

                if (dbChoice == "1")
                {
                    providerName = "System.Data.SqlClient";
                    connectionString = @"Server=ARSEN;Database=VegetablesFruits;Trusted_Connection=True;TrustServerCertificate=True;";
                }
                else if (dbChoice == "2")
                {
                    providerName = "System.Data.SQLite";
                    connectionString = "Data Source=VegetablesFruits.db;";
                }
                else
                {
                    Console.WriteLine("Неверный выбор.");
                    continue;
                }

                try
                {
                    DbProviderFactory factory = DbProviderFactories.GetFactory(providerName);

                    using (DbConnection connection = factory.CreateConnection())
                    {
                        connection.ConnectionString = connectionString;
                        await connection.OpenAsync();
                        Console.WriteLine($"\nУспешно подключено к {providerName}");

                        await ShowProductsAsync(connection);

                        Console.Write("\nВведите ID продукта для обновления имени: ");
                        if (int.TryParse(Console.ReadLine(), out int updateId))
                        {
                            Console.Write("Введите новое название: ");
                            string newName = Console.ReadLine();
                            await UpdateProductAsync(connection, updateId, newName);
                        }
                        Console.Write("\nВведите ID продукта для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int deleteId))
                        {
                            await DeleteProductAsync(connection, deleteId);
                        }

                        await ShowProductsAsync(connection);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        static async Task ShowProductsAsync(DbConnection connection)
        {
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT * FROM VegFruTable";
                Stopwatch sw = Stopwatch.StartNew();

                using (DbDataReader reader = await command.ExecuteReaderAsync())
                {
                    Console.WriteLine("\nСписок товаров");
                    while (await reader.ReadAsync())
                    {
                        Console.WriteLine($"ID: {reader["ID"]}\t Название: {reader["Name"]}\t Тип: {reader["Type"]}\t Калории: {reader["Calories"]}");
                    }
                }
                sw.Stop();
                Console.WriteLine($"Время выполнения запроса: {sw.Elapsed.TotalSeconds:F4} сек");
            }
        }

        static async Task UpdateProductAsync(DbConnection connection, int id, string newName)
        {
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText = "UPDATE VegFruTable SET Name = @name WHERE ID = @id";

                var pName = command.CreateParameter();
                pName.ParameterName = "@name";
                pName.Value = newName;
                command.Parameters.Add(pName);

                var pId = command.CreateParameter();
                pId.ParameterName = "@id";
                pId.Value = id;
                command.Parameters.Add(pId);

                int rows = await command.ExecuteNonQueryAsync();
                Console.WriteLine($"Результат: обновлено строк - {rows}");
            }
        }

        static async Task DeleteProductAsync(DbConnection connection, int id)
        {
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText = "DELETE FROM VegFruTable WHERE ID = @id";

                var pId = command.CreateParameter();
                pId.ParameterName = "@id";
                pId.Value = id;
                command.Parameters.Add(pId);

                int rows = await command.ExecuteNonQueryAsync();
                Console.WriteLine($"Результат: удалено строк - {rows}");
            }
        }
    }
}
