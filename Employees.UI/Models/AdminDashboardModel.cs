namespace Employees.UI.Models
{
    public class AdminDashboardModel
    {
        public int TotalEmployees { get; set; }

        public int TotalHR { get; set; }

        public int TotalTechnical { get; set; }

        public int TotalManagers { get; set; }
    }




    public class AdminDashboardPerson
    {
        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string? Department { get; set; }
    }

}

