class Program
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Department { get; set; }
        public double Salary { get; set; }
    }
    public class EmployeeDto
    {
        public string Name { get; set; } // Lấy từ FullName
        public string Department { get; set; }
        public string FormattedSalary { get; set; } // Ví dụ: "25,000,000 VNĐ"
    }
    static void Main(string[] args)
    {
     
        // Dữ liệu mẫu (Copy đoạn này vào hàm Main)
        List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, FullName = "Nguyễn Văn A", Age = 24, Department = "IT", Salary = 15000000 },
            new Employee { Id = 2, FullName = "Trần Thị B", Age = 28, Department = "HR", Salary = 18000000 },
            new Employee { Id = 3, FullName = "Lê Văn C", Age = 26, Department = "IT", Salary = 25000000 },
            new Employee { Id = 4, FullName = "Phạm Thị D", Age = 30, Department = "IT", Salary = 30000000 },
            new Employee { Id = 5, FullName = "Hoàng Văn E", Age = 22, Department = "Marketing", Salary = 12000000 }
        };
        
        var list = employees
            .Where(e => e.Department == "IT" && e.Age >= 25)
            .OrderByDescending(e => e.Salary)
            .Select(x => new EmployeeDto
            {
                Name = x.FullName,
                Department = x.Department,
                FormattedSalary = x.Salary.ToString("N0") + "VND"
            })
            .ToList();
        foreach (var item in list)
        {
            Console.WriteLine($"Name: {item.Name}, Department: {item.Department}, Salary: {item.FormattedSalary}");
        }
    }
}