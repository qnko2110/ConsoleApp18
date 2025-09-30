using System;

namespace ConsoleApp18
{
    class Program
    {
        static void Main(string[] args)
        {
           Rectangle firstRect = new Rectangle();
            Console.Write("height=");
            firstRect.Height = Convert.ToDouble(Console.ReadLine());
            Console.Write("width=");
            firstRect.Width = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("The area is", firstRect.Area);
            Rectangle secondRect = new Rectangle();
            Console.Write("height=");
            secondRect.Height = Convert.ToDouble(Console.ReadLine());
            Console.Write("width=");
            secondRect.Width = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("The area is", secondRect.Area);
            if (firstRect.Area  > secondRect.Area)
            {
                Console.Write("first Rectangle is bigger.");
            } 
            else
            {
                Console.Write("second Rectangle is bigger");
            }
        }
    }
    class Rectangle
    {
        private double height;
        private double width;

        public Rectangle(double h, double w)
        {
            height = h;
            width  = w;
        }
        public Rectangle()
        {
            height = 0.0;
            width = 0.0;
        }
        public double Height 
        {
            set
            {
                height = value;
            }
        }
        public double Width
        {
            set
            {
                width = value;
            }
        }
        public double Area
        {
            get
            {
                return height * width;
            }
        }
           
    }
}
