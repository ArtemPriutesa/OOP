using System;

class Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Rectangle
{
    private int topLeftX;
    private int topLeftY;
    private int bottomRightX;
    private int bottomRightY;

    public Rectangle(int topLeftX, int topLeftY, int bottomRightX, int bottomRightY)
    {
        this.topLeftX = topLeftX;
        this.topLeftY = topLeftY;
        this.bottomRightX = bottomRightX;
        this.bottomRightY = bottomRightY;
    }

    public bool Contains(Point p)
    {
        return p.X >= topLeftX && p.X <= bottomRightX &&
               p.Y >= topLeftY && p.Y <= bottomRightY;
    }
}

class Program
{
    static void Main()
    {
        // Зчитуємо координати прямокутника
        string[] rectCoords = Console.ReadLine().Split();
        int topLeftX = int.Parse(rectCoords[0]);
        int topLeftY = int.Parse(rectCoords[1]);
        int bottomRightX = int.Parse(rectCoords[2]);
        int bottomRightY = int.Parse(rectCoords[3]);

        Rectangle rect = new Rectangle(topLeftX, topLeftY, bottomRightX, bottomRightY);

        // Зчитуємо кількість точок
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            string[] pointCoords = Console.ReadLine().Split();
            int x = int.Parse(pointCoords[0]);
            int y = int.Parse(pointCoords[1]);

            Point p = new Point(x, y);
            Console.WriteLine(rect.Contains(p));
        }
    }
}
