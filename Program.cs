// 1
// фаркияти лист аз еррей 
// лист методхои зиед дорад хурд ва калон мешавад, да помят чои кам мегирад.
// илова кардан мумкин аст

// Array бошад микдори муайян дорад, дар память чои бисер мегирад метод кам дорад,
// добавить карда намешавад.

// 2
// Inheritance - Мерос
// Мерос яке класс аз класси дигар зосиято ва методхоро мерос мегирад.

// 3
// Полиморфизм ва virtual Methods
// Полимарфизм як метод дар классхои гуногун шакли гуногун дорад.

// 4
// Абстракт класс ва абстракт метод 
// Абстракт класс аз он обьект сохтан мумкин нест. 
// Абстракт метод - методи бе бадан.

// 5

using exam;

// System.Console.Write("Enter your NAme: ");
// string name = Console.ReadLine();
// System.Console.Write("Enter your address: ");
// string adres = Console.ReadLine();
// var per = new Person(name, adres);
// System.Console.WriteLine(per.ToString());
// System.Console.WriteLine("====================");
// System.Console.Write("Enter your program: ");
// string program = Console.ReadLine();
// System.Console.Write("Enter your studing year: ");
// int years = Convert.ToInt32(Console.ReadLine());
// System.Console.Write("Enter your Fee: ");
// int feee = Convert.ToInt32(Console.ReadLine());
// var stud = new Student(name, adres, program, years, feee);
// stud.SetAdres(adres);
// stud.SetFee(feee);
// stud.SetProgram(program);
// stud.SetYear(years);
// System.Console.WriteLine(stud.ToString());

// System.Console.WriteLine("===========");
// System.Console.Write("Enter your school number: ");
// string schools = Console.ReadLine();
// System.Console.Write("Enter the number of your paying: ");
// double payss = Convert.ToDouble(Console.ReadLine());
// var stuffs = new Stuff(name,adres,schools,payss);

// System.Console.WriteLine(stuffs.ToString());


// 6

System.Console.Write("Enter your dog's Name: ");
string nameofdog = Console.ReadLine();
var dogs = new Dog(nameofdog);
dogs.Greets();
System.Console.Write("Enter your cats Name: ");
string nameofcats = Console.ReadLine();
var cats = new Cat(nameofcats);
cats.Greets();
System.Console.Write("Enter your BigDogsName: ");
string bigdog = Console.ReadLine();
var bigdogs = new BigDog(bigdog);
bigdogs.Greets();


// 7
// 1
// List<int> list = new List<int>() {1, 0, 5, -4, 5, 10, -80, 24, 0, -4, 100, 24, 45, 6, -1};

// int max = list[0];
// for (int i = 1; i < list.Count; i++)
// {
//     if (list[i] > max) max = list[i];
// }
// Console.WriteLine(max);

// 2
// List<int> list = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};
// List<int> unique = new List<int>();
// for (int i = 0; i < list.Count; i++)
// {
//     bool found = false;
//     for (int j = 0; j < unique.Count; j++)
//     {
//         if (list[i] == unique[j])
//         {
//             found = true;
//             break;
//         }
//     }
//     if (!found) unique.Add(list[i]);
// }
// list = unique;
// for(int i=0; i<unique.Count; i++)
// {
//     System.Console.Write(unique[i]+ " ");
// }

// 3
// List<int> list = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};
// list.Sort();
// for(int i=0; i<list.Count; i++)
// {
//     System.Console.Write(list[i]+ " ");
// }

// 4
// List<int> list = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};
// for (int i = 0; i < list.Count; i++)
// {
//     if (list[i] < 0) list[i] = 0;
// }

// for (int i = 0; i < list.Count; i++)
// {
//     Console.Write(list[i] + " ");
// }