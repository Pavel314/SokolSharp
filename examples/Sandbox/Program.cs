using SokolSharp.Native;

namespace Sandbox
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var v = new CBool(1);
            Console.WriteLine(v.ToString());
        }
    }
}
