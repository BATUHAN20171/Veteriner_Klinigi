using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Veteriner_Kliniği.Veri.Migrations
{
    /// <inheritdoc />
    public partial class İlk_Kurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    soyad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    kayıt_tarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    mcp_anahtar_özeti = table.Column<string>(type: "TEXT", nullable: true),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "hizmetler",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ad = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    açıklama = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    süre_dakika = table.Column<int>(type: "INTEGER", nullable: false),
                    ücret = table.Column<double>(type: "REAL", nullable: false),
                    aktif_mi = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hizmetler", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "klinikler",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    adres = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true),
                    telefon = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    e_posta = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_klinikler", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "uzmanlıklar",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ad = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_uzmanlıklar", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "evcil_hayvanlar",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ad = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    tür = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    ırk = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    doğum_tarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    kilo = table.Column<double>(type: "REAL", nullable: false),
                    cinsiyet = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true),
                    fotoğraf_yolu = table.Column<string>(type: "TEXT", nullable: true),
                    sahip_id = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evcil_hayvanlar", x => x.id);
                    table.ForeignKey(
                        name: "FK_evcil_hayvanlar_AspNetUsers_sahip_id",
                        column: x => x.sahip_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "veterinerler",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    soyad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    unvan = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    telefon = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    özgeçmiş = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    kullanıcı_id = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_veterinerler", x => x.id);
                    table.ForeignKey(
                        name: "FK_veterinerler_AspNetUsers_kullanıcı_id",
                        column: x => x.kullanıcı_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "çalışma_saatleri",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    klinik_id = table.Column<int>(type: "INTEGER", nullable: false),
                    gün = table.Column<int>(type: "INTEGER", nullable: false),
                    açık_mı = table.Column<bool>(type: "INTEGER", nullable: false),
                    açılış = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    kapanış = table.Column<TimeOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_çalışma_saatleri", x => x.id);
                    table.ForeignKey(
                        name: "FK_çalışma_saatleri_klinikler_klinik_id",
                        column: x => x.klinik_id,
                        principalTable: "klinikler",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "aşı_kayıtları",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    evcil_hayvan_id = table.Column<int>(type: "INTEGER", nullable: false),
                    aşı_adı = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    yapıldığı_tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    sonraki_doz_tarihi = table.Column<DateTime>(type: "TEXT", nullable: true),
                    açıklama = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aşı_kayıtları", x => x.id);
                    table.ForeignKey(
                        name: "FK_aşı_kayıtları_evcil_hayvanlar_evcil_hayvan_id",
                        column: x => x.evcil_hayvan_id,
                        principalTable: "evcil_hayvanlar",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "randevular",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    evcil_hayvan_id = table.Column<int>(type: "INTEGER", nullable: false),
                    hizmet_id = table.Column<int>(type: "INTEGER", nullable: false),
                    veteriner_id = table.Column<int>(type: "INTEGER", nullable: false),
                    başlangıç = table.Column<DateTime>(type: "TEXT", nullable: false),
                    bitiş = table.Column<DateTime>(type: "TEXT", nullable: false),
                    süre_dakika = table.Column<int>(type: "INTEGER", nullable: false),
                    ücret = table.Column<double>(type: "REAL", nullable: false),
                    durum = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    sahip_notu = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    red_nedeni = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    oluşturma_tarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_randevular", x => x.id);
                    table.ForeignKey(
                        name: "FK_randevular_evcil_hayvanlar_evcil_hayvan_id",
                        column: x => x.evcil_hayvan_id,
                        principalTable: "evcil_hayvanlar",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_randevular_hizmetler_hizmet_id",
                        column: x => x.hizmet_id,
                        principalTable: "hizmetler",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_randevular_veterinerler_veteriner_id",
                        column: x => x.veteriner_id,
                        principalTable: "veterinerler",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "veteriner_hizmetleri",
                columns: table => new
                {
                    hizmetlerid = table.Column<int>(type: "INTEGER", nullable: false),
                    veterinerlerid = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_veteriner_hizmetleri", x => new { x.hizmetlerid, x.veterinerlerid });
                    table.ForeignKey(
                        name: "FK_veteriner_hizmetleri_hizmetler_hizmetlerid",
                        column: x => x.hizmetlerid,
                        principalTable: "hizmetler",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_veteriner_hizmetleri_veterinerler_veterinerlerid",
                        column: x => x.veterinerlerid,
                        principalTable: "veterinerler",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "veteriner_müsaitlikleri",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    veteriner_id = table.Column<int>(type: "INTEGER", nullable: false),
                    gün = table.Column<int>(type: "INTEGER", nullable: false),
                    başlangıç = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    bitiş = table.Column<TimeOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_veteriner_müsaitlikleri", x => x.id);
                    table.ForeignKey(
                        name: "FK_veteriner_müsaitlikleri_veterinerler_veteriner_id",
                        column: x => x.veteriner_id,
                        principalTable: "veterinerler",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "veteriner_uzmanlıkları",
                columns: table => new
                {
                    uzmanlıklarid = table.Column<int>(type: "INTEGER", nullable: false),
                    veterinerlerid = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_veteriner_uzmanlıkları", x => new { x.uzmanlıklarid, x.veterinerlerid });
                    table.ForeignKey(
                        name: "FK_veteriner_uzmanlıkları_uzmanlıklar_uzmanlıklarid",
                        column: x => x.uzmanlıklarid,
                        principalTable: "uzmanlıklar",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_veteriner_uzmanlıkları_veterinerler_veterinerlerid",
                        column: x => x.veterinerlerid,
                        principalTable: "veterinerler",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "muayene_notları",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    randevu_id = table.Column<int>(type: "INTEGER", nullable: false),
                    tanı = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    tedavi = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    açıklama = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ölçülen_kilo = table.Column<double>(type: "REAL", nullable: true),
                    eklenme_tarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_muayene_notları", x => x.id);
                    table.ForeignKey(
                        name: "FK_muayene_notları_randevular_randevu_id",
                        column: x => x.randevu_id,
                        principalTable: "randevular",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_aşı_kayıtları_evcil_hayvan_id",
                table: "aşı_kayıtları",
                column: "evcil_hayvan_id");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_mcp_anahtar_özeti",
                table: "AspNetUsers",
                column: "mcp_anahtar_özeti");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_çalışma_saatleri_klinik_id_gün",
                table: "çalışma_saatleri",
                columns: new[] { "klinik_id", "gün" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_evcil_hayvanlar_sahip_id",
                table: "evcil_hayvanlar",
                column: "sahip_id");

            migrationBuilder.CreateIndex(
                name: "IX_hizmetler_ad",
                table: "hizmetler",
                column: "ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_muayene_notları_randevu_id",
                table: "muayene_notları",
                column: "randevu_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_randevular_evcil_hayvan_id",
                table: "randevular",
                column: "evcil_hayvan_id");

            migrationBuilder.CreateIndex(
                name: "IX_randevular_hizmet_id",
                table: "randevular",
                column: "hizmet_id");

            migrationBuilder.CreateIndex(
                name: "IX_randevular_veteriner_id_başlangıç",
                table: "randevular",
                columns: new[] { "veteriner_id", "başlangıç" });

            migrationBuilder.CreateIndex(
                name: "IX_uzmanlıklar_ad",
                table: "uzmanlıklar",
                column: "ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_veteriner_hizmetleri_veterinerlerid",
                table: "veteriner_hizmetleri",
                column: "veterinerlerid");

            migrationBuilder.CreateIndex(
                name: "IX_veteriner_müsaitlikleri_veteriner_id",
                table: "veteriner_müsaitlikleri",
                column: "veteriner_id");

            migrationBuilder.CreateIndex(
                name: "IX_veteriner_uzmanlıkları_veterinerlerid",
                table: "veteriner_uzmanlıkları",
                column: "veterinerlerid");

            migrationBuilder.CreateIndex(
                name: "IX_veterinerler_kullanıcı_id",
                table: "veterinerler",
                column: "kullanıcı_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "aşı_kayıtları");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "çalışma_saatleri");

            migrationBuilder.DropTable(
                name: "muayene_notları");

            migrationBuilder.DropTable(
                name: "veteriner_hizmetleri");

            migrationBuilder.DropTable(
                name: "veteriner_müsaitlikleri");

            migrationBuilder.DropTable(
                name: "veteriner_uzmanlıkları");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "klinikler");

            migrationBuilder.DropTable(
                name: "randevular");

            migrationBuilder.DropTable(
                name: "uzmanlıklar");

            migrationBuilder.DropTable(
                name: "evcil_hayvanlar");

            migrationBuilder.DropTable(
                name: "hizmetler");

            migrationBuilder.DropTable(
                name: "veterinerler");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
