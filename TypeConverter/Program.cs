namespace Creating
{
    public static class TypeConverter
    {
        public static string ConvertType(string type)
        {
            return type.ToLower() switch
            {
                "int" => "int",
                "real" => "double",
                "bool" => "bool",
                "string" => "string",
                _ => "object"
            };
        }
    }
}