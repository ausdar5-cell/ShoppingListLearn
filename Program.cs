List<Product> ShoppingList = new List<Product>();

ShowMenu();
ChoiceTheAct(ShoppingList);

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
            Println("Ошибка!");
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
    Println($"1. Добавить товар\n2. Показать список\n3. Удалить товар\n4. Найти товар\n5. Показать количество товаров\n6. Очистить список\n7. Изменить количество товара\n0. Выход");
}

static void AddToList(List<Product> list)
{
    string name = "";
    int count = 0;

    while (true)
    {
        Println("Введите название и количество товара, который хотите добавить: ");
        name = ReadStr();
        count = ReadInt();
        
        if (name.Length == 0 || count <= 0)
        {
            Println("Название не должно быть пустым, а количество должно быть больше нуля.");
            continue;
        }
        
        list.Add(new Product(name, count));
        return;
    }
}

static void ShowList(List<Product> list)
{
    if (list.Count == 0)
    {
        Println("Список пуст.");
    }
    else
    {
        Println("Список твоаров:");

        foreach(Product el in list)
        {
            Println($"{el.Name} - {el.Count}шт.");
        }
    }
}

static void DeleteProduct(List<Product> list)
{
    Println("Введите название товара для удаления:");
    
    string name = ReadStr();
    Product product = FindProduct(list, name);

    if (product != null)
    {
        list.Remove(product);
        Println("Товар удалён!");
    }
    else
    {
        Println("Товар не найден!");
    }
}

static void FindTheProduct(List<Product> list)
{
    Println("Введите название товара, который вы ищите: ");
    
    string name = ReadStr();

    Product product = FindProduct(list, name);
    if (product != null)
    {
        Println($"Товар {product.Name} найден.");
    }
    else
    {
        Println("Товар не найден!");
    }
}

static void ShowCountList(List<Product> list)
{
    Println($"Колиечство товаров: {list.Count}");
}

static void DeleteTheList(List<Product> list)
{
    Println("Вы уверены, что хотите удалить список?\n1. Да\n2. Нет");

    int choice = ReadInt();

    switch (choice)
    {
        case 1: 
            list.Clear();
            break;
        case 2:
            break;
    }
}

static void ChangeCount(List<Product> list)
{
    Println("Введите название товара, чьё количество вы хотите изменить:");
    string nameProduct = ReadStr();

    Product product = FindProduct(list, nameProduct);

    if (product != null) 
    {
        Println("Вы хотите: \n1. Добавить колиечство\n2. Уменьшить количество");
        int choice = ReadInt();

        switch (choice)
        {
            case 1: 
                Println("Введите количество, которое хотите добавить: "); 
                int num = ReadInt(); 
                if (product.Add(num))
                {
                    Println($"Количество {product.Name} стало {product.Count}");
                }
                else
                {
                    Println("Колиечство не может быть отрицтальным или нулём!");
                }
                break;
            case 2: 
                Println("Введите количество, которое хотите уменьшить: ");
                int num1 = ReadInt();
                if (product.Remove(num1))
                {
                    Println($"Количество {product.Name} стало {product.Count}шт");
                }
                else
                {
                    Println("Значение не может быть нулём, отрицательным, или больше самого количества товара!");
                }
                break;
        }   
    }
    else
    {
        Println("Товар не найден!");
    }
}

static void ChoiceTheAct(List<Product> list)
{
    Println("Выберите действие: ");
    int choice = ReadInt();

    switch (choice)
    {
        case 0: return;
        case 1: AddToList(list); break;
        case 2: ShowList(list); break;
        case 3: DeleteProduct(list); break;
        case 4: FindTheProduct(list); break;
        case 5: ShowCountList(list); break;
        case 6: DeleteTheList(list); break;
        case 7: ChangeCount(list); break;
        default: Println("Данного дейсвтия не существует!"); break;
    }

    ShowMenu();
    ChoiceTheAct(list);
    
}

static Product FindProduct (List<Product> list, string name)
{
    foreach(Product product in list)
    {
        if (product.Name == name)
        {
            return product;
        }
    }
    return null;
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