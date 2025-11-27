using System;
using System.Runtime.InteropServices;

namespace MouseJiggler
{
    internal class Program
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        private static void Main(string[] args)
        {
            Console.WriteLine("Pressione Ctrl + C para encerrar.\n");
            while (true)
            {
                if (GetCursorPos(out POINT actualPos))
                {
                    int x = actualPos.X;
                    int y = actualPos.Y;
                    SetCursorPos(x + 1, y);
                    Thread.Sleep(100);
                    SetCursorPos(x, y);
                }
                Thread.Sleep(40000);
            }
        }
    }
}
