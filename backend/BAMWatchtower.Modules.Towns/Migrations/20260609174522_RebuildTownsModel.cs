using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BAMWatchtower.Modules.Towns.Migrations
{
    /// <inheritdoc />
    public partial class RebuildTownsModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "towns");

            migrationBuilder.CreateTable(
                name: "ConstructionDefinitions",
                schema: "towns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Icon = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MaxLevel = table.Column<int>(type: "integer", nullable: false),
                    IsWonder = table.Column<bool>(type: "boolean", nullable: false),
                    LastSyncedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConstructionDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MapBuildingDefinitions",
                schema: "towns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Icon = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MinDistance = table.Column<int>(type: "integer", nullable: false),
                    MaxDistance = table.Column<int>(type: "integer", nullable: false),
                    MaxCampers = table.Column<int>(type: "integer", nullable: false),
                    CampingBonus = table.Column<int>(type: "integer", nullable: false),
                    IsExplorable = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    LastSyncedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapBuildingDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                schema: "towns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Pseudo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AvatarUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    LastSyncedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Towns",
                schema: "towns",
                columns: table => new
                {
                    MyHordesTownId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Season = table.Column<int>(type: "integer", nullable: false),
                    Day = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Size = table.Column<int>(type: "integer", nullable: true),
                    ExploredCells = table.Column<int>(type: "integer", nullable: false),
                    ExplorationPercent = table.Column<double>(type: "double precision", nullable: true),
                    LastSyncedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Towns", x => x.MyHordesTownId);
                });

            migrationBuilder.CreateTable(
                name: "TownCitizens",
                schema: "towns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TownId = table.Column<int>(type: "integer", nullable: false),
                    PlayerId = table.Column<int>(type: "integer", nullable: false),
                    Job = table.Column<int>(type: "integer", nullable: false),
                    DeathDay = table.Column<int>(type: "integer", nullable: true),
                    DeathType = table.Column<int>(type: "integer", nullable: true),
                    IsBanished = table.Column<bool>(type: "boolean", nullable: false),
                    LastSyncedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TownCitizens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TownCitizens_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalSchema: "towns",
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TownCitizens_Towns_TownId",
                        column: x => x.TownId,
                        principalSchema: "towns",
                        principalTable: "Towns",
                        principalColumn: "MyHordesTownId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TownConstructions",
                schema: "towns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TownId = table.Column<int>(type: "integer", nullable: false),
                    ConstructionDefinitionId = table.Column<int>(type: "integer", nullable: false),
                    Day = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TownConstructions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TownConstructions_ConstructionDefinitions_ConstructionDefin~",
                        column: x => x.ConstructionDefinitionId,
                        principalSchema: "towns",
                        principalTable: "ConstructionDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TownConstructions_Towns_TownId",
                        column: x => x.TownId,
                        principalSchema: "towns",
                        principalTable: "Towns",
                        principalColumn: "MyHordesTownId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TownMapBuildings",
                schema: "towns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TownId = table.Column<int>(type: "integer", nullable: false),
                    X = table.Column<int>(type: "integer", nullable: false),
                    Y = table.Column<int>(type: "integer", nullable: false),
                    DefinitionId = table.Column<int>(type: "integer", nullable: false),
                    RemainingDigs = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TownMapBuildings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TownMapBuildings_MapBuildingDefinitions_DefinitionId",
                        column: x => x.DefinitionId,
                        principalSchema: "towns",
                        principalTable: "MapBuildingDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TownMapBuildings_Towns_TownId",
                        column: x => x.TownId,
                        principalSchema: "towns",
                        principalTable: "Towns",
                        principalColumn: "MyHordesTownId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TownCitizens_PlayerId",
                schema: "towns",
                table: "TownCitizens",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_TownCitizens_TownId_PlayerId",
                schema: "towns",
                table: "TownCitizens",
                columns: new[] { "TownId", "PlayerId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TownConstructions_ConstructionDefinitionId",
                schema: "towns",
                table: "TownConstructions",
                column: "ConstructionDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_TownConstructions_TownId_ConstructionDefinitionId_Day",
                schema: "towns",
                table: "TownConstructions",
                columns: new[] { "TownId", "ConstructionDefinitionId", "Day" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TownMapBuildings_DefinitionId",
                schema: "towns",
                table: "TownMapBuildings",
                column: "DefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_TownMapBuildings_TownId_X_Y",
                schema: "towns",
                table: "TownMapBuildings",
                columns: new[] { "TownId", "X", "Y" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TownCitizens",
                schema: "towns");

            migrationBuilder.DropTable(
                name: "TownConstructions",
                schema: "towns");

            migrationBuilder.DropTable(
                name: "TownMapBuildings",
                schema: "towns");

            migrationBuilder.DropTable(
                name: "Players",
                schema: "towns");

            migrationBuilder.DropTable(
                name: "ConstructionDefinitions",
                schema: "towns");

            migrationBuilder.DropTable(
                name: "MapBuildingDefinitions",
                schema: "towns");

            migrationBuilder.DropTable(
                name: "Towns",
                schema: "towns");
        }
    }
}
