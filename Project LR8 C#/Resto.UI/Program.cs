using System;
using System.Linq;
using Resto.Core.Entities;
using Resto.Core.Enums;
using Resto.Core.Exceptions;

namespace Resto.UI
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var restaurant = BuildDemoRestaurant();
            var isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                PrintMenu(restaurant.Name);
                var command = ReadRequiredString("Оберіть дію");

                try
                {
                    isRunning = ExecuteCommand(restaurant, command);
                }
                catch (Exception ex) when (ex is RestaurantDomainException || ex is FormatException)
                {
                    WriteError(ex.Message);
                }

                if (isRunning)
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в головне меню...");
                    Console.ReadKey(true);
                }
            }
        }

        private static bool ExecuteCommand(Restaurant rest, string command) => command switch
        {
            "1" => ActionWrapper(() => ShowIngredients(rest)),
            "2" => ActionWrapper(() => AddIngredient(rest)),
            "3" => ActionWrapper(() => UpdateIngredient(rest)),
            "4" => ActionWrapper(() => RemoveIngredient(rest)),
            "5" => ActionWrapper(() => ShowDishes(rest)),
            "6" => ActionWrapper(() => ShowDishDetails(rest)),
            "7" => ActionWrapper(() => AddDish(rest)),
            "8" => ActionWrapper(() => UpdateDish(rest)),
            "9" => ActionWrapper(() => AddIngredientToDish(rest)),
            "10" => ActionWrapper(() => RemoveIngredientFromDish(rest)),
            "11" => ActionWrapper(() => RemoveDish(rest)),
            "12" => ActionWrapper(() => ShowOrders(rest)),
            "13" => ActionWrapper(() => ShowOrderDetails(rest)),
            "14" => ActionWrapper(() => AddOrder(rest)),
            "15" => ActionWrapper(() => AddDishToOrder(rest)),
            "16" => ActionWrapper(() => UpdateOrderTable(rest)),
            "17" => ActionWrapper(() => RemoveOrder(rest)),
            "18" => ActionWrapper(() => SearchIngredients(rest)),
            "19" => ActionWrapper(() => SearchOrders(rest)),
            "0" => false,
            _ => ActionWrapper(() => WriteError("Невідома команда. Спробуйте ще раз."))
        };

        private static bool ActionWrapper(Action action) { action(); return true; }

        private static Restaurant BuildDemoRestaurant()
        {
            var r = new Restaurant("Інформаційна система: ресторан");
            r.AddIngredient("Томати"); r.AddIngredient("Моцарела"); r.AddIngredient("Курка"); r.AddIngredient("Тісто");

            var ingList = r.GetIngredients().ToArray();
            var dish1 = new Dish("Піца Маргарита", 180.00m, 12);
            var dish2 = new Dish("Курячий Бульйон", 120.00m, 20);

            r.AddDish(dish1); r.AddDish(dish2);
            r.AddIngredientToDish(dish1.Id, ingList[0].Id); r.AddIngredientToDish(dish1.Id, ingList[1].Id); r.AddIngredientToDish(dish1.Id, ingList[3].Id);

            var demoOrder = new Order(5);
            r.AddOrder(demoOrder);
            demoOrder.Items.Add(new OrderItem(dish1, 2));
            return r;
        }

        private static void InlineShowIngredients(Restaurant r)
        {
            Console.WriteLine("\n--- ДОСТУПНІ ІНГРЕДІЄНТИ ---");
            Console.WriteLine($"{"КОД (ID)",-38} | {"НАЗВА"}");
            Console.WriteLine(new string('-', 55));
            foreach (var i in r.GetIngredients())
                Console.WriteLine($"{i.Id,-38} | {i.Name}");
            Console.WriteLine(new string('-', 55));
            Console.Out.Flush(); // Примусово виштовхуємо текст в консоль
        }

        private static void InlineShowDishes(Restaurant r)
        {
            Console.WriteLine("\n--- ДОСТУПНІ СТРАВИ ---");
            Console.WriteLine($"{"КОД (ID)",-38} | {"НАЗВА СТРАВИ",-20} | {"ЦІНА"}");
            Console.WriteLine(new string('-', 70));
            foreach (var d in r.GetDishes())
                Console.WriteLine($"{d.Id,-38} | {d.Name,-20} | {d.Price} грн");
            Console.WriteLine(new string('-', 70));
            Console.Out.Flush();
        }

        private static void InlineShowOrders(Restaurant r)
        {
            Console.WriteLine("\n--- АКТИВНІ ЗАМОВЛЕННЯ ---");
            Console.WriteLine($"{"КОД ЗАМОВЛЕННЯ (ID)",-38} | {"СТОЛИК",-10} | {"СУМА"}");
            Console.WriteLine(new string('-', 65));
            foreach (var o in r.GetOrders())
                Console.WriteLine($"{o.Id,-38} | Столик №{o.TableNumber,-3} | {o.TotalCost} грн");
            Console.WriteLine(new string('-', 65));
            Console.Out.Flush();
        }

        private static void ShowIngredients(Restaurant r)
        {
            PrintHeader("СПИСОК ВСІХ ІНГРЕДІЄНТІВ");
            Console.WriteLine($"{"КОД (ID)",-38} | {"НАЗВА ІНГРЕДІЄНТА"}");
            Console.WriteLine(new string('-', 60));
            foreach (var i in r.GetIngredients())
                Console.WriteLine($"{i.Id,-38} | {i.Name}");
        }

        private static void AddIngredient(Restaurant r) => r.AddIngredient(ReadRequiredString("\nВведіть назву нового інгредієнта"));

        private static void UpdateIngredient(Restaurant r)
        {
            InlineShowIngredients(r);
            var id = ReadGuid("Введіть ID інгредієнта для редагування");
            var name = ReadRequiredString("Введіть нову назву");
            r.UpdateIngredient(id, name);
            Console.WriteLine("\nІнгредієнт успішно оновлено!");
        }

        private static void RemoveIngredient(Restaurant r)
        {
            InlineShowIngredients(r);
            r.RemoveIngredient(ReadGuid("Введіть ID інгредієнта для видалення"));
            Console.WriteLine("\nІнгредієнт успішно видалено!");
        }

        private static void ShowDishes(Restaurant r)
        {
            PrintHeader("СОРТУВАННЯ МЕНЮ");
            Console.WriteLine("1 - Сортувати за назвою\n2 - Сортувати за ціною\n3 - Сортувати за часом приготування\n[Натисніть Enter для виведення без сортування]");
            string selection = ReadOptionalString("Оберіть варіант сортування");

            DishSortField? sort = selection switch { "1" => DishSortField.Name, "2" => DishSortField.Price, "3" => DishSortField.CookingTime, _ => null };

            PrintHeader("МЕНЮ РЕСТОРАНУ");
            Console.WriteLine($"{"КОД (ID)",-38} | {"НАЗВА СТРАВИ",-20} | {"ЦІНА",-10} | {"ЧАС ПРИГОТУВАННЯ"}");
            Console.WriteLine(new string('-', 85));
            foreach (var d in r.GetDishes(sort))
                Console.WriteLine($"{d.Id,-38} | {d.Name,-20} | {d.Price,-6} грн | {d.CookingTimeMinutes} хв");
        }

        private static void ShowDishDetails(Restaurant r)
        {
            InlineShowDishes(r);
            var d = r.GetDish(ReadGuid("Введіть ID страви для перегляду деталей"));
            PrintHeader($"ДЕТАЛІ СТРАВИ: {d.Name.ToUpper()}");
            Console.WriteLine($"Вартість: {d.Price} грн");
            Console.WriteLine($"Час приготування: {d.CookingTimeMinutes} хв");
            Console.WriteLine($"Складники: {(d.Ingredients.Any() ? string.Join(", ", d.Ingredients.Select(i => i.Name)) : "інгредієнти не додано")}");
        }

        private static void AddDish(Restaurant r) => r.AddDish(new Dish(ReadRequiredString("\nНазва страви"), ReadDecimal("Ціна (грн)"), ReadInt("Час приготування (хв)")));

        private static void UpdateDish(Restaurant r)
        {
            InlineShowDishes(r);
            r.UpdateDish(ReadGuid("ID страви"), ReadRequiredString("Нова назва"), ReadDecimal("Нова ціна"), ReadInt("Новий час приготування"));
            Console.WriteLine("\nСтрава успішно оновлена!");
        }

        private static void AddIngredientToDish(Restaurant r)
        {
            InlineShowDishes(r);
            var dishId = ReadGuid("Введіть ID страви");
            InlineShowIngredients(r);
            var ingredientId = ReadGuid("Введіть ID інгредієнта");
            r.AddIngredientToDish(dishId, ingredientId);
            Console.WriteLine("\nІнгредієнт успішно додано до страви!");
        }

        private static void RemoveIngredientFromDish(Restaurant r)
        {
            InlineShowDishes(r);
            var dishId = ReadGuid("Введіть ID страви");

            var d = r.GetDish(dishId);
            Console.WriteLine($"\nСТРАВА: {d.Name}");
            Console.WriteLine("СКЛАДНИКИ ЦІЄЇ СТРАВИ:");
            foreach (var i in d.Ingredients) Console.WriteLine($"{i.Id} | {i.Name}");

            var ingredientId = ReadGuid("\nВведіть ID інгредієнта для видалення зі страви");
            r.RemoveIngredientFromDish(dishId, ingredientId);
            Console.WriteLine("\nІнгредієнт успішно видалено зі страви!");
        }

        private static void RemoveDish(Restaurant r)
        {
            InlineShowDishes(r);
            r.RemoveDish(ReadGuid("ID страви для видалення"));
            Console.WriteLine("\nСтрава успішно видалена з меню!");
        }

        private static void ShowOrders(Restaurant r)
        {
            PrintHeader("АКТИВНІ ЗАМОВЛЕННЯ");
            Console.WriteLine($"{"КОД ЗАМОВЛЕННЯ (ID)",-38} | {"СТОЛИК",-10} | {"ЗАГАЛЬНА СУМА"}");
            Console.WriteLine(new string('-', 68));
            foreach (var o in r.GetOrders())
                Console.WriteLine($"{o.Id,-38} | Столик №{o.TableNumber,-3} | {o.TotalCost} грн");
        }

        private static void ShowOrderDetails(Restaurant r)
        {
            InlineShowOrders(r);
            var o = r.GetOrder(ReadGuid("Введіть ID замовлення"));
            PrintHeader($"ЧЕК ДЛЯ СТОЛИКА №{o.TableNumber}");
            Console.WriteLine($"{"Назва страви",-25} | {"К-сть",-6} | {"Сума"}");
            Console.WriteLine(new string('-', 45));
            foreach (var item in o.Items)
                Console.WriteLine($"{item.Dish.Name,-25} | x{item.Count,-5} | {item.TotalItemPrice} грн");
            Console.WriteLine(new string('-', 45));
            Console.WriteLine($"ЗАГАЛЬНА ВАРТІСТЬ ЧЕКУ: {o.TotalCost} грн");
        }

        private static void AddOrder(Restaurant r) => r.AddOrder(new Order(ReadInt("\nВведіть номер столика для нового замовлення")));

        private static void AddDishToOrder(Restaurant r)
        {
            InlineShowOrders(r);
            var orderId = ReadGuid("Введіть ID замовлення");
            InlineShowDishes(r);
            var dishId = ReadGuid("Введіть ID страви");
            r.AddDishToOrder(orderId, dishId, ReadInt("Кількість порцій"));
            Console.WriteLine("\nСтрава успішно додана до замовлення!");
        }

        private static void UpdateOrderTable(Restaurant r)
        {
            InlineShowOrders(r);
            r.UpdateOrderTable(ReadGuid("ID замовлення"), ReadInt("Введіть новий номер столика"));
            Console.WriteLine("\nНомер столика успішно змінено!");
        }

        private static void RemoveOrder(Restaurant r)
        {
            InlineShowOrders(r);
            r.RemoveOrder(ReadGuid("ID замовлення для видалення"));
            Console.WriteLine("\nЗамовлення успішно видалено!");
        }

        private static void SearchIngredients(Restaurant r)
        {
            var results = r.SearchIngredients(ReadRequiredString("\nВведіть ключове слово для пошуку інгредієнтів")).ToArray();
            PrintHeader($"РЕЗУЛЬТАТИ ПОШУКУ (ЗНАЙДЕНО: {results.Length})");
            foreach (var i in results) Console.WriteLine($"{i.Id} | {i.Name}");
        }

        private static void SearchOrders(Restaurant r)
        {
            var results = r.SearchOrdersByDishName(ReadRequiredString("\nВведіть назву страви для пошуку по замовленнях")).ToArray();
            PrintHeader($"РЕЗУЛЬТАТИ ПОШУКУ ЗАМОВЛЕНЬ (ЗНАЙДЕНО: {results.Length})");
            foreach (var o in results) Console.WriteLine($"{o.Id} | Столик №{o.TableNumber} | Сума: {o.TotalCost} грн");
        }

        private static void PrintMenu(string name)
        {
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine($"          {name.ToUpper()}          ");
            Console.WriteLine("-------------------------------------------------------");

            Console.WriteLine("\n[1] УПРАВЛІННЯ ІНГРЕДІЄНТАМИ:");
            Console.WriteLine("  1 - Переглянути всі інгредієнти     2 - Додати новий інгредієнт");
            Console.WriteLine("  3 - Редагувати інгредієнт           4 - Видалити інгредієнт");

            Console.WriteLine("\n[2] УПРАВЛІННЯ МЕНЮ СТРАВ:");
            Console.WriteLine("  5 - Переглянути меню страв          6 - Переглянути складники страви");
            Console.WriteLine("  7 - Додати нову страву в меню       8 - Редагувати параметри страви");
            Console.WriteLine("  9 - Додати інгредієнт до страви    10 - Видалити інгредієнт зі страви");
            Console.WriteLine(" 11 - Повністю видалити страву");

            Console.WriteLine("\n[3] УПРАВЛІННЯ ЗАМОВЛЕННЯМИ СТОЛИКІВ:");
            Console.WriteLine(" 12 - Переглянути активні замовлення 13 - Деталізація чеку замовлення");
            Console.WriteLine(" 14 - Створити нове замовлення       15 - Додати страву до замовлення");
            Console.WriteLine(" 16 - Змінити номер столика          17 - Скасувати/видалити замовлення");

            Console.WriteLine("\n[4] МОДУЛЬ ПОШУКУ СИСТЕМИ:");
            Console.WriteLine(" 18 - Пошук інгредієнтів за назвою   19 - Пошук замовлень за назвою страви");

            Console.WriteLine("\n 0 - ЗАВЕРШИТИ РОБОТУ ПРОГРАМИ");
            Console.WriteLine("-------------------------------------------------------");
        }

        private static void PrintHeader(string title)
        {
            Console.WriteLine($"\n--- {title} ---");
        }

        private static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
                Console.WriteLine("Помилка: Поле не може бути порожнім. Будь ласка, введіть значення.");
            }
        }

        private static string ReadOptionalString(string prompt)
        {
            Console.Write($"{prompt}: ");
            return Console.ReadLine()?.Trim();
        }

        private static Guid ReadGuid(string prompt)
        {
            while (true)
            {
                string input = ReadRequiredString(prompt);
                if (Guid.TryParse(input, out var result)) return result;
                Console.WriteLine("Помилка: Некоректний формат ID. Спробуйте ще раз (формат: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx).");
            }
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                string input = ReadRequiredString(prompt);
                if (int.TryParse(input, out var result)) return result;
                Console.WriteLine("Помилка: Введене значення має бути цілим числом. Спробуйте ще раз.");
            }
        }

        private static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                string input = ReadRequiredString(prompt);
                if (decimal.TryParse(input, out var result)) return result;
                Console.WriteLine("Помилка: Введене значення має бути числом (ціна). Спробуйте ще раз.");
            }
        }

        private static void WriteError(string message)
        {
            Console.WriteLine($"\nПОМИЛКА: {message}");
        }
    }
}
