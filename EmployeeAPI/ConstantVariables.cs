namespace EmployeeAPI
{
    public static class ConstantVariables
    {
        public static string Username { get; set; }
        public static string Password { get; set; }
        public static string Secret_key { get; private set; }
        public static bool IsProduction { get; private set; }

        public static void Load(IConfiguration configuration)
        {
            var section = configuration.GetSection("MyAppSettings");
            Username = section.GetValue<string>("Username");
            Password = section.GetValue<string>("Password");
            Secret_key = section.GetValue<string>("Secret_key");
            IsProduction = section.GetValue<bool>("IsProduction");
        }
    }

    
}
