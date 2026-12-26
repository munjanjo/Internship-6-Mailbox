using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mailbox.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Users",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "UserMails",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Mails",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Folders",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "LastName", "PasswordHash", "Role", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "admin@gmail.com", "Ivo", "Ivic", "$2b$11$G40Y5D44mCmZy2CC6yBJW.J6go./4iAe2MuxkcWf8QZy1AbtVRYuS", 1, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "ana@gmail.com", "Ana", "Horvat", "$2b$11$G40Y5D44mCmZy2CC6yBJW.J6go./4iAe2MuxkcWf8QZy1AbtVRYuS", 0, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "marko@gmail.com", "Marko", "Maric", "$2b$11$G40Y5D44mCmZy2CC6yBJW.J6go./4iAe2MuxkcWf8QZy1AbtVRYuS", 0, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Folders",
                columns: new[] { "Id", "CreatedAt", "Name", "Type", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Inbox", 0, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 1 },
                    { 2, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Poslano", 1, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 1 },
                    { 3, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Oznaceno", 2, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 1 },
                    { 4, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Smece", 3, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 1 },
                    { 5, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Inbox", 0, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 6, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Poslano", 1, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 7, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Oznaceno", 2, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 8, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Smece", 3, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 9, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Inbox", 0, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 10, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Poslano", 1, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 11, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Oznaceno", 2, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 12, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), "Smece", 3, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 }
                });

            migrationBuilder.InsertData(
                table: "Mails",
                columns: new[] { "Id", "CreatedAt", "SenderId", "Text", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2, "Bok Marko, jesi li poceo s projektom?", "Projekt", new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 12, 26, 11, 25, 0, 0, DateTimeKind.Utc), 3, "Jesam.", "Projekt", new DateTime(2026, 12, 26, 11, 25, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 12, 26, 12, 25, 0, 0, DateTimeKind.Utc), 2, "Super!", "Projekt", new DateTime(2026, 12, 26, 12, 25, 0, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2026, 12, 26, 13, 25, 0, 0, DateTimeKind.Utc), 3, "javi kad zavrsis.", "Projekt", new DateTime(2026, 12, 26, 13, 25, 0, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2026, 12, 26, 14, 25, 0, 0, DateTimeKind.Utc), 2, "Gotovo je.", "Projekt", new DateTime(2026, 12, 26, 14, 25, 0, 0, DateTimeKind.Utc) },
                    { 6, new DateTime(2026, 12, 26, 15, 25, 0, 0, DateTimeKind.Utc), 1, "Dobrodosli!", "Dobrodosli", new DateTime(2026, 12, 26, 15, 25, 0, 0, DateTimeKind.Utc) },
                    { 7, new DateTime(2026, 12, 26, 16, 25, 0, 0, DateTimeKind.Utc), 3, "U 5?", "Kava?", new DateTime(2026, 12, 26, 16, 25, 0, 0, DateTimeKind.Utc) },
                    { 8, new DateTime(2026, 12, 26, 17, 25, 0, 0, DateTimeKind.Utc), 2, "Moze", "Kava?", new DateTime(2026, 12, 26, 17, 25, 0, 0, DateTimeKind.Utc) },
                    { 9, new DateTime(2026, 12, 26, 18, 25, 0, 0, DateTimeKind.Utc), 1, "Promijeni lozinku.", "Lozinka", new DateTime(2026, 12, 26, 18, 25, 0, 0, DateTimeKind.Utc) },
                    { 10, new DateTime(2026, 12, 26, 19, 25, 0, 0, DateTimeKind.Utc), 2, "Kad je sastanak?", "Sastanak", new DateTime(2026, 12, 26, 19, 25, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "UserMails",
                columns: new[] { "Id", "CreatedAt", "FolderId", "IsDeleted", "IsFlagged", "IsRead", "IsSender", "MailId", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 6, false, false, true, true, 1, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 2, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 9, false, false, true, false, 1, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 3, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 10, false, false, true, true, 2, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 4, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 5, false, false, true, false, 2, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 5, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 6, false, false, true, true, 3, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 6, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 9, false, false, true, false, 3, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 7, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 10, false, false, true, true, 4, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 8, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 5, false, false, true, false, 4, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 9, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 6, false, false, true, true, 5, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 10, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 9, false, false, false, false, 5, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 11, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2, false, false, true, true, 6, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 1 },
                    { 12, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 5, false, true, true, false, 6, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 13, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 12, false, false, true, false, 6, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 14, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 10, false, false, true, true, 7, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 15, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 5, false, false, true, false, 7, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 16, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 6, false, false, true, true, 8, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 17, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 9, false, false, false, false, 8, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 18, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2, false, false, true, true, 9, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 1 },
                    { 19, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 9, false, true, false, false, 9, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 3 },
                    { 20, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 6, false, false, true, true, 10, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 2 },
                    { 21, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 1, false, false, false, false, 10, new DateTime(2026, 12, 26, 10, 25, 0, 0, DateTimeKind.Utc), 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "UserMails",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Folders",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Mails",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Mails",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Mails",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Mails",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Mails",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Mails",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Mails",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Mails",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Mails",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Mails",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Users",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "UserMails",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Mails",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Folders",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
        }
    }
}
