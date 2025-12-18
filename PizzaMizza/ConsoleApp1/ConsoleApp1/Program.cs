using System.Collections.Generic;
using System.Data;
using Azure.Core.Pipeline;
using Microsoft.Data.SqlClient;

namespace ConsoleApp1
{
    public class Program
    {
        static void Main(string[] args)
        {
            using SqlConnection connection = new SqlConnection("Server=DESKTOP-SON5KLA\\SQLEXPRESS;Database=PizzaMizza;Trusted_connection=true;TrustServerCertificate=true;");

            connection.Open();

        restart:

            Console.WriteLine("--- PizzaMizza Menu ---");
            Console.WriteLine("1. Pizza elave ele");
            Console.WriteLine("2. Pizza sil");
            Console.WriteLine("3. Pizza update ele");
            Console.WriteLine("4. Get all Pizzas");
            Console.WriteLine("5. Get Pizza info by Id");
            Console.WriteLine("0. Cixis");
            Console.Write("Zehmet olmasa seciminizi edin: ");
            string? secim = Console.ReadLine();
            Console.Clear();

            switch (secim)
            {
                case "1":
                nameInput:
                    Console.Write("Yaratmaq istediyiniz Pizzanin adini daxil edin: ");
                    string? name = Console.ReadLine();
                    
                    if (name == null || name.Length < 3)
                    {
                        Console.WriteLine("Pizza adi en azi 3 simvoldan ibaret olmalidir!");
                        goto nameInput;
                    }

                priceInput:
                    Console.Write("Yaratmaq istediyiniz Pizzanin qiymetini daxil edin: ");
                    string? priceInput = Console.ReadLine();
                    var isParsedPrice = decimal.TryParse(priceInput, out decimal price);

                    if (!isParsedPrice || price < 0)
                    {
                        Console.WriteLine("Zehmet olmasa duzgun qiymet daxil edin!");
                        goto priceInput;
                    }

                inqredientInput:
                    Console.Write("Yaratmaq istediyiniz Pizzanin inqredient sayini daxil edin: ");
                    string? ingredientCountInput = Console.ReadLine();
                    var isParsedIngredientCount = int.TryParse(ingredientCountInput, out int ingredientCount);
                    
                    if (!isParsedIngredientCount || ingredientCount < 0)
                    {
                        Console.WriteLine("Zehmet olmasa duzgun inqredient sayi daxil edin!");
                        goto inqredientInput;
                    }

                    SqlCommand insertCommand = new($"insert into Products values('{name}', {price}, {ingredientCount})", connection);

                    var insertResult = insertCommand.ExecuteNonQuery();

                    if (insertResult > 0)
                    {
                        Console.WriteLine("Pizza ugurla elave olundu!");
                    }
                    else
                    {
                        Console.WriteLine("Pizza elave edilmesi zamani database de sehv bas verdi!");
                    }
                    break;
                case "2":
                    GetAllInfo(connection);

                    Console.Write("Silmek istediyiniz Pizzanin Id sini daxil edin: ");
                    string? deleteIdInput = Console.ReadLine();
                    var isParsedDeleteId = int.TryParse(deleteIdInput, out int deleteId);

                    if (!isParsedDeleteId || deleteId < 0)
                    {
                        Console.WriteLine("Zehmet olmasa duzgun Id daxil edin!");
                        goto case "2";
                    }
                    else
                    {
                        SqlCommand deleteCommand = new($"delete from Products where Id = {deleteId}", connection);
                        var deleteResult = deleteCommand.ExecuteNonQuery();
                        if (deleteResult > 0)
                        {
                            Console.WriteLine("Pizza ugurla silindi!");
                        }
                        else
                        {
                            Console.WriteLine("Pizza silinmesi zamani database de sehv bas verdi veya bele Id'li Pizza tapilmadi!");
                            goto case "2";
                        }
                    }
                    break;
                case "3":
                    GetAllInfo(connection);

                    Console.Write("deyismek istediyiniz Pizzanin Id sini daxil edin: ");
                    string? updateIdInput = Console.ReadLine();
                    var isParsedUpdateId = int.TryParse(updateIdInput, out int updateId);

                    if (!isParsedUpdateId || updateId < 0) 
                    {
                        Console.WriteLine("Zehmet olmasa duzgun id daxil edin!");
                        goto case "3";
                    }
                    else 
                    {
                    upNameInput:
                        Console.WriteLine("Deyismek istediyiniz Pizzanin yeni adini daxil edin");
                        string? updateName = Console.ReadLine();

                        if (updateName == null || updateName.Length < 3)
                        {
                            Console.WriteLine("Pizza adi en azi 3 simvoldan ibaret olmalidir!");
                            goto upNameInput;
                        }

                    upPriceInput:
                        Console.WriteLine("Deyismek istediyiniz Pizzanin yeni qiymetini daxil edin");
                        string? updatePrice = Console.ReadLine();

                        var isParsedUpdatePrice = decimal.TryParse(updatePrice, out decimal updPrice);
                        if (!isParsedUpdatePrice || updPrice < 0)
                        {
                            Console.WriteLine("Zehmet olmasa duzgun qiymet daxil edin!");
                            goto upPriceInput;
                        }

                    upIngredientCountInput:
                        Console.WriteLine("Deyismek istediyiniz Pizzanin yeni inqredient sayini daxil edin");
                        string? updateIngredientCount = Console.ReadLine();

                        var isParsedUpdateIngredientCount = int.TryParse(updateIngredientCount, out int updIngredientCount);
                        if (!isParsedUpdateIngredientCount || updIngredientCount < 0)
                        {
                            Console.WriteLine("Zehmet olmasa duzgun inqredient sayi daxil edin!");
                            goto upIngredientCountInput;
                        }

                        SqlCommand updateCommand = new($"Update Products set PizzaName = '{updateName}', Price = {updPrice}, IngredientCount = {updIngredientCount} where Id = {updateId}", connection);
                        var updateResult = updateCommand.ExecuteNonQuery();
                        if (updateResult <= 0)
                        {
                            Console.WriteLine("Pizza deyisilmesi zamani database de sehv bas verdi veya bele Id'li Pizza tapilmadi!");
                            goto case "3";
                        }
                        else
                        {
                            Console.WriteLine("Pizza ugurla deyisildi!");
                        }
                    }
                    break;
                case "4":
                    GetAllInfo(connection);
                    break;
                case "5":
                    Console.WriteLine("Melumatlarina baxmaq istediyiniz Pizzanin id'ni daxil edin: ");
                    string? infoIdInput = Console.ReadLine();
                    var isParsedInfoId = int.TryParse(infoIdInput, out int infoId);
                    if (!isParsedInfoId || infoId < 0)
                    {
                        Console.WriteLine("Zehmet olmasa duzgun Id daxil edin!");
                        goto case "5";
                    }
                    else
                    {
                        SqlCommand infoCommand = new($"select * from Products where Id = {infoId}", connection);
                        SqlDataAdapter adapter = new SqlDataAdapter(infoCommand);
                        DataSet ds = new();
                        adapter.Fill(ds);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            DataRow row = ds.Tables[0].Rows[0];
                            Console.WriteLine($"Id: {row["Id"]} - Pizza Name: {row["PizzaName"]} - Price: {row["Price"]} - Ingredient Count: {row["IngredientCount"]}");
                        }
                        else
                        {
                            Console.WriteLine("Bele Id'li Pizza tapilmadi!");
                            goto case "5";
                        }
                    }
                    break;
                case "0":
                    Console.WriteLine("Proqram dayandirildi, bizi secdiyiniz ucun tesekkur edirik!");
                    return;
                default:
                    Console.WriteLine("Invalid data daxil etdiniz! Zehmet olmasa duzgun data daxil edin.");
                    break;
            }

            Console.WriteLine();

            goto restart;

        }

        private static void GetAllInfo(SqlConnection connection)
        {
            SqlCommand command = new SqlCommand("SELECT * FROM Products", connection);

            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataSet ds = new();
            adapter.Fill(ds);

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                Console.WriteLine($"{row["Id"]} - {row["PizzaName"]} - {row["Price"]} - {row["IngredientCount"]}");
            }
        }
    }
}
