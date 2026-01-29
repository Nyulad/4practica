
namespace Creating
{
    public static class StringHelper
    {
        // Делает первую букву заглавной: id → Id
        public static string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
                
            return char.ToUpper(input[0]) + input.Substring(1);
        }
        
        // Делает первую букву маленькой: Id → id
        public static string ToCamelCase(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
                
            return char.ToLower(input[0]) + input.Substring(1);
        }
    }
}