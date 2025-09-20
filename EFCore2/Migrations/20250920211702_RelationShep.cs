using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreDemo.Migrations
{
    /// <inheritdoc />
    public partial class AddingRelationsbetweenTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "students",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "instructors",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ManagerId",
                table: "departments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TopicId",
                table: "courses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_students_DepartmentId",
                table: "students",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Stud_Course_CourseId",
                table: "Stud_Course",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_instructors_DepartmentId",
                table: "instructors",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_departments_ManagerId",
                table: "departments",
                column: "ManagerId",
                unique: true,
                filter: "[ManagerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_courses_TopicId",
                table: "courses",
                column: "TopicId");

            migrationBuilder.CreateIndex(
                name: "IX_Course_inst_InstructorId",
                table: "Course_inst",
                column: "InstructorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Course_inst_courses_CourseId",
                table: "Course_inst",
                column: "CourseId",
                principalTable: "courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Course_inst_instructors_InstructorId",
                table: "Course_inst",
                column: "InstructorId",
                principalTable: "instructors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_courses_Topics_TopicId",
                table: "courses",
                column: "TopicId",
                principalTable: "Topics",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_departments_instructors_ManagerId",
                table: "departments",
                column: "ManagerId",
                principalTable: "instructors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_instructors_departments_DepartmentId",
                table: "instructors",
                column: "DepartmentId",
                principalTable: "departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Stud_Course_courses_CourseId",
                table: "Stud_Course",
                column: "CourseId",
                principalTable: "courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Stud_Course_students_StudentId",
                table: "Stud_Course",
                column: "StudentId",
                principalTable: "students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_students_departments_DepartmentId",
                table: "students",
                column: "DepartmentId",
                principalTable: "departments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Course_inst_courses_CourseId",
                table: "Course_inst");

            migrationBuilder.DropForeignKey(
                name: "FK_Course_inst_instructors_InstructorId",
                table: "Course_inst");

            migrationBuilder.DropForeignKey(
                name: "FK_courses_Topics_TopicId",
                table: "courses");

            migrationBuilder.DropForeignKey(
                name: "FK_departments_instructors_ManagerId",
                table: "departments");

            migrationBuilder.DropForeignKey(
                name: "FK_instructors_departments_DepartmentId",
                table: "instructors");

            migrationBuilder.DropForeignKey(
                name: "FK_Stud_Course_courses_CourseId",
                table: "Stud_Course");

            migrationBuilder.DropForeignKey(
                name: "FK_Stud_Course_students_StudentId",
                table: "Stud_Course");

            migrationBuilder.DropForeignKey(
                name: "FK_students_departments_DepartmentId",
                table: "students");

            migrationBuilder.DropIndex(
                name: "IX_students_DepartmentId",
                table: "students");

            migrationBuilder.DropIndex(
                name: "IX_Stud_Course_CourseId",
                table: "Stud_Course");

            migrationBuilder.DropIndex(
                name: "IX_instructors_DepartmentId",
                table: "instructors");

            migrationBuilder.DropIndex(
                name: "IX_departments_ManagerId",
                table: "departments");

            migrationBuilder.DropIndex(
                name: "IX_courses_TopicId",
                table: "courses");

            migrationBuilder.DropIndex(
                name: "IX_Course_inst_InstructorId",
                table: "Course_inst");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "students");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "instructors");

            migrationBuilder.DropColumn(
                name: "ManagerId",
                table: "departments");

            migrationBuilder.DropColumn(
                name: "TopicId",
                table: "courses");
        }
    }
}