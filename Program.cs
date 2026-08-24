ShoppingList shoppingList = new ShoppingList();

ShowMenu();
ChoiceTheAct(shoppingList);

static void Println(object value)
{
    Console.WriteLine(value);
}

static int ReadInt()
{
    while (true)
    {
        try
        {
            return Convert.ToInt32(Console.ReadLine());
        }

        catch
        {
            Println("Ошибка! Введено некорректное значение");
        }
    }
}

static string ReadStr()
{
    return Convert.ToString(Console.ReadLine());
}

static void ShowMenu()
{
    Println("=========\nМЕНЮ\n=========");
    Println($"1. Добавить товар\n2. Показать список\n3. Удалить товар\n4. Найти товар\n5. Показать количество товаров\n6. Очистить список\n7. Изменить количество товара\n8. Отсортировать список по количеству товара \n0. Выход");
}

static void AddToList(ShoppingList list)
{
    Println("Введите название товара, который хотите добавить: ");

    string name = ReadStr();

    Println("Введите количество товара: ");

    int amount = ReadInt();

    if (list.AddProduct(name, amount))
    {
        Println("Товар добавлен.");
    }
    else
    {
        Println("Такой товар уже существует!");
    }
}

static void ShowList(List<Product> list)
{
    if(list.Count == 0)
    {    
        Println("Список пуст");
        return;
    }

    foreach(Product el in list)
    {
        Println($"{el.Name} - {el.Count}шт.");
    }
}

static void DeleteTheProductFromList(ShoppingList list)
{
    Println("Введите название товара, который хотите удалить:");

    string name = ReadStr();
    
    if (list.DeleteProduct(name))
    {
        Println("Товар удалён!");
    }

    else 
    {
        Println("Товар не найден!");
    }
}

static void FindTheProductFromList(ShoppingList list)
{
    Println("Введите товар, который хотите найти");

    string name = ReadStr();

    if(list.FindProduct(name) != null)
    {
        Println($"Товар \"{name}\" найден");
    }

    else
    {
        Println("Товар не найден!");
    }
}

static void ClearListInConsole(ShoppingList list)
{
    list.ClearList();
    Println("Список очищен.");
}

static void ChangeCount(ShoppingList shoppingList)
{
    Println("Введите название товара, чьё количество вы хотите изменить:");
    
    string name = ReadStr();

    if (!shoppingList.ContainsProduct(name))
    {
        Println("Товар не найден!");
        return;
    }

    Println("Вы хотите: \n1. Добавить колиечство\n2. Уменьшить количество");
        
    int choice = ReadInt();

    switch (choice)
    {
        case 1: 
            Println("Введите количество, которое хотите добавить: "); 
            int num = ReadInt(); 
            if (shoppingList.AddProductCount(name, num))
            {
                Println("Количество изменено!");
            }
            else
            {
                Println("Не удалось изменить количество");
            }
            break;
        case 2: 
            Println("Введите количество, которое хотите убавить: "); 
            num = ReadInt(); 
            if (shoppingList.RemoveProductCount(name, num))
            {
                Println("Количество изменено!");
            }
            else
            {
                Println("Не удалось изменить количество");
            }
            break;
        default:
            Println("Такого действия нет!"); break;
    }
}

static void ShowProductsSortedByCount(ShoppingList list)
{
    List<Product> sortedList = list.GetProductsSortedByCount();

    ShowList(sortedList);
}

static void ChoiceTheAct(ShoppingList list)
{
    Println("Выберите действие: ");
    
    while (true)
    {
        int choice = ReadInt();

        switch (choice)
        {
            case 0: return;
            case 1: AddToList(list); break;
            case 2: ShowList(list.GetProducts()); break;
            case 3: DeleteTheProductFromList(list); break;
            case 4: FindTheProductFromList(list); break;
            case 5: list.ShowCountList(); break;
            case 6: ClearListInConsole(list); break;
            case 7: ChangeCount(list); break;
            case 8: ShowProductsSortedByCount(list); break;
            default: Println("Данного дейсвтия не существует!"); break;
        }

        ShowMenu();
    }
}

class Product
{
    public string Name {get; set;}

    private int count;
    public int Count
    {
     get
        {
            return count;
        }
     set
        {
            if (value >= 0)
            {
                count = value;
            }
        }
    }

    public Product (string Name, int Count)
    {
        this.Name = Name;
        this.Count = Count;
    }

    public bool Add (int amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        Count += amount;
        return true;
    }

    public bool Remove (int amount)
    {
        if (amount <= 0 || amount > Count)
        {
            return false;
        }

        Count -= amount;
        return true;
    }
}

class ShoppingList
{
    private List<Product> products = new List<Product> ();

    public bool AddProduct(string name, int count)
    {
        
        if (ContainsProduct(name))
        {
            return false;
        }
        
        products.Add(new Product(name, count));
        return true;
    }

    public List<Product> GetProducts()
    {
        return products;
    }

    // static void ShowList(List<Product> products)
    // {
    //     if (products.Count == 0)
    //     {
    //         Console.WriteLine("Список пуст");
    //         return;
    //     }

    //     Console.WriteLine("Список товаров:");

    //     foreach (Product el in products)
    //     {
    //         Console.WriteLine($"{el.Name} - {el.Count}шт.");
    //     }
    // }

    public Product? FindProduct (string name)
    {
       return products.FirstOrDefault(p => p.Name.ToLower() == name.ToLower());
    }

    public bool DeleteProduct(string name)
    {
        Product product = FindProduct(name);

        if (product != null)
        {
            products.Remove(product);
            return true;
        }

        return false;
    }
    
    public void ShowCountList()
    {
        Console.WriteLine($"Колиечство товаров: {products.Count}");
    }

    public bool AddProductCount(string name, int amount)
    {
        Product product = FindProduct(name);

        if (product != null)
        {
           return product.Add(amount);
        }
        
        return false;
    }

    public bool RemoveProductCount(string name, int amount)
    {
        Product product = FindProduct(name);

        if (product != null)
        {
            return product.Remove(amount);
        }

        return false;
    }

    public void ClearList()
    {
        products.Clear();
    }

    public bool ContainsProduct(string name)
    {
        return FindProduct(name) != null;
    }

    public List<Product> FindProductByCount(int minCount)
    {
        return products
        .Where(p => p.Count >= minCount)
        .ToList();
    }

    public List<string> GetProductNames()
    {
        return products
        .Select(p => p.Name)
        .ToList();
    }

    public List<Product> GetProductsSortedByCount()
    {
        return products
        .OrderBy(p => p.Count)
        .ToList();
    }

    public List<Product> GetProductsSortedByNameAndCount()
    {
        return products
        .OrderBy(p => p.Count)
        .ThenBy(p => p.Name)
        .ToList();
    }

    public List<string> GetProductNamesByCount(int minCount)
    {
        return products
        .Where(p => p.Count >= minCount)
        .OrderByDescending(p => p.Count)
        .Select(p => p.Name)
        .ToList();
    }
}