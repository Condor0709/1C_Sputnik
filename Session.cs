namespace _1С_Спутник
{
    internal static class Session
    {
        public static int UserId { get; set; }
        public static string Name { get; set; } = string.Empty;
        public static string Surname { get; set; } = string.Empty;
        public static string Gender { get; set; } = string.Empty;
        public static string INN { get; set; } = string.Empty;
        public static string Company { get; set; } = string.Empty;

        public static int EmployeeId { get; set; }
        public static string EmployeeFio { get; set; } = string.Empty;

        public static string Role { get; set; } = string.Empty;

        public static bool IsAuthorized
        {
            get { return UserId > 0 || EmployeeId > 0 || Role == "Admin"; }
        }

        public static bool IsUser
        {
            get { return Role == "User"; }
        }

        public static bool IsEmployee
        {
            get { return Role == "Employee"; }
        }

        public static bool IsAdmin
        {
            get { return Role == "Admin"; }
        }

        public static void Clear()
        {
            UserId = 0;
            Name = string.Empty;
            Surname = string.Empty;
            Gender = string.Empty;
            INN = string.Empty;
            Company = string.Empty;

            EmployeeId = 0;
            EmployeeFio = string.Empty;

            Role = string.Empty;
        }
    }
}