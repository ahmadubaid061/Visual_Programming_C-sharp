using System;
namespace LambdaExpressionDemo
{
    public delegate void GreetingDelegate(string name0);
    
    class LambdaExpression
    {
        // public static  welcome(string str)
    // {
    //     Console.WriteLine("Welcome"+ str + "!");
    // } 
    // no need of this method we can directly write the logic in delegate initialization
        static void Main()
        {
            // 1- using old technique of passing function
            // GreetingDelegate GreatDel=LambdaExpression.welcome("Ubaid");
            //---------------------------------------------------------------------------
            // 2- using anonymous method 
            // GreetingDelegate GreatDel=delegate (string str){
            //      Console.WriteLine("Welcome"+ str + "!");
            // };
            //--------------------------------------------------------------------------
            // 3- using lambda expression "=>" to avoid the delegate keyword in anonymousb method
            GreetingDelegate GreatDel= (str) =>
                 Console.WriteLine("Welcome "+ str + " !");
            GreatDel("Ubaid");
            Console.ReadKey();
        }
     

    }
}