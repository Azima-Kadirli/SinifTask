namespace ArrayMethods
{
    public struct Point
    {
        public int X;
        public int Y;


        public double Length()
        {
            var result = Math.Sqrt(Y * Y + X * X);
            return result;
        }
    }
}
