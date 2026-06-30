using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddDescriptionFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<string>(
        name: "Description",
        table: "TbRestaurant",
        type: "nvarchar(max)",
        nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "TbMenuItem",
                type: "nvarchar(max)",
                nullable: true);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropColumn(
       name: "Description",
       table: "TbRestaurant");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "TbMenuItem");

        }
    }
}
