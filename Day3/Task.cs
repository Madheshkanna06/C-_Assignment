
namespace Day3;

static class IntExtensionC_14
{
    extension(int N)
    {
        public bool IsEven()
        {
            return N % 2 == 0;
        }

        public int Square()
        {
            return N * N;
        }
        public bool IsPositive=>N>0?true:false;
    }
    extension(int)
    {
        public static int RandomXI()
        {
            return new Random().Next(11);
        }
    }
}

// static class IntExtenstion
// {
//     static public bool IsEven(this int n)
//     {
//         return n % 2 == 0;
//     }
//      static public int Square(this int n)
//     {
//         return n * n;
//     }
    
// }