
List<int> intList = new();
Random random = new Random();
for (int i = 0; i < 10; i++)
{
    intList.Add(random.Next(0, 99));
    //Console.WriteLine($"Count: {intList.Count}, Capacity: {intList.Capacity}");
}

//var intListIt = intList.GetEnumerator();
//while (intListIt.MoveNext())
//    Console.Write($"{intListIt.Current} ");

//foreach(var item in intList)
//    Console.Write($"{item} ");
//Console.WriteLine();

//int key = Int32.Parse(Console.ReadLine());
//intList.Remove(key);

//foreach (var item in intList)
//    Console.Write($"{item} ");
//Console.WriteLine();

List<User> users = new();
users.Add(new User() { Name = "Jimmy", Age = 28 });
users.Add(new User() { Name = "Sammy", Age = 33 });
users.Add(new User() { Name = "Bobby", Age = 23 });

foreach(var u in users)
    Console.WriteLine(u);
Console.WriteLine();

//User user = new User() { Name = "Sammy", Age = 33 };
User? user = users.Find(u => u.Name == "Sammy");
users.Remove(user);

users.Insert(1, new() { Name = "Mikky", Age = 35 });

foreach (var u in users)
    Console.WriteLine(u);
Console.WriteLine();


LinkedList<int> list = new LinkedList<int>();
for(int i = 0; i < 10; i++)
    list.AddFirst(random.Next(0, 99));

foreach(var u in list)
    Console.Write($"{u} ");
Console.WriteLine();

//Console.Write("Input key: ");
//int key = Int32.Parse(Console.ReadLine());

//var node = list.Find(key);

//list.AddBefore(node, 200);
//list.AddAfter(node, 300);
//list.Remove(node);

//foreach (var u in list)
//    Console.Write($"{u} ");
//Console.WriteLine();

LinkedList<User> usersList = new LinkedList<User>();

usersList.AddFirst(new User() { Name = "Jimmy", Age = 28 });
usersList.AddFirst(new User() { Name = "Sammy", Age = 33 });
usersList.AddFirst(new User() { Name = "Bobby", Age = 23 });

foreach(var u in usersList)
    Console.WriteLine(u);
Console.WriteLine();

//var userNode = usersList.Find(new User() { Name = "Jimmy", Age = 28 });
var userNode = usersList.First(u => u.Name == "Jimmy");

if(userNode is not null)
    usersList.Remove(userNode);

foreach (var u in usersList)
    Console.WriteLine(u);
Console.WriteLine();


Dictionary<int, string> regions = new Dictionary<int, string>();

regions.Add(38, "Inrkuts");
regions.Add(23, "Krasnoyarsk");
regions.Add(71, "Tula");
regions.Add(51, "Murmansk");

foreach(var r in regions)
    Console.WriteLine($"{r.Key} => {r.Value}");
Console.WriteLine();

var regNode = regions.First(r => r.Key == 71);

//regions.Remove(71);
regions.ContainsKey(regNode.Key);
regions.ContainsValue("Tula");

HashSet<int> set = new HashSet<int>();
for(int i = 0; i < 10; i++)
    set.Add(random.Next(0, 99));

foreach(var s in set)
    Console.Write($"{s} ");
Console.WriteLine();

class User
{
    public string Name { get; set; }
    public int Age { get; set; }

    public override string ToString()
        => $"Name: {Name}, Age: {Age}";
}