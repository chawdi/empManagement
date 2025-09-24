using System;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string StatusName { get; set; }
        public string DepName { get; set; }
        public string PostName { get; set; }
        public DateTime DateEmploy { get; set; }
        public DateTime? DateUneploy { get; set; }
        
        public bool IsFired => DateUneploy.HasValue;
    }
}
