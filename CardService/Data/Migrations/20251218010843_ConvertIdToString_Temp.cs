using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardService.Migrations
{
    /// <inheritdoc />
    public partial class ConvertIdToString_Temp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // add a nullable temp column
            migrationBuilder.AddColumn<string>(
                name: "TempId",
                table: "Cards",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: true);

            // populate TempId (4 chars from NEWID), loop to fix duplicates
            migrationBuilder.Sql(@"
                UPDATE Cards
                SET TempId = LEFT(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''), 4);
                ");
                            migrationBuilder.Sql(@"
                WHILE EXISTS (
                    SELECT TempId FROM Cards GROUP BY TempId HAVING COUNT(*) > 1
                )
                BEGIN
                    ;WITH dup AS (
                    SELECT Id, ROW_NUMBER() OVER (PARTITION BY TempId ORDER BY Id) rn
                    FROM Cards
                    )
                    UPDATE c
                    SET TempId = LEFT(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''), 4)
                    FROM Cards c
                    INNER JOIN dup d ON c.Id = d.Id
                    WHERE d.rn > 1;
                END
                ");
                            migrationBuilder.Sql(@"
                UPDATE Cards
                SET TempId = LEFT(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''), 4)
                WHERE TempId IS NULL;
                ");

            // drop PK, drop old Id, rename TempId -> Id
                migrationBuilder.DropPrimaryKey(name: "PK_Cards", table: "Cards");
                migrationBuilder.DropColumn(name: "Id", table: "Cards");
                migrationBuilder.RenameColumn(name: "TempId", table: "Cards", newName: "Id");
                migrationBuilder.AlterColumn<string>(
                    name: "Id",
                    table: "Cards",
                    type: "nvarchar(4)",
                    maxLength: 4,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(4)",
                    oldNullable: true);
                migrationBuilder.AddPrimaryKey(name: "PK_Cards", table: "Cards", column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(name: "PK_Cards", table: "Cards");
            migrationBuilder.AddColumn<Guid>(
                name: "OldId",
                table: "Cards",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");
            migrationBuilder.DropColumn(name: "Id", table: "Cards");
            migrationBuilder.RenameColumn(name: "OldId", table: "Cards", newName: "Id");
            migrationBuilder.AddPrimaryKey(name: "PK_Cards", table: "Cards", column: "Id");
        }
    }
}
