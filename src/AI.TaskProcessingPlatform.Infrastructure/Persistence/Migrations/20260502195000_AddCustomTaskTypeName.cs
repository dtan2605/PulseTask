using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AI.TaskProcessingPlatform.Infrastructure.Persistence.Migrations;

public partial class AddCustomTaskTypeName : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "CustomTypeName",
            table: "TaskItems",
            type: "varchar(100)",
            maxLength: 100,
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CustomTypeName",
            table: "TaskItems");
    }
}
