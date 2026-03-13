using PR5_MahotkinStepan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using HashPassword;

namespace PR5_MahotkinStepan
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Регистрация пользователя и клиента";


            Console.Write("Введите логин: ");
            string login = Console.ReadLine();
            Console.Write("Введите пароль: ");
            string password = Console.ReadLine();


            Console.Write("Введите имя: ");
            string name = Console.ReadLine();
            Console.Write("Введите фамилию: ");
            string surname = Console.ReadLine();


            string passwordHash = Class1.ComputeSha256Hash(password);


            Users newUser = new Users()
            {
                Login = login,
                Password = passwordHash
            };


            Client newClient = new Client()
            {
                Name = name,
                Surname = surname

            };


            helper dbHelper = new helper();
            try
            {
                dbHelper.RegisterUserAndClient(newUser, newClient);
                Console.WriteLine("\nРегистрация успешно завершена!");
                Console.WriteLine($"Пользователь и клиент добавлены. Хэш пароля: {passwordHash}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка при сохранении: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для завершения...");
            Console.ReadKey();
        }
    }
}
