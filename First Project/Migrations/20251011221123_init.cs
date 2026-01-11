using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace First_Project.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Degree = table.Column<int>(type: "int", nullable: false),
                    Mindegree = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentID = table.Column<int>(type: "int", nullable: false),
                    Hours = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_Departments_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Trainees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Grade = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trainees_Departments_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Instructors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salary = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentID = table.Column<int>(type: "int", nullable: false),
                    CourseID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instructors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Instructors_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Instructors_Departments_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "creResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Degree = table.Column<int>(type: "int", nullable: false),
                    TraineeID = table.Column<int>(type: "int", nullable: false),
                    CourseID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_creResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_creResults_Courses_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_creResults_Trainees_TraineeID",
                        column: x => x.TraineeID,
                        principalTable: "Trainees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Manager", "Name" },
                values: new object[,]
                {
                    { 1, "Dr. Ahmed ", "Computer Science" },
                    { 2, "Dr. Mohamed", "Information Systems" },
                    { 3, "Dr. Christeen", "Backend Tool" },
                    { 4, "Dr. Sara ", "Forntend Tool" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Degree", "DepartmentID", "Hours", "Mindegree", "Name" },
                values: new object[,]
                {
                    { 1, 100, 1, 54, "60", "C# Programming" },
                    { 2, 100, 2, 54, "50", "Database Systems" },
                    { 3, 100, 3, 54, "60", "MVC" },
                    { 4, 100, 4, 48, "50", "Client Side" },
                    { 5, 100, 1, 42, "60", "OOP" },
                    { 6, 100, 4, 30, "50", "Angular" },
                    { 7, 100, 3, 18, "60", "API" }
                });

            migrationBuilder.InsertData(
                table: "Trainees",
                columns: new[] { "Id", "Address", "DepartmentID", "Grade", "Image", "Name" },
                values: new object[,]
                {
                    { 1, "Cairo", 1, 90, "trainee1.jpg", "Khaled Hazem" },
                    { 2, "Assiut", 1, 85, "trainee2.jpg", "Sara Mohamed" },
                    { 3, "Alexandria", 2, 70, "trainee3.jpg", "Ahmed Yasser" },
                    { 4, "Cairo", 2, 75, "trainee4.jpg", "Mona Tarek" },
                    { 5, "Assiut", 3, 88, "trainee5.jpg", "Omar Khaled" },
                    { 6, "Cairo", 3, 92, "trainee6.jpg", "Nourhan Adel" },
                    { 7, "Mansoura", 4, 81, "trainee7.jpg", "Mahmoud Hassan" },
                    { 8, "Assiut", 4, 77, "trainee8.jpg", "Eman Ibrahim" },
                    { 9, "Cairo", 1, 68, "trainee9.jpg", "Ali Fathy" },
                    { 10, "Alexandria", 2, 95, "trainee10.jpg", "Laila Hossam" }
                });

            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "Id", "Address", "CourseID", "DepartmentID", "Image", "Name", "Salary" },
                values: new object[,]
                {
                    { 1, "Cairo", 1, 1, "hazem.jpg", "Hazem lotfy", 30000 },
                    { 2, "Cairo", 2, 2, "Mohamed.jpg", "Mohamed", 8000 },
                    { 3, "Cairo", 3, 3, "Ali.jpg", " Ali", 8000 },
                    { 4, "Cairo", 4, 4, "Mohsen.jpg", "Mohsen", 8000 },
                    { 5, "Cairo", 5, 1, "mourad.jpg", "mourad", 8000 },
                    { 6, "Cairo", 6, 4, "Mazen.jpg", "Mazen", 8000 },
                    { 7, "Cairo", 7, 3, "Shehab.jpg", "Shehab", 8000 }
                });

            migrationBuilder.InsertData(
                table: "creResults",
                columns: new[] { "Id", "CourseID", "Degree", "TraineeID" },
                values: new object[,]
                {
                    { 1, 1, 95, 1 },
                    { 2, 5, 88, 1 },
                    { 3, 2, 70, 2 },
                    { 4, 3, 82, 2 },
                    { 5, 4, 76, 3 },
                    { 6, 6, 60, 4 },
                    { 7, 1, 85, 5 },
                    { 8, 7, 93, 6 },
                    { 9, 2, 78, 7 },
                    { 10, 3, 89, 8 },
                    { 11, 4, 91, 9 },
                    { 12, 6, 68, 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_DepartmentID",
                table: "Courses",
                column: "DepartmentID");

            migrationBuilder.CreateIndex(
                name: "IX_creResults_CourseID",
                table: "creResults",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_creResults_TraineeID",
                table: "creResults",
                column: "TraineeID");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_CourseID",
                table: "Instructors",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_DepartmentID",
                table: "Instructors",
                column: "DepartmentID");

            migrationBuilder.CreateIndex(
                name: "IX_Trainees_DepartmentID",
                table: "Trainees",
                column: "DepartmentID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "creResults");

            migrationBuilder.DropTable(
                name: "Instructors");

            migrationBuilder.DropTable(
                name: "Trainees");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
