using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MySql.Data.MySqlClient;

namespace CarsImporter
{
    public class Car
    {
        public string firm { get; set; }
        public string model { get; set; }
        public int year { get; set; }
        public int power { get; set; }
        public string color { get; set; }
        public decimal price { get; set; }
    }

    public class CarsRoot
    {
        public List<Car> cars { get; set; }
    }

    class Program
    {
        static void Main()
        {
            string jsonPath = "cars.json";
            string connectionString = "Server=localhost;Database=carsdb;User ID=root;Password=ufdyjtl;";

            // читаем JSON
            string json = File.ReadAllText(jsonPath);
            CarsRoot data = JsonSerializer.Deserialize<CarsRoot>(json);

            if (data?.cars == null)
            {
                Console.WriteLine("Нет данных для импорта.");
                return;
            }

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                foreach (var car in data.cars)
                {
                    string query = @"INSERT INTO cars (firm, model, year, power, color, price)
                                     VALUES (@firm, @model, @year, @power, @color, @price)";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@firm", car.firm);
                        cmd.Parameters.AddWithValue("@model", car.model);
                        cmd.Parameters.AddWithValue("@year", car.year);
                        cmd.Parameters.AddWithValue("@power", car.power);
                        cmd.Parameters.AddWithValue("@color", car.color);
                        cmd.Parameters.AddWithValue("@price", car.price);

                        cmd.ExecuteNonQuery();
                    }
                }
            }

            Console.WriteLine("Импорт завершён успешно!");
        }
    }
}
