using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Csharp13ConsoleApp
{
    internal class MyResource
    {
        //private object _lockObjectLegacy = new object();


        //public void UseResourceLegacy()
        //{
        //    lock (_lockObjectLegacy)
        //    {
        //        Console.WriteLine("C# 12: Inside the lock (using object)");
        //        Thread.Sleep(100); // Simulate work
        //    }
        //}

        // C# 13: Using the new Lock type
        private Lock _lockModern = new Lock();


        public void UseResourceModern()
        {
            using (_lockModern.EnterScope()) // C# 13: Using the new Lock type
            {
                Console.WriteLine("C# 13: Inside the lock (using Lock type)");
                Thread.Sleep(100); // Simulate work
            }
        }
    }
}
