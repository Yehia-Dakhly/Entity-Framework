using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapping.Entities
{
    // EF Suppotrs 4 Ways For Mapping Classes To Database [Tables | Views]
    // 1. By Convention (Default Behaviour)
    // 2. Data Annotation (Set Of Attributes Used For Data Validation)
    // 3. Fluent APIs (Composite PK, Default Value, Don't Have Source Code)
    // 4. Configuration Class Per Entity (Organization To 3rd Way)
    // Entity, Model, Domain Model
    // POCO Class => [Plain OLD CLR Object] -> no Functionalities in it, Attributes to Columns 
    #region Mapping By Convention
    //internal class Employee
    //{
    //    public int Id { get; set; } // Public Numeric Property Named As {Id | EmployeeId} => PK {Identity Constraint(1,1)}
    //    public string? EmpName { get; set; } // Reference : Allow NULL [Optional] // .net 5
    //                                      // Reference : Not Allow NULL [Required] // .net 6
    //                                      // Nullable<String> : Allow NULL [Optional] // .net 6
    //                                      // nvarchar(Max)
    //    public decimal Salary { get; set; } // Value Type : Not Allow Null [Required]
    //                                        // decimal (18, 2)
    //    public int? Age { get; set; } // Nullable<int> : Allow NULL [Optional]
    //                                  // Int
    //    //public string Address { get; set; }
    //} 
    #endregion

    public class Employee : IComparable<Employee>
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Indentity(1, 1)
        public int EmpId { get; set; }
        [Required]
        [Column(TypeName = "varchar")] // varchar(max)
        [MaxLength(50)]
        [StringLength(50, MinimumLength = 10)]
        public string? EmpName { get; set; }
        //[Column(TypeName = "Money")]
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        [Range(22, 60)]
        public int? Age { get; set; }
        //[DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string Email { get; set; }
        //[DataType(DataType.PhoneNumber)]
        [Phone]
        public string PhoneNumber { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public string Address { get; set; }
        [ForeignKey("Department")] // أكتر من اسم + أكتر من علاقة
        public int? DepartmentId { get; set; }
        [InverseProperty("Employees")]
        public virtual Department Department { get; set; }

        public int CompareTo(Employee? other)
        => this.Salary.CompareTo(other?.Salary);
        // Navigational Property => One
    }
}
