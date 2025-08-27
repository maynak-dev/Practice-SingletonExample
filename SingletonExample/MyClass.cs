using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonExample
{
    sealed class MyClass
    {
        private MyClass() {}
        private static MyClass instance;
        private static object instanceLock = new object(); //lock object for thread safety.Singleton is failed in multithreaded environment without lock.
        public static MyClass GetInstance()  //Global access point
        {
            if (instance == null)
            {
                lock (instanceLock) //lock to ensure that only one thread can access this block at a time
                {
                    if (instance == null)
                    {
                        instance = new MyClass();
                    }
                }
            }
            return instance;
        }
    }
}
