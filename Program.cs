using static D10.ListGenerators;

namespace LINQDemo2
{
    internal class Program
    {
        private static int x;

        static void Main(string[] args)
        {


            #region  Implicitly Typed Local Variables
            //var x = 22.5;   
            //Console.WriteLine(x.GetType());

            //x = "Omar";     //Compile Time Error
            //Console.WriteLine(x.GetType());
            #endregion

            #region Anonymous Type Immutable Objects
            //Employee e1 = new Employee() { Id = 1, Name = "Omar", Age = 24 };
            //var e2 = new { Id = 2, Name = "Ali"};
            //var e3 = new { Id = 3, Name = "Ahmed", Age = 30 };
            //Console.WriteLine(e2.GetType().Name);
            //Console.WriteLine(e3.GetType().Name);
            //if (e2.Equals(e3))
            //{
            //    Console.WriteLine("Equals");
            //}
            #endregion

            #region Extentoin Methods
            // Explain : Extention Method is a static method in Static Class that can be called as if it were an instance method on the extended type.

            //int x = 20;
            //int y = 30;
            //Console.WriteLine(x.Add(y));

            #endregion

            #region Delegate and Lambda Expression

            //// Explain : A delegate is a type that represents references to methods with a particular parameter list and return type. When you instantiate a delegate, you can associate its instance with any method with a compatible signature and return type. You can invoke (or call) the method through the delegate instance.
            ////--------------------------------------------------------------------------
            ////Action Delegate : A delegate that has no return value and can take parameters in Generic case but no return value And Action Delegate Can Carry 16 Parametar.
            //Action a1 =()=> Console.WriteLine("Hello Action Delegate");
            //a1.Invoke();

            //Action<int> a2 = (x)=> Console.WriteLine(x+15);
            //a2.Invoke(25);



            ////Func Delegate : A delegate that has a return value and can take parameters in Generic case and Func Delegate Can Carry 16 Parametar and the last parameter is the return type.
            //Func<int, double> f1 = (x) => { return 2.6; };

            ////Predicate Delegate : A delegate that has a return value of type bool and can take parameters in Generic case and Predicate Delegate Can Carry 16 Parametar.
            //Predicate<int> p1 = (x) => { return x > 0; };
            #endregion

            #region LINQ

            #region Example 1 : Where

            List<int> l1 = [10, 20, 30, 40, 50, 60, 70, 80, 90, 100];
            ////var res = Enumerable.Where(l1, x => x > 50);
            ////Flouent Sentax
            //var res = l1.Where(x => x > 50);
            //foreach (var items in res)
            //{
            //    Console.WriteLine(items);
            //}

            //Query Expression
            //var res2 = from item in l1
            //           where item > 50
            //           select item;
            //foreach(var items in res2)
            //{
            //    Console.WriteLine(items);
            //}



            //var res = ProductList.Where(e => e.UnitsInStock > 0);
            //foreach (var items in res)
            //{
            //    Console.WriteLine(items);
            //}

            #endregion

            #region Example 2 : Select

            //Fluent Sentax
            //var res = ProductList.Where(e => e.UnitsInStock > 0).Select(p => p.ProductName);
            //var res = ProductList.Where(e => e.UnitsInStock > 0).Select(p => new { Name = p.ProductName, ID = p.ProductID });
            //var res = ProductList.Where(a => a.UnitsInStock == 0).Select(a=>a);
            //foreach (var items in res)
            //{
            //    Console.WriteLine(items);
            //}



            //Query Expression

            //var res = from items in ProductList
            //          where items.UnitsInStock == 0
            //          select new{Name = items.ProductName, ID = items.ProductID};
            //foreach(var items in res)
            //{
            //    Console.WriteLine(items);
            //}


            #endregion


            #region Example 3 : OrderBy


            //Fluent Sentax

            //var res = ProductList.Where(e => e.UnitsInStock > 0)
            //    .OrderBy(p => p.ProductName.Length)
            //    .Select(a=> new { a.ProductName, a.UnitPrice});
            //foreach (var items in res)
            //{
            //    Console.WriteLine(items);
            //}


            //Query Expression

            //var res = from items in ProductList
            //          where items.UnitsInStock >0
            //          orderby items.UnitPrice descending , items.ProductName
            //    select new {Name = items.ProductName, Price = items.UnitPrice };
            #endregion

            #region Example 4 : Where with Index

            var res = ProductList
                .Where((p, i) => p.UnitsInStock > 0 && i > 5)
                .Select((p,i) => new {p.ProductName , Index = i});
            foreach (var items in res)
            {
                Console.WriteLine(items);
            }

            #endregion

            #endregion








        }


    }
}
