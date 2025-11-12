using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.ComponentModel;

namespace EmployeesCh12.Models
{
    public class DepartmentLocation
    {
        //Composite Primary key and  Foreign key for department
        [DisplayName("Department ID")]
        public int DepartmentID { get; set; }
        //Composite Primary key and Foreign key for Location
        [DisplayName("Location ID")]
        public int LocationID { get; set; }

        //navigation properties
        public Department? Department { get; set; } = null!;
        public Location? Location { get; set; } = null!;
    }
}
