using System;

namespace DelegatesAndEvents
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            CustomDelegateAndMulticast.Execute();

        
             BuiltInDelegatesAndClosures.Execute(); 
             ButtonEventsAndArgs.Execute();        
             GenericsAndCustomLINQ.Execute();      

            Console.ReadLine();
        }
    }
}