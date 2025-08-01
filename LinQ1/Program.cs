using LinQ1.Data;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace LinQ1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /* Session 1*/

            #region var and dynamic
            //var data = "essam"; // Compilation time -> compiler
            //data = "alaa";
            //data = "nope";
            //data = null;

            //Console.WriteLine(data);


            //dynamic data = "essam"; // runtime -> CLR
            //data = null;
            //data = 5;

            //Console.WriteLine(data); 
            #endregion

            #region Extension method
            //int x = 10;
            //int y = Methodd.div(x);
            //Console.WriteLine(y); // it ok but we need to make this a extention methodn (dot method)
            // when i write x.   appers div method .. we do it by 1- class static
            //                                                    2- THIS parameter

            //int x = 100;
            //int y = x.div();

            //Console.WriteLine(y);  // thanks ALiaaa 
            #endregion

            #region Anonums Type
            //var Emp = new { id = 1, name= "essam", salary = 5000 }; // anounmus0'3

            ////Console.WriteLine(Emp.name);

            ///*For edit*/

            ///*1-*/
            //var Emp2 = new { id = Emp.id, name = Emp.name, salary = 8000 };

            ///*OR*/

            //var Emp3 = Emp2 with { salary = 6000 };

            //Console.WriteLine(Emp.salary);
            //Console.WriteLine(Emp2.salary);
            //Console.WriteLine(Emp3.salary); 
            #endregion

            #region Using LINQ Operator with List

            //list<int> num = new list<int>() { 1, 2, 3, 4, 5 };

            //list<int> x = num.where(num => num % 2 == 0).tolist();

            //foreach (int num in x)
            //{
            //    console.writeline($"{num}");
            //}

            #endregion

            #region LINQ Syntax
            ///1.1 Fluent (static method)
            ///List<int> Nums = new List<int>() { 1, 2, 3 , 4 ,5,6,7,8,9,10 };
            ///var Result   =   Enumerable.Where(Nums, N => N > 9);
            ///foreach (int i in Result) {
            ///    Console.WriteLine($"the number is {i}");
            ///}

            ///1.2 Fluent (Extension)
            ///List<int> Nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            ///var Result = Nums.Where(x => x > 0);
            ///foreach (int z in Result)
            ///{
            ///    Console.WriteLine($"the number is {z}");
            ///}

            ///* 2.2 Query */
            //
            ////List<int> Nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            ////var Result = from n in Nums
            ////               where n > 6
            ////             select n;
            ////foreach (int z in Result)
            ////{
            //// Console.WriteLine($"the number is {z}");
            ////} 
            #endregion

            #region Defferred Exc.
            //List<int> Nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //var Result = Nums.Where(x => x > 10);
            //Nums.AddRange(new int[] { 10, 20, 30, 40, 50 });

            //foreach (int z in Result)
            //{
            //    Console.WriteLine($"the number is {z}");
            //} 
            #endregion

            #region Immidiate Exc.
            //List<int> Nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //List<int> Result = Nums.Where(x => x > 9).ToList();   // Casting Operatot (ToList())
            //Nums.AddRange(new int[] { 10, 20, 30, 40, 50 });

            //foreach (int z in Result)
            //{
            //    Console.WriteLine($"the number is {z}");
            //} 
            #endregion

            #region Setup data

            //Console.WriteLine(Listt.ProductsList[0]);

            //var res =Listt.ProductsList.Where(p => p.UnitsInStock == 0);

            //foreach (var i in res)
            //{
            //    Console.WriteLine($"{i}");
            //}
            #endregion

            #region Filteration Operatot - Where and Indexed Where

            #region EX1
            //var r = from i in Listt.ProductsList
            //        where i.UnitsInStock == 0
            //        select i;

            //foreach (var item in r)
            //{
            //    Console.WriteLine($"the item name is {item}");
            //}  
            #endregion

            #region EX2
            //var r2 = Listt.ProductsList.Where(p => p.UnitsInStock > 0 && p.Category == ("Meat/Poultry"));

            //foreach (var item in r2)
            //{
            //    Console.WriteLine($"{item}");
            //}
            #endregion

            #region EX3
            //var r3 = Listt.ProductsList.Where((p,i) => i < 10 && p.UnitsInStock == 0);
            //foreach (var item in r3)
            //{
            //    Console.WriteLine($"{item}");
            //} 
            #endregion


            #endregion

            #region Transformation Select / SelectMany
            #region EX1
            //var r = Listt.ProductsList.Select (n => n.ProductName );

            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region EX2
            //var r = Listt.ProductsList.Select(p => new { I = p.ProductID , N = p.ProductName }); // Anonumes object

            //foreach(var item in r)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #endregion

            #region Ordering operator
            #region Ex1
            //var r1 = Listt.ProductsList.OrderBy(p => p.ProductID);
            //foreach(var i in r1)
            //{
            //    Console.WriteLine(i);
            //} 
            #endregion

            #region Ex2
            //var r1 = Listt.ProductsList.OrderByDescending(p => p.ProductID);
            //foreach (var i in r1)
            //{
            //    Console.WriteLine(i);
            //} 
            #endregion

            #region Ex3
            //var r1 = Listt.ProductsList.OrderBy(p => p.ProductID).ThenBy(p=> p.UnitPrice );
            //foreach (var i in r1)
            //{
            //    Console.WriteLine(i);
            //} 
            #endregion

            #region Ex4
            //var r1 = Listt.ProductsList.OrderBy(p => p.ProductID).ThenByDescending(p => p.UnitPrice);
            //foreach (var i in r1)
            //{
            //    Console.WriteLine(i);
            //} 
            #endregion

            #region Ex5
            //var r1 = Listt.ProductsList.OrderBy(p => p.ProductID).Reverse();
            //foreach (var i in r1)
            //{
            //    Console.WriteLine(i);
            //} 
            #endregion
            #endregion

            #region Element Operators
            ////var r = Listt.ProductsList.First();
            ////var r = Listt.ProductsList.Last();

            ////var r = Listt.ProductsList.ElementAt(0);


            ////Console.WriteLine(r);
            ////Console.WriteLine(r?.ProductName ?? "Not found");

            //// firstordefault
            //// lastordefault
            //// elementatordefault             =>  working with null safety / not Handling Exceptions
            //// singleordefauly                  
            #endregion

            #region Aggregation operator

            //var r = Listt.ProductsList.Count;
            //Console.WriteLine(r);

            //var r = Listt.ProductsList.Max(x => x.ProductID);
            //Console.WriteLine(r);

            //var r = Listt.ProductsList.Min(x => x.ProductID);
            //Console.WriteLine(r);

            //var r = Listt.ProductsList.Sum( p => p.UnitPrice);
            //Console.WriteLine($"{r}");

            //var r = Listt.ProductsList.Average(p => p.UnitPrice);
            //Console.WriteLine($"{r}");

            #endregion


            /* Session 2*/

            #region Casting Operators
            #region ToList()
            //List <Product> x =  Listt.ProductsList.Where(p => p.UnitsInStock > 0).ToList();

            //foreach (var l in x)
            //{
            //    Console.WriteLine(l);
            //} 
            #endregion

            #region ToArray()
            //Product[] Myarr = Listt.ProductsList.Where(p => p.ProductID >70).ToArray();

            //foreach (var  k in Myarr)
            //{
            //    Console.WriteLine(k);
            //} 
            #endregion

            #region ToDictionary
            //Dictionary<long, Product> mydec = Listt.ProductsList.Where(p => p.UnitsInStock == 0).ToDictionary( p => p.ProductID);

            //foreach (var kvp in mydec)
            //{
            //    Console.WriteLine(kvp);
            //} 
            #endregion

            #region ToHashSet
            //HashSet <Product> HS= Listt.ProductsList.Where(p => p.ProductID >75).ToHashSet();

            //foreach (Product q in HS)
            //{
            //    Console.WriteLine(q);
            //} 
            #endregion
            #endregion

            #region Generation operator
            ////var r1 = Enumerable.Range(7, 10);

            ////foreach (var r in r1)
            ////{
            ////    Console.WriteLine(r);
            ////}

            ////var r1 = Enumerable.Repeat(7, 10);

            ////foreach (var r in r1)
            ////{
            ////    Console.Write($" {r} ");
            ////} 
            #endregion

            #region Set operators
            #region two sequences have the same datatype
            // at first create 2 sequences by using Range()

            //var s1 = Enumerable.Range(0, 11);
            //var s2 = Enumerable.Range(5, 16); 
            #endregion

            #region Union
            ////var r = s1.Union(s2);

            ////foreach (var x in r)
            ////{
            ////    Console.Write($" {x} ");
            ////} 
            #endregion

            #region Concat
            //var r = s1.Concat(s2);

            //foreach (var x in r)
            //{
            //    Console.Write($" {x} ");
            //} 
            #endregion

            #region Intersect
            //var r = s1.Intersect(s2);

            //foreach (var x in r)
            //{
            //    Console.Write($" {x} ");
            //} 
            #endregion

            #region Except
            //var r = s1.Except(s2);

            //foreach (var x in r)
            //{
            //    Console.Write($" {x} ");
            //} 
            #endregion

            #region Distinct
            //List<int> Mylist = new List<int>() { 1, 2, 3, 4, 5, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 6, 7, 8, 9, 10 };


            //var r = Mylist.Distinct();

            //foreach (int i in r) 
            //    {
            //        Console.Write($" {i} ");
            //    }

            #endregion


            #endregion

            #region Quentifier Operator

            #region Any
            //var r = Listt.ProductsList.Any();
            //var r = Listt.ProductsList.Any(p => p.ProductID > 77);
            //Console.WriteLine(r); 
            #endregion

            #region All
            //var r = Listt.ProductsList.All(p => p.UnitsInStock > 0);
            //Console.WriteLine(r); 
            #endregion

            #region SequenceEqual
            //var s1 = Enumerable.Range(0, 560);
            //var s2 = Enumerable.Range(0, 560);

            //var k = s1.SequenceEqual(s2);
            //Console.WriteLine(k);
            #endregion



            #endregion

            #region Zip operator

            //int[] a1 = { 1, 2, 3, 4, 5 };

            //string[] a2 = { "Essam", "Alaa", "Omar", "Kassab" };

            //char[] a3 = { 'e', 'a', 'o', 'k' };

            //var r = a1.Zip(a2, a3);
            //var r2 = a1.Zip(a3);
            //var r3 = a2.Zip(a3, (a2, a3) => new { Yourname = a2, YourFirstChar = a3 });

            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine("**********");

            //foreach (var itemm in r2)
            //{
            //    Console.WriteLine(itemm);
            //}

            //Console.WriteLine("**********");

            //foreach (var itemmm in r3)
            //{
            //    Console.WriteLine(itemmm);
            //}


            #endregion

            #region Grouping operator

            //var result = Listt.ProductsList.GroupBy(p => p.Category);


            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //    foreach (var item2 in result)
            //        Console.WriteLine($"\t {item2.Key} ");
            //}


            //var result = from p in Listt.ProductsList
            //             group p by p.Category;


            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //    foreach (var item2 in result)
            //        Console.WriteLine($"\t {item2.Key} ");
            //}

            #endregion

            #region Partitioning operator

            //var r = Listt.ProductsList.Take(1);

            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}

            //var r = Listt.ProductsList.TakeLast(1);

            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}

            //var r = Listt.ProductsList.Skip(70);

            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}

            //var r = Listt.ProductsList.SkipLast(70);

            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}

            //int[] a = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, };

            //var r = a.SkipWhile(q => q < 3);

            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Let&Into

            #region Sequence
            //List<string> MyList = new List<string>() { "Essam", "Alaa", "Omar", "kassab" };

            #endregion

            #region Into
            //var r = from res in MyList
            //        select Regex.Replace(res, "[AEIOUaeiou]", string.Empty)
            //        into x
            //        where x.Length > 3
            //        select x; 
            #endregion

            #region Let
            //var r2 = from res in MyList
            //         let x = Regex.Replace(res, "[AEIOUaeiou]", string.Empty)
            //         where x.Length > 3
            //         select x;

            #endregion

            #endregion

        }
    }
}


