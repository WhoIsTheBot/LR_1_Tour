using System;
using System.Data;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=TourAgencyDB;Integrated Security=True;";

        try
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT 
                        b.BookingID,
                        c.LastName + ' ' + c.FirstName AS Client,
                        t.TourName,
                        b.BookingDate,
                        b.Duration,
                        b.Quantity,
                        b.Discount,
                        t.Price,
                        (t.Price * b.Quantity) * (1 - b.Discount / 100.0) AS TotalPrice
                    FROM Bookings b
                    JOIN Clients c ON b.ClientID = c.ClientID
                    JOIN Tours t ON b.TourID = t.TourID;
                ";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"BookingID: {reader["BookingID"]}, Client: {reader["Client"]}, Tour: {reader["TourName"]}, Date: {reader["BookingDate"]}, Duration: {reader["Duration"]}, Quantity: {reader["Quantity"]}, Discount: {reader["Discount"]}%, Total: {reader["TotalPrice"]}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка при роботі з базою даних:");
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }
}
