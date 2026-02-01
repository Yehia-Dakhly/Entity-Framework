using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mapping.Migrations
{
    /// <inheritdoc />
    public partial class RunSqlScriptForCreatingView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder
                .Sql(@"create view EmployeeDepartmentView 
                    with Encryption
                    as 
	                    select E.EmpId EmployeeId, E.EmpName EmployeeName, D.DeptId DepartmentId, D.DepartmentName
	                    from Departments D, Employees E
	                    where D.DeptId = E.DepartmentId");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"drop view EmployeeDepartmentView");
        }
    }
}
