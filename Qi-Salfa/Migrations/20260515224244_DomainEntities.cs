using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Qi_Salfa.Migrations
{
    /// <inheritdoc />
    public partial class DomainEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GroupTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TotalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DurationMonths = table.Column<int>(type: "integer", nullable: false),
                    MonthlyInstallment = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    MemberCapacity = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SalfaUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SuperQiUserId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    FullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    SalaryAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    AccountStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IsRestricted = table.Column<bool>(type: "boolean", nullable: false),
                    RestrictionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastSalarySyncAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalfaUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GroupTemplateId = table.Column<int>(type: "integer", nullable: false),
                    GroupNumber = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    StartMonth = table.Column<DateOnly>(type: "date", nullable: true),
                    EndMonth = table.Column<DateOnly>(type: "date", nullable: true),
                    LotteryRunAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LotteryRandomSeed = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    LotteryHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    LotteryConfirmDeadline = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedByAdminId = table.Column<string>(type: "text", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClosedByAdminId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Groups_AspNetUsers_ClosedByAdminId",
                        column: x => x.ClosedByAdminId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Groups_AspNetUsers_CreatedByAdminId",
                        column: x => x.CreatedByAdminId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Groups_GroupTemplates_GroupTemplateId",
                        column: x => x.GroupTemplateId,
                        principalTable: "GroupTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GroupMemberships",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    SalfaUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LotteryPosition = table.Column<int>(type: "integer", nullable: true),
                    ConfirmationStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ConfirmedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExitedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExitReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PayoutScheduledMonth = table.Column<DateOnly>(type: "date", nullable: true),
                    PayoutCompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PayoutTransactionRef = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IsDefaulted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupMemberships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroupMemberships_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GroupMemberships_SalfaUsers_SalfaUserId",
                        column: x => x.SalfaUserId,
                        principalTable: "SalfaUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PaymentSchedules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GroupMembershipId = table.Column<Guid>(type: "uuid", nullable: false),
                    DueMonth = table.Column<DateOnly>(type: "date", nullable: false),
                    DueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BaseInstallment = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PlatformFee = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    EmergencyFundContribution = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalChargedToUser = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DeductedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TransactionRef = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    FailureReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RetryCount = table.Column<int>(type: "integer", nullable: false),
                    CoveredByEmergencyFund = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentSchedules_GroupMemberships_GroupMembershipId",
                        column: x => x.GroupMembershipId,
                        principalTable: "GroupMemberships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DefaultCases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PaymentScheduleId = table.Column<Guid>(type: "uuid", nullable: false),
                    SalfaUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    GroupMembershipId = table.Column<Guid>(type: "uuid", nullable: false),
                    DetectedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResolvedByAdminId = table.Column<string>(type: "text", nullable: true),
                    Resolution = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    AdminNotes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ActionLog = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefaultCases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DefaultCases_AspNetUsers_ResolvedByAdminId",
                        column: x => x.ResolvedByAdminId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_DefaultCases_GroupMemberships_GroupMembershipId",
                        column: x => x.GroupMembershipId,
                        principalTable: "GroupMemberships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DefaultCases_PaymentSchedules_PaymentScheduleId",
                        column: x => x.PaymentScheduleId,
                        principalTable: "PaymentSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DefaultCases_SalfaUsers_SalfaUserId",
                        column: x => x.SalfaUserId,
                        principalTable: "SalfaUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RevenueRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PaymentScheduleId = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PeriodMonth = table.Column<DateOnly>(type: "date", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RevenueRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RevenueRecords_PaymentSchedules_PaymentScheduleId",
                        column: x => x.PaymentScheduleId,
                        principalTable: "PaymentSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyFundTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    RelatedPaymentScheduleId = table.Column<Guid>(type: "uuid", nullable: true),
                    DefaultCaseId = table.Column<Guid>(type: "uuid", nullable: true),
                    OccurredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RecordedByAdminId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyFundTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmergencyFundTransactions_AspNetUsers_RecordedByAdminId",
                        column: x => x.RecordedByAdminId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_EmergencyFundTransactions_DefaultCases_DefaultCaseId",
                        column: x => x.DefaultCaseId,
                        principalTable: "DefaultCases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_EmergencyFundTransactions_PaymentSchedules_RelatedPaymentSc~",
                        column: x => x.RelatedPaymentScheduleId,
                        principalTable: "PaymentSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SalfaUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Body = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RelatedGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                    RelatedPaymentScheduleId = table.Column<Guid>(type: "uuid", nullable: true),
                    RelatedDefaultCaseId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeliveredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeliveryFailed = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_DefaultCases_RelatedDefaultCaseId",
                        column: x => x.RelatedDefaultCaseId,
                        principalTable: "DefaultCases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Notifications_Groups_RelatedGroupId",
                        column: x => x.RelatedGroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Notifications_PaymentSchedules_RelatedPaymentScheduleId",
                        column: x => x.RelatedPaymentScheduleId,
                        principalTable: "PaymentSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Notifications_SalfaUsers_SalfaUserId",
                        column: x => x.SalfaUserId,
                        principalTable: "SalfaUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DefaultCases_GroupMembershipId",
                table: "DefaultCases",
                column: "GroupMembershipId");

            migrationBuilder.CreateIndex(
                name: "IX_DefaultCases_PaymentScheduleId",
                table: "DefaultCases",
                column: "PaymentScheduleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DefaultCases_ResolvedByAdminId",
                table: "DefaultCases",
                column: "ResolvedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_DefaultCases_SalfaUserId",
                table: "DefaultCases",
                column: "SalfaUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DefaultCases_Status",
                table: "DefaultCases",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyFundTransactions_DefaultCaseId",
                table: "EmergencyFundTransactions",
                column: "DefaultCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyFundTransactions_OccurredAt",
                table: "EmergencyFundTransactions",
                column: "OccurredAt");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyFundTransactions_RecordedByAdminId",
                table: "EmergencyFundTransactions",
                column: "RecordedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyFundTransactions_RelatedPaymentScheduleId",
                table: "EmergencyFundTransactions",
                column: "RelatedPaymentScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyFundTransactions_Type",
                table: "EmergencyFundTransactions",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_GroupMemberships_GroupId_LotteryPosition",
                table: "GroupMemberships",
                columns: new[] { "GroupId", "LotteryPosition" },
                unique: true,
                filter: "\"LotteryPosition\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GroupMemberships_GroupId_SalfaUserId",
                table: "GroupMemberships",
                columns: new[] { "GroupId", "SalfaUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroupMemberships_SalfaUserId",
                table: "GroupMemberships",
                column: "SalfaUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_ClosedByAdminId",
                table: "Groups",
                column: "ClosedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_CreatedByAdminId",
                table: "Groups",
                column: "CreatedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_GroupTemplateId_GroupNumber",
                table: "Groups",
                columns: new[] { "GroupTemplateId", "GroupNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Groups_Status",
                table: "Groups",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_GroupTemplates_TotalAmount_DurationMonths",
                table: "GroupTemplates",
                columns: new[] { "TotalAmount", "DurationMonths" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_CreatedAt",
                table: "Notifications",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_RelatedDefaultCaseId",
                table: "Notifications",
                column: "RelatedDefaultCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_RelatedGroupId",
                table: "Notifications",
                column: "RelatedGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_RelatedPaymentScheduleId",
                table: "Notifications",
                column: "RelatedPaymentScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_SalfaUserId_IsRead",
                table: "Notifications",
                columns: new[] { "SalfaUserId", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentSchedules_GroupMembershipId",
                table: "PaymentSchedules",
                column: "GroupMembershipId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentSchedules_Status_DueDate",
                table: "PaymentSchedules",
                columns: new[] { "Status", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_RevenueRecords_PaymentScheduleId",
                table: "RevenueRecords",
                column: "PaymentScheduleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RevenueRecords_PeriodMonth",
                table: "RevenueRecords",
                column: "PeriodMonth");

            migrationBuilder.CreateIndex(
                name: "IX_SalfaUsers_SuperQiUserId",
                table: "SalfaUsers",
                column: "SuperQiUserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmergencyFundTransactions");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "RevenueRecords");

            migrationBuilder.DropTable(
                name: "DefaultCases");

            migrationBuilder.DropTable(
                name: "PaymentSchedules");

            migrationBuilder.DropTable(
                name: "GroupMemberships");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "SalfaUsers");

            migrationBuilder.DropTable(
                name: "GroupTemplates");
        }
    }
}
