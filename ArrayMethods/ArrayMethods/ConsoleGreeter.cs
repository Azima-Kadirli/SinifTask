namespace ArrayMethods
{
    public class ConsoleGreeter : IGreeter
    {
        public string Greet(string name)
        {
            var result = $"Hello,{name}!";
            return result ;
        }
    }
}
