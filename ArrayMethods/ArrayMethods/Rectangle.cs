namespace ArrayMethods
{
    public class Rectangle : IShape
    {
        public double Height { get; set; }
        public double Width { get; set; }
        public Rectangle(double height, double width)
        {
            Height = height;
            Width = width;
        }
        public double Area()
        {
            return Height * Width;
        }

        public double Perimeter()
        {
            return 2*(Width+Height);
        }
    }
}
