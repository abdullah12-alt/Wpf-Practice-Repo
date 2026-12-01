    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    #nullable disable

    namespace StudentRegistration.Api.Migrations
    {
        /// <inheritdoc />
        public partial class FixEnrollmentDateType : Migration
        {
            /// <inheritdoc />
            protected override void Up(MigrationBuilder migrationBuilder)
            {
                migrationBuilder.AlterColumn<DateTime>(
                    name: "EnrollmentDate",
                    table: "Students",
                    type: "datetime2",
                    nullable: false,
                    oldClrType: typeof(DateOnly),
                    oldType: "date");
            }

            /// <inheritdoc />
            protected override void Down(MigrationBuilder migrationBuilder)
            {
                migrationBuilder.AlterColumn<DateOnly>(
                    name: "EnrollmentDate",
                    table: "Students",
                    type: "date",
                    nullable: false,
                    oldClrType: typeof(DateTime),
                    oldType: "datetime2");
            }
        }
    }
