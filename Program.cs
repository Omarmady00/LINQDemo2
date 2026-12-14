namespace LINQDemo2
{
    internal class Program
    {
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

            // Explain : A delegate is a type that represents references to methods with a particular parameter list and return type. When you instantiate a delegate, you can associate its instance with any method with a compatible signature and return type. You can invoke (or call) the method through the delegate instance.
            //--------------------------------------------------------------------------
            //Action Delegate : A delegate that has no return value and can take parameters in Generic case but no return value.



            #endregion


        }


    }
}
