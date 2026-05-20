using System;
using System.Threading;

namespace GameStore.Common.Services
{
    public class MutexExample
    {
        private static Mutex mutex = new Mutex();

        public static void AccessResource(int threadNumber)
        {
            mutex.WaitOne();

            Console.WriteLine($"Thread {threadNumber} entered");

            Thread.Sleep(1000);

            Console.WriteLine($"Thread {threadNumber} exited");

            mutex.ReleaseMutex();
        }
    }
}