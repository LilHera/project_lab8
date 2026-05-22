using System;
using System.Collections.Generic;
using System.Linq;

namespace Resto.Core.Enums
{
    /// <summary>
    /// Поля для сортування страв у меню ресторану.
    /// </summary>
    public enum DishSortField { Name, Price, CookingTime }
}

namespace Resto.Core.Exceptions
{
    /// <summary>
    /// Виключення для обробки помилок бізнес-логіки ресторану.
    /// </summary>
    public class RestaurantDomainException : Exception
    {
        /// <summary>
        /// Ініціалізує новий екземпляр виключення з текстовим повідомленням.
        /// </summary>
        public RestaurantDomainException(string message) : base(message) { }
    }
}

namespace Resto.Core.Interfaces
{
    /// <summary>
    /// Контракт для сутностей предметної галузі, що мають унікальний ідентифікатор.
    /// </summary>
    public interface IIdentifiable
    {
        /// <summary>
        /// Унікальний ідентифікатор сутності.
        /// </summary>
        Guid Id { get; }
    }
}

namespace Resto.Core.Entities
{
    using Resto.Core.Enums;
    using Resto.Core.Exceptions;
    using Resto.Core.Interfaces;

    /// <summary>
    /// Базовий абстрактний клас для об'єктів ресторану, що мають назву.
    /// Демонструє відношення Узагальнення (наслідування).
    /// </summary>
    public abstract class NamedEntity : IIdentifiable
    {
        /// <inheritdoc />
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Назва сутності.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ініціалізує базовий об'єкт із назвою.
        /// </summary>
        protected NamedEntity(string name) => Name = name;
    }

    /// <summary>
    /// Представляє окремий інгредієнт страви.
    /// </summary>
    public class Ingredient : NamedEntity
    {
        /// <summary>
        /// Ініціалізує новий інгредієнт ресторану.
        /// </summary>
        public Ingredient(string name) : base(name) { }
    }

    /// <summary>
    /// Представляє страву в меню ресторану.
    /// Демонструє відношення Агрегації з класом Інгредієнт.
    /// </summary>
    public class Dish : NamedEntity
    {
        /// <summary>
        /// Вартість страви.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Час приготування страви у хвилинах.
        /// </summary>
        public int CookingTimeMinutes { get; set; }

        /// <summary>
        /// Список інгредієнтів, що входять до складу страви.
        /// </summary>
        public List<Ingredient> Ingredients { get; } = new List<Ingredient>();

        /// <summary>
        /// Ініціалізує нову страву.
        /// </summary>
        public Dish(string name, decimal price, int cookingTimeMinutes) : base(name)
        {
            Price = price;
            CookingTimeMinutes = cookingTimeMinutes;
        }
    }

    /// <summary>
    /// Представляє окрему позицію всередині замовлення.
    /// Демонструє відношення Композиції: не існує окремо від Замовлення.
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Унікальний ідентифікатор позиції замовлення.
        /// </summary>
        public Guid Id { get; } = Guid.NewGuid();

        /// <summary>
        /// Страва, яку замовили.
        /// </summary>
        public Dish Dish { get; set; }

        /// <summary>
        /// Кількість порцій страви.
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Розрахунок повної вартості цієї позиції.
        /// </summary>
        public decimal TotalItemPrice => Dish.Price * Count;

        /// <summary>
        /// Ініціалізує нову позицію у замовленні.
        /// </summary>
        public OrderItem(Dish dish, int count)
        {
            Dish = dish;
            Count = count;
        }
    }

    /// <summary>
    /// Представляє замовлення клієнта для конкретного столика.
    /// </summary>
    public class Order : IIdentifiable
    {
        /// <inheritdoc />
        public Guid Id { get; } = Guid.NewGuid();

        /// <summary>
        /// Номер столика, для якого створено замовлення.
        /// </summary>
        public int TableNumber { get; set; }

        /// <summary>
        /// Загальна вартість всього замовлення.
        /// </summary>
        public decimal TotalCost => Items.Sum(item => item.TotalItemPrice);

        /// <summary>
        /// Елементи (страви) замовлення.
        /// </summary>
        public List<OrderItem> Items { get; } = new List<OrderItem>();

        /// <summary>
        /// Ініціалізує нове замовлення за номером столика.
        /// </summary>
        public Order(int tableNumber) => TableNumber = tableNumber;
    }

    /// <summary>
    /// Головна система управління рестораном.
    /// </summary>
    public class Restaurant
    {
        /// <summary>
        /// Назва ресторану.
        /// </summary>
        public string Name { get; set; }

        private readonly List<Ingredient> _ingredients = new List<Ingredient>();
        private readonly List<Dish> _dishes = new List<Dish>();
        private readonly List<Order> _orders = new List<Order>();

        /// <summary>
        /// Ініціалізує ресторан з назвою.
        /// </summary>
        public Restaurant(string name) => Name = name;

        /// <summary>
        /// Додає новий інгредієнт до загальної бази ресторану.
        /// </summary>
        public void AddIngredient(string name) => _ingredients.Add(new Ingredient(name));

        /// <summary>
        /// Видаляє інгредієнт з бази ресторану, якщо він не використовується в жодній страві.
        /// </summary>
        public void RemoveIngredient(Guid id)
        {
            var ingredient = _ingredients.FirstOrDefault(i => i.Id == id) ?? throw new RestaurantDomainException("Ingredient not found.");
            if (_dishes.Any(d => d.Ingredients.Any(ing => ing.Id == id)))
                throw new RestaurantDomainException("Cannot delete ingredient. It is used in one of the dishes.");
            _ingredients.Remove(ingredient);
        }

        /// <summary>
        /// Оновлює дані інгредієнта.
        /// </summary>
        public void UpdateIngredient(Guid id, string newName)
        {
            var ing = _ingredients.FirstOrDefault(i => i.Id == id) ?? throw new RestaurantDomainException("Ingredient not found.");
            ing.Name = newName;
        }

        /// <summary>
        /// Повертає перелік усіх інгредієнтів.
        /// </summary>
        public IEnumerable<Ingredient> GetIngredients() => _ingredients;

        /// <summary>
        /// Додає нову страву до меню ресторану.
        /// </summary>
        public void AddDish(Dish dish) => _dishes.Add(dish);

        /// <summary>
        /// Видаляє страву з меню.
        /// </summary>
        public void RemoveDish(Guid id) => _dishes.Remove(_dishes.FirstOrDefault(d => d.Id == id) ?? throw new RestaurantDomainException("Dish not found."));

        /// <summary>
        /// Змінює параметри страви.
        /// </summary>
        public void UpdateDish(Guid id, string name, decimal price, int time)
        {
            var d = _dishes.FirstOrDefault(x => x.Id == id) ?? throw new RestaurantDomainException("Dish not found.");
            d.Name = name; d.Price = price; d.CookingTimeMinutes = time;
        }

        /// <summary>
        /// Додає інгредієнт до складу конкретної страви.
        /// </summary>
        public void AddIngredientToDish(Guid dishId, Guid ingredientId)
        {
            var dish = _dishes.FirstOrDefault(d => d.Id == dishId) ?? throw new RestaurantDomainException("Dish not found.");
            var ing = _ingredients.FirstOrDefault(i => i.Id == ingredientId) ?? throw new RestaurantDomainException("Ingredient not found.");
            dish.Ingredients.Add(ing);
        }

        /// <summary>
        /// Видаляє інгредієнт зі складу страви.
        /// </summary>
        public void RemoveIngredientFromDish(Guid dishId, Guid ingredientId)
        {
            var dish = _dishes.FirstOrDefault(d => d.Id == dishId) ?? throw new RestaurantDomainException("Dish not found.");
            var ing = dish.Ingredients.FirstOrDefault(i => i.Id == ingredientId) ?? throw new RestaurantDomainException("Ingredient not in this dish.");
            dish.Ingredients.Remove(ing);
        }

        /// <summary>
        /// Повертає список страв із можливістю сортування.
        /// </summary>
        public IEnumerable<Dish> GetDishes(DishSortField? sortField = null) => sortField switch
        {
            DishSortField.Name => _dishes.OrderBy(d => d.Name),
            DishSortField.Price => _dishes.OrderBy(d => d.Price),
            DishSortField.CookingTime => _dishes.OrderBy(d => d.CookingTimeMinutes),
            _ => _dishes
        };

        /// <summary>
        /// Знаходить страву за її ідентифікатором.
        /// </summary>
        public Dish GetDish(Guid id) => _dishes.FirstOrDefault(d => d.Id == id) ?? throw new RestaurantDomainException("Dish not found.");

        /// <summary>
        /// Реєструє нове замовлення у системі.
        /// </summary>
        public void AddOrder(Order order) => _orders.Add(order);

        /// <summary>
        /// Видаляє замовлення за його ідентифікатором.
        /// </summary>
        public void RemoveOrder(Guid id) => _orders.Remove(_orders.FirstOrDefault(o => o.Id == id) ?? throw new RestaurantDomainException("Order not found."));

        /// <summary>
        /// Змінює номер столика для замовлення.
        /// </summary>
        public void UpdateOrderTable(Guid id, int newTableNumber)
        {
            var o = _orders.FirstOrDefault(x => x.Id == id) ?? throw new RestaurantDomainException("Order not found.");
            o.TableNumber = newTableNumber;
        }

        /// <summary>
        /// Змінює замовлення шляхом додавання страви у вказаній кількості.
        /// </summary>
        public void AddDishToOrder(Guid orderId, Guid dishId, int count)
        {
            var o = _orders.FirstOrDefault(x => x.Id == orderId) ?? throw new RestaurantDomainException("Order not found.");
            var d = GetDish(dishId);
            o.Items.Add(new OrderItem(d, count));
        }

        /// <summary>
        /// Повертає список усіх замовлень.
        /// </summary>
        public IEnumerable<Order> GetOrders() => _orders;

        /// <summary>
        /// Знаходить замовлення за ідентифікатором.
        /// </summary>
        public Order GetOrder(Guid id) => _orders.FirstOrDefault(o => o.Id == id) ?? throw new RestaurantDomainException("Order not found.");

        /// <summary>
        /// Шукає інгредієнти за ключовим словом у назві.
        /// </summary>
        public IEnumerable<Ingredient> SearchIngredients(string keyword) =>
            _ingredients.Where(i => i.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Шукає замовлення за назвою страви, що входить до нього.
        /// </summary>
        public IEnumerable<Order> SearchOrdersByDishName(string keyword) =>
            _orders.Where(o => o.Items.Any(item => item.Dish.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
    }
}
