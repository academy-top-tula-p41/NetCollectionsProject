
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



class User
{
    public string Name { get; set; }
    public int Age { get; set; }

    public override string ToString()
        => $"Name: {Name}, Age: {Age}";
}