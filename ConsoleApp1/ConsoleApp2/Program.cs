namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Action showTime = CurentTime;
            Action showDate= CurentDate;
            Action showDayOfWeek = CurentDayOfWeek;
            Func<double, double, double> triangleArea = TriangleArea;
            Func<double, double, double> rectangleArea = RectangleArea;
            showTime();
            showDate();
            showDayOfWeek();
            Console.WriteLine(triangleArea(10, 20));
            Console.WriteLine(rectangleArea(10, 20));
        }
        static void CurentTime()
        {
            Console.WriteLine(DateTime.Now.ToShortTimeString());
        }
        static void CurentDate()
        {
            Console.WriteLine(DateTime.Now.ToShortDateString());
        }
        static void CurentDayOfWeek()
        {
            Console.WriteLine(DateTime.Now.DayOfWeek);
        }
        static double TriangleArea(double a, double b)
        {
            return 05 * a * b;
        }
        static double RectangleArea(double a, double b)
        {
            return a * b;
        }


    }
    

}
