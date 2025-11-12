namespace ArrayMethods
{
    public class Program
    {
        static void Main(string[] args)
        {
            //    Console.WriteLine("5 eded daxil edin:");
            //    string input = Console.ReadLine();
            //    int[]numbers = input.Split(' ').Select(int.Parse).ToArray();
            //    Array.Sort(numbers);
            //    Console.WriteLine("Sort olunmus versiya: " + string.Join(" ", numbers));

            //    int maxNum = numbers.Max();
            //    Console.WriteLine("Maximum number: " + maxNum);


            //Console.WriteLine("2ci task");
            //int[] arr = { 1, 2, 3, 4, 5 };
            //Array.Reverse(arr);
            //Console.WriteLine(string.Join(" ",arr));

            //Console.WriteLine("3cu task");
            //string[] fruits = { "apple", "banana", "orange", "kiwi" };
            //int index = Array.IndexOf(fruits, "orange");
            //Console.WriteLine($"\"orange\" sözünün indeksi: {index}");

            //Console.WriteLine("4cu task");
            //Student[] students =
            //{
            //    new Student { Id = 1, Name = "Azima", Surname = "Qadirli", IsStudent = true },
            //    new Student { Id = 2, Name = "Nurlan", Surname = "Mahmudov", IsStudent = false },
            //    new Student { Id = 3, Name = "Ramzi", Surname ="Mammadli", IsStudent = true },
            //    new Student { Id = 4, Name = "Nihat", Surname = "Karimi", IsStudent = false },
            //    new Student { Id = 5, Name = "Gulmirze", Surname = "Aliyev", IsStudent = true }
            //};

            //Console.WriteLine("Id daxil edin;");
            //int id = int.Parse(Console.ReadLine());
            //Student existed = null;
            //foreach(var student in students)
            //{
            //    if(student.Id == id)
            //    {
            //        existed = student; 
            //        break;
            //    }
            //}

            //if(existed != null)
            //{
            //    Console.WriteLine($"Student-in adi {existed.Name} ve soyadi {existed.Surname}");
            //}
            //else
            //{
            //    Console.WriteLine("Bele bir student yoxdur.");
            //}

            //Console.WriteLine("5ci task");
            //string[] names = { "Azima", "Azima", "Nurlan", "Ramzi" };
            //var name = names.Distinct();
            //Console.WriteLine("Ferqli adlar:");
            //foreach (var n in name)
            //{
            //    Console.WriteLine(n);
            //}


            //Console.WriteLine("6ci task");

            //int[] nums = {1,2,3,4,5,6,7,8,9,10};
            //Console.WriteLine("Target ededini daxil edin.");
            //int target = int.Parse(Console.ReadLine());

            //int firstIndex = Array.IndexOf(nums, target);
            //int lastIndex = Array.LastIndexOf(nums, target);

            //if(firstIndex != -1)
            //{
            //    Console.WriteLine("Eded tapıldı");
            //}
            //else
            //{
            //    Console.WriteLine("Bele eded yoxdu");
            //}

            //Console.WriteLine("7ci task");
            //int[] source = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //int[] part = new int[3];
            //Array.Copy(source, 2, part, 0, 3);
            //foreach (int i in part)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine("-------------------------------");
            //{
            //    foreach (int i in source)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //Console.WriteLine("8ci task");
            //int[] a = { 1, 2, 3 };
            //Array.Resize(ref a,6);

            //a[3] = 4;
            //a[4] = 8;
            //a[5]= 9;
            //Console.WriteLine("Yeni array-i konsola cixaraq");
            //foreach (int i in a)
            //{
            //    Console.WriteLine(i);
            //}

            //Console.WriteLine("9cu task");

            //int[]data = { 1, 2, 3, 4, 5, 6 };
            //Array.Clear(data,2,3);
            //Console.WriteLine("Silinenden sonra array-i  consol-a cixaraq");
            //foreach(int i in data)
            //{
            //    Console.WriteLine(i);
            //}


            //Console.WriteLine("10cu task");
            //string sentence = "Ramzi muellim ejdahadir.";
            //sentence = sentence.ToLower();

            //TextInfo textInfo = new CultureInfo("az-Latn-az").TextInfo;
            //string result = textInfo.ToTitleCase(sentence);
            //Console.WriteLine(result);


            //Console.WriteLine("11ci task");
            //int[] num = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
            //int maxNum = num.Max();
            //int minNum = num.Min();

            //Console.WriteLine($"Maximum number {maxNum}");
            //Console.WriteLine($"Minimum number {minNum}");


            //Console.WriteLine("12ci task");
            //int[] num = { 1, 2, 3 };
            //int[] reversedArray = new int[num.Length];

            //for (int i = 0; i < num.Length; i++)
            //{
            //    reversedArray[i] = num[num.Length - 1 - i];
            //}
            //Console.WriteLine("Reverse olmus array;");
            //Console.WriteLine(string.Join(" ", reversedArray));

            //List<int>-dən cüt ədədləri saxlayan yeni siyahı qaytar.
            //Qəbul: { 1,2,3,4,5,6} → { 2,4,6}.
            //Console.WriteLine("13cu task");
            //List<int> num = new List<int>{ 1, 2, 3, 4, 5, 6 };
            //List<int>evenNum=new List<int>();
            //for (int i = 0; i < num.Count; i++)
            //{
            //    if (num[i] % 2 == 0)
            //    {
            //        evenNum.Add(i);
            //    }
            //}
            //Console.WriteLine("Even numbers");
            //Console.WriteLine(string.Join(", ", evenNum));



            //enum Weekday { Mon,..., Sun }
            //yaradıb günün iş/istirahət olduğunu qaytar(bool IsWorkday).
            //Qəbul: Sun → false, Tue → true.

            //Console.WriteLine("14cu task");
            //Weekday day = Weekday.Sunday;
            //bool isWorkDay;
            //if (day == Weekday.Sunday || day == Weekday.Saturday)
            //{
            //    isWorkDay = false;
            //}
            //else
            //{
            //    isWorkDay = true; 
            //}

            //Console.WriteLine($"Bu gun hansi gundur? {day}");
            //Console.WriteLine($"Is gunudur? {isWorkDay}");


            // Console.WriteLine("15ci task");
            //struct Point { int X; int Y; }
            //üçün double Length() metodu yaz.
            //Qəbul: (3,4) → 5.
            //Point point = new Point { X = 6, Y = 8 };
            //Console.WriteLine(point.Length());




            //IGreeter(string Greet(string name)) interfeysi və ConsoleGreeter implementasiyası yaz.
            //Qəbul: Greet("Ramzi") → "Hello, Ramzi!".
            //Console.WriteLine("16ci task");
            //ConsoleGreeter consoleGreeter = new ConsoleGreeter();
            //Console.WriteLine(consoleGreeter.Greet("Azima"));


            //string[] içində null və ya boş("") elementin olub-olmadığını qaytar.
            //Qəbul: { "A", "", "B"} → true.
            //Console.WriteLine("17ci task");
            //string[] arr = { "A", "", "B" };
            //bool IsEmptyOrNull = false;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (string.IsNullOrEmpty(arr[i]))
            //    {
            //        IsEmptyOrNull = true; 
            //        break;
            //    }
            //}
            //Console.WriteLine(IsEmptyOrNull);

            //List<int> - də təkrarlananları silən metod yaz(HashSet istifadə edə bilərsən).
            //Qəbul: { 1,2,2,3,1} → { 1,2,3} (sıra əhəmiyyətli deyil).
            //Console.WriteLine("18ci task;");
            //List<int>num = new List<int> { 1,2,2,1,3};

            //HashSet<int>NewNum= new HashSet<int>(num);
            //List<int> result = new List<int>(NewNum);
            //Console.WriteLine("Listdeki tekrar olan ededler silinenden sonra:");
            //Console.WriteLine(string.Join(", ",NewNum));


            //Console.WriteLine("19cu task");
            //int[] və hədəf value verilir.Bütün indeksləri qaytar(List<int>).
            //Qəbul: { 1,3,1,1,5}, value = 1 → { 0,2,3}.
            //int[] arr = { 1, 3, 1, 1, 5 };
            //List<int> newList = new List<int>();
            //int targetNum = 1;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if(arr[i] == targetNum)
            //    {
            //        newList.Add(i);
            //    }
            //}

            //Console.WriteLine("Result:");
            //Console.WriteLine(string.Join(", ",newList));



            //enum OrderStatus { Created, Paid, Shipped, Delivered, Cancelled }.
            //Advance(OrderStatus current, OrderAction action) yaz(Pay, Ship, Deliver, Cancel). Yanlış keçidlərdə false, düz keçiddə növbəti statusu qaytar.
            //Qəbul: Created + Pay → Paid, Created + Ship → false.

            //Console.WriteLine("20ci task;");
            //Console.WriteLine("Bu taski yaza bilmedim");

            //readonly struct Point2D(X, Y get-only) + Move(dx, dy) yeni instans qaytarsın.
            //Qəbul: (1,1).Move(2,3) → (3,4); orijinal dəyişməməlidir.
            //var point1 = new Point2D(1, 1);
            //var point2 = point1.Move(2,3);
            //Console.WriteLine($"Esl koordinatlar: {point1.X},{point1.Y}");

            //Console.WriteLine($"Yerini deyisenden sonra: {point2.X},{point2.Y}");



            //IShape { double Area(); double Perimeter(); } → Circle, Rectangle.
            //List<IShape> üzərindən ümumi sahə və perimetr cəmini hesabla.
            //Qəbul: 2 Circle + 1 Rectangle üçün cəmlər düz olsun.

            //List<IShape> shapes = new List<IShape>() 
            //{
            //    new Circle(3),
            //    new Circle(4),
            //    new Rectangle(4,5)
            //};
            //double area = 0;
            //double perimeter = 0;
            //foreach (var shape in shapes)
            //{
            //    area += shape.Area();
            //    perimeter += shape.Perimeter();
            //}

            //Console.WriteLine("Demeli result bele olacaq:");
            //Console.WriteLine($"Butun sahelerin cemi: {area}");
            //Console.WriteLine($"Buutn perimeterlerin cemi: {perimeter}");


            //string input-dan OrderStatus - a çevrim: etibarsızdasa null, etibarlıdırsa OrderStatus. Case - insensitive.
            //Qəbul: "paid" → Paid, "foo" → null.
            //string input1 = "paid";
            //string input2 = "foo";
            //var helper = new OrderStatusHelper();

            //OrderStatus? status1 = helper.Deyisim(input1);
            //OrderStatus? status2 = helper.Deyisim(input2);

            //Console.WriteLine(status1.HasValue ? status1.ToString() : "null");
            //Console.WriteLine(status2.HasValue ? status2.ToString() : "null");




            //List<Product> içindəki ən bahalı məhsulu tap və adını göstər.
            //List<Product> products = new List<Product>()
            //{
            //   new Product{Name="TV",Price=1500},
            //   new Product{Name="Phone",Price=2000},
            //   new Product{Name="Iron",Price=300}
            //};
            //double maxPrice = products.Max(p => p.Price);
            //Console.WriteLine(maxPrice);


            //Dictionary<OrderStatus, List<Order>> strukturunda sifarişləri statusa görə qruplaşdır, sonra Paid olanları Shipped - ə keçirt(yalnız uyğun olanları).
            //Qəbul: Dəyişiklikdən sonra saylar uyğun olsun.

            //    var orders = new List<Order>
            //{
            //    new Order { Id = 1, Name = "Order1" },
            //    new Order { Id = 2, Name = "Order2" },
            //    new Order { Id = 3, Name = "Order3" },
            //    new Order { Id = 4, Name = "Order4" },
            //};

            //    var dict = new Dictionary<OrderStatus, List<Order>>
            //    {
            //        [OrderStatus.Paid] = new List<Order> { orders[0], orders[1] },
            //        [OrderStatus.Shipped] = new List<Order> { orders[2] }
            //    };

            //    Console.WriteLine("Dəyişiklikdən əvvəl:");
            //    PrintDict(dict);

            //    if (dict.TryGetValue(OrderStatus.Paid, out var paidOrders))
            //    {
            //        if (!dict.ContainsKey(OrderStatus.Shipped))
            //            dict[OrderStatus.Shipped] = new List<Order>();

            //        dict[OrderStatus.Shipped].AddRange(paidOrders);
            //        paidOrders.Clear();
            //    }

            //    Console.WriteLine("\nDəyişiklikdən sonra:");
            //    PrintDict(dict);
            //}

            //static void PrintDict(Dictionary<OrderStatus, List<Order>> dict)
            //{
            //    foreach (var kvp in dict)
            //    {
            //        Console.WriteLine($"{kvp.Key}: {kvp.Value.Count} sifariş");
            //    }
            //}

            //Bir sinifdə bir neçə tələbənin qiymətləri verilib.Hər tələbənin ortalamasını tap və ortalaması 60 - dan yuxarı olan tələbələri ekrana yaz.
            //    var telebe = new List<Telebe>
            //{
            //    new Telebe { Name = "Azima", Grades = new List<int> { 70, 80, 90 } },
            //    new Telebe { Name = "Nurlan", Grades = new List<int> { 50, 60, 55 } },
            //    new Telebe { Name = "Ramzi", Grades = new List<int> { 65, 75, 85 } }
            //};
            //    foreach (var t in telebe)
            //    {
            //        double average = t.Grades.Average();
            //        if(average > 60)
            //        {
            //            Console.WriteLine($"{t.Name}, {average}");
            //        }
            //    }



            //Product adında obyektlər var. İstifadəçi məhsul adını yazır, sən həmin məhsulun qiymətini tapıb göstərməlisən
            //List<Product> products = new List<Product>()
            //{
            //   new Product{Name="TV",Price=1500},
            //   new Product{Name="Phone",Price=2000},
            //   new Product{Name="Iron",Price=300}
            //};
            //Console.WriteLine("Istediyiniz mehsul adini daxil edin;");
            //string p = Console.ReadLine();
            //var product = products.FirstOrDefault(pr => pr.Name.Equals(p, StringComparison.OrdinalIgnoreCase));
            //if(product != null)
            //{
            //    Console.WriteLine($"{product.Name},{product.Price}");
            //}
            //else
            //{
            //    Console.WriteLine("Bele bir product yoxdur.");
            //}




            //List<string> → dublikatları sil, uzunluğu ≥4 olanları saxla, A ilə başlayanları seç, OrderBy(x => x), Select(x => x.ToUpper()).
            //Qəbul: Nəticə tələblərə uyğun.

            List<string> list = new List<string> { "Azima","Azima","Remzi","nurlan","alma","jd"};
            var result = list.Distinct().Where(x=>x.Length>=4).Where(x=>x.StartsWith("A")).OrderBy(x=>x).Select(x=>x.ToUpper()).ToList();

            Console.WriteLine(string.Join(", ", result));

        }

    }
}
