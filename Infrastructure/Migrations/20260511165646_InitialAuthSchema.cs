using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialAuthSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbRole",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbRole", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbSoftware",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbSoftware", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbUser",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ColaboradorId = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordSalt = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbUser", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbPermission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    SoftwareId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbPermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbPermission_TbSoftware_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "TbSoftware",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbAuthLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<int>(type: "int", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Metadata = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbAuthLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbAuthLog_TbUser_UserId",
                        column: x => x.UserId,
                        principalTable: "TbUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbRefreshToken",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeviceInfo = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbRefreshToken", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbRefreshToken_TbUser_UserId",
                        column: x => x.UserId,
                        principalTable: "TbUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbUserRole",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    SoftwareId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbUserRole", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbUserRole_TbRole_RoleId",
                        column: x => x.RoleId,
                        principalTable: "TbRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbUserRole_TbSoftware_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "TbSoftware",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbUserRole_TbUser_UserId",
                        column: x => x.UserId,
                        principalTable: "TbUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbUserSoftwareAccess",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SoftwareId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbUserSoftwareAccess", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbUserSoftwareAccess_TbSoftware_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "TbSoftware",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbUserSoftwareAccess_TbUser_UserId",
                        column: x => x.UserId,
                        principalTable: "TbUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbRolePermission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbRolePermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbRolePermission_TbPermission_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "TbPermission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbRolePermission_TbRole_RoleId",
                        column: x => x.RoleId,
                        principalTable: "TbRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbUserPermission",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    Granted = table.Column<bool>(type: "bit", nullable: false),
                    SoftwareId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbUserPermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbUserPermission_TbPermission_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "TbPermission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbUserPermission_TbSoftware_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "TbSoftware",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbUserPermission_TbUser_UserId",
                        column: x => x.UserId,
                        principalTable: "TbUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbAuthLog_UserId",
                table: "TbAuthLog",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TbPermission_Code",
                table: "TbPermission",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbPermission_SoftwareId",
                table: "TbPermission",
                column: "SoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_TbRefreshToken_Token",
                table: "TbRefreshToken",
                column: "Token");

            migrationBuilder.CreateIndex(
                name: "IX_TbRefreshToken_UserId",
                table: "TbRefreshToken",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TbRole_Name",
                table: "TbRole",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbRolePermission_PermissionId",
                table: "TbRolePermission",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_TbRolePermission_RoleId_PermissionId",
                table: "TbRolePermission",
                columns: new[] { "RoleId", "PermissionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbSoftware_Code",
                table: "TbSoftware",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbUser_Email",
                table: "TbUser",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_TbUser_Username",
                table: "TbUser",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbUserPermission_PermissionId",
                table: "TbUserPermission",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_TbUserPermission_SoftwareId",
                table: "TbUserPermission",
                column: "SoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_TbUserPermission_UserId",
                table: "TbUserPermission",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TbUserRole_RoleId",
                table: "TbUserRole",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_TbUserRole_SoftwareId",
                table: "TbUserRole",
                column: "SoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_TbUserRole_UserId_RoleId_SoftwareId",
                table: "TbUserRole",
                columns: new[] { "UserId", "RoleId", "SoftwareId" });

            migrationBuilder.CreateIndex(
                name: "IX_TbUserSoftwareAccess_SoftwareId",
                table: "TbUserSoftwareAccess",
                column: "SoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_TbUserSoftwareAccess_UserId_SoftwareId",
                table: "TbUserSoftwareAccess",
                columns: new[] { "UserId", "SoftwareId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbAuthLog");

            migrationBuilder.DropTable(
                name: "TbRefreshToken");

            migrationBuilder.DropTable(
                name: "TbRolePermission");

            migrationBuilder.DropTable(
                name: "TbUserPermission");

            migrationBuilder.DropTable(
                name: "TbUserRole");

            migrationBuilder.DropTable(
                name: "TbUserSoftwareAccess");

            migrationBuilder.DropTable(
                name: "TbPermission");

            migrationBuilder.DropTable(
                name: "TbRole");

            migrationBuilder.DropTable(
                name: "TbUser");

            migrationBuilder.DropTable(
                name: "TbSoftware");
        }
    }
}
