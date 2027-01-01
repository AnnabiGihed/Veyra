using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Veyra.Persistence.EntityFrameworkCore.Migrations;

/// <inheritdoc />
public partial class _20261231173220_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "accounts");

        migrationBuilder.EnsureSchema(
            name: "tracking");

        migrationBuilder.EnsureSchema(
            name: "planning");

        migrationBuilder.EnsureSchema(
            name: "operations");

        migrationBuilder.EnsureSchema(
            name: "retail");

        migrationBuilder.EnsureSchema(
            name: "health");

        migrationBuilder.EnsureSchema(
            name: "catalog");

        migrationBuilder.EnsureSchema(
            name: "meals");

        migrationBuilder.EnsureSchema(
            name: "notifications");

        migrationBuilder.EnsureSchema(
            name: "pantry");

        migrationBuilder.EnsureSchema(
            name: "shopping");

        migrationBuilder.CreateTable(
            name: "accounts",
            schema: "accounts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Issuer = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Subject = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Language = table.Column<int>(type: "integer", nullable: false),
                TimeZoneId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_accounts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "audit_entries",
            schema: "operations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ActorId = table.Column<Guid>(type: "uuid", nullable: false),
                Action = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                SubjectType = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                SubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_audit_entries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "chains",
            schema: "retail",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_chains", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "erasure_records",
            schema: "operations",
            columns: table => new
            {
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                ErasedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_erasure_records", x => x.AccountId);
            });

        migrationBuilder.CreateTable(
            name: "import_runs",
            schema: "retail",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Source = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Partition = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                StartedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                FinishedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                State = table.Column<int>(type: "integer", nullable: false),
                Read = table.Column<int>(type: "integer", nullable: false),
                Accepted = table.Column<int>(type: "integer", nullable: false),
                Known = table.Column<int>(type: "integer", nullable: false),
                Quarantined = table.Column<int>(type: "integer", nullable: false),
                FailureCode = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                Attempt = table.Column<int>(type: "integer", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_import_runs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ingredients",
            schema: "catalog",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Details = table.Column<string>(type: "jsonb", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                SearchText = table.Column<string>(type: "text", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ingredients", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "OutboxMessageConsumers",
            schema: "operations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OutboxMessageConsumers", x => new { x.Id, x.Name });
            });

        migrationBuilder.CreateTable(
            name: "OutboxMessages",
            schema: "operations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Payload = table.Column<string>(type: "jsonb", nullable: true),
                EventType = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "timestamptz", nullable: false),
                RetryCount = table.Column<int>(type: "integer", nullable: false),
                Processed = table.Column<bool>(type: "boolean", nullable: false),
                ProcessedAtUtc = table.Column<DateTime>(type: "timestamptz", nullable: true),
                CorrelationId = table.Column<string>(type: "text", nullable: true),
                Kind = table.Column<int>(type: "integer", nullable: false),
                FailedAtUtc = table.Column<DateTime>(type: "timestamptz", nullable: true),
                LastError = table.Column<string>(type: "text", nullable: true),
                NextAttemptAtUtc = table.Column<DateTime>(type: "timestamptz", nullable: true),
                LockedUntilUtc = table.Column<DateTime>(type: "timestamptz", nullable: true),
                LockToken = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OutboxMessages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "products",
            schema: "retail",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ChainId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                Barcode = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                PackQuantity = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                PackUnit = table.Column<int>(type: "integer", nullable: false),
                IngredientId = table.Column<Guid>(type: "uuid", nullable: true),
                Aisle = table.Column<int>(type: "integer", nullable: false),
                Source = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_products", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "sign_in_challenges",
            schema: "accounts",
            columns: table => new
            {
                NonceHash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sign_in_challenges", x => x.NonceHash);
            });

        migrationBuilder.CreateTable(
            name: "source_grants",
            schema: "retail",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SourceName = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Rights = table.Column<int>(type: "integer", nullable: false),
                EvidenceReference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                TermsUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                ExpiresOn = table.Column<DateOnly>(type: "date", nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_source_grants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "activity_pauses",
            schema: "tracking",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Reason = table.Column<int>(type: "integer", nullable: false),
                From = table.Column<DateOnly>(type: "date", nullable: false),
                To = table.Column<DateOnly>(type: "date", nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_activity_pauses", x => x.Id);
                table.ForeignKey(
                    name: "FK_activity_pauses_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "activity_plans",
            schema: "tracking",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedOn = table.Column<DateOnly>(type: "date", nullable: false),
                Weekday = table.Column<int>(type: "integer", nullable: false),
                Anchor = table.Column<int>(type: "integer", nullable: false),
                Time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                Kind = table.Column<int>(type: "integer", nullable: false),
                Minutes = table.Column<int>(type: "integer", nullable: false),
                IsOutdoor = table.Column<bool>(type: "boolean", nullable: false),
                IndoorAlternative = table.Column<int>(type: "integer", nullable: true),
                PreparationMinutes = table.Column<int>(type: "integer", nullable: false),
                TravelMinutes = table.Column<int>(type: "integer", nullable: false),
                RescheduledFrom = table.Column<DateOnly>(type: "date", nullable: true),
                RescheduledTo = table.Column<DateOnly>(type: "date", nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_activity_plans", x => x.Id);
                table.ForeignKey(
                    name: "FK_activity_plans_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "activity_sessions",
            schema: "tracking",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                Kind = table.Column<int>(type: "integer", nullable: false),
                Minutes = table.Column<int>(type: "integer", nullable: false),
                StartedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                EstimatedKcal = table.Column<int>(type: "integer", nullable: true),
                Source = table.Column<int>(type: "integer", nullable: false),
                SourceId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                PlanId = table.Column<Guid>(type: "uuid", nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_activity_sessions", x => x.Id);
                table.ForeignKey(
                    name: "FK_activity_sessions_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "check_ins",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                IntervalMonths = table.Column<int>(type: "integer", nullable: false),
                LastAnsweredOn = table.Column<DateOnly>(type: "date", nullable: true),
                Topics = table.Column<int[]>(type: "integer[]", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_check_ins", x => x.Id);
                table.ForeignKey(
                    name: "FK_check_ins_accounts_Id",
                    column: x => x.Id,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "daily_steps",
            schema: "tracking",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                Steps = table.Column<int>(type: "integer", nullable: false),
                Source = table.Column<int>(type: "integer", nullable: false),
                SourceId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_daily_steps", x => x.Id);
                table.ForeignKey(
                    name: "FK_daily_steps_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "day_overrides",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                Kind = table.Column<int>(type: "integer", nullable: false),
                StartTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                ExtraCommuteMinutes = table.Column<int>(type: "integer", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_day_overrides", x => x.Id);
                table.ForeignKey(
                    name: "FK_day_overrides_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "deleted_imports",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Kind = table.Column<int>(type: "integer", nullable: false),
                SourceHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_deleted_imports", x => x.Id);
                table.ForeignKey(
                    name: "FK_deleted_imports_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "device_sessions",
            schema: "accounts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                FamilyId = table.Column<Guid>(type: "uuid", nullable: false),
                TokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Kind = table.Column<int>(type: "integer", nullable: false),
                IssuedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                RotatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                IsRevoked = table.Column<bool>(type: "boolean", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_device_sessions", x => x.Id);
                table.ForeignKey(
                    name: "FK_device_sessions_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "food_entries",
            schema: "tracking",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Consumption = table.Column<string>(type: "jsonb", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                ConsumedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Snapshot = table.Column<string>(type: "jsonb", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_food_entries", x => x.Id);
                table.ForeignKey(
                    name: "FK_food_entries_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "foods",
            schema: "catalog",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerAccountId = table.Column<Guid>(type: "uuid", nullable: true),
                Details = table.Column<string>(type: "jsonb", nullable: false),
                Barcode = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                SearchText = table.Column<string>(type: "text", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_foods", x => x.Id);
                table.ForeignKey(
                    name: "FK_foods_accounts_OwnerAccountId",
                    column: x => x.OwnerAccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "guidance",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                AppliedRevision = table.Column<int>(type: "integer", nullable: true),
                EndedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_guidance", x => x.Id);
                table.ForeignKey(
                    name: "FK_guidance_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "health_profiles",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                FormulaReference = table.Column<int>(type: "integer", nullable: false),
                HeightCm = table.Column<int>(type: "integer", nullable: false),
                ActivityLevel = table.Column<int>(type: "integer", nullable: false),
                WaistCm = table.Column<int>(type: "integer", nullable: true),
                Concerns = table.Column<int>(type: "integer", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_health_profiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_health_profiles_accounts_Id",
                    column: x => x.Id,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "hydration_settings",
            schema: "tracking",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OverrideTargetMl = table.Column<int>(type: "integer", nullable: true),
                WakingFrom = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                WakingTo = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                RemindersEnabled = table.Column<bool>(type: "boolean", nullable: false),
                MaxRemindersPerDay = table.Column<int>(type: "integer", nullable: false),
                QuietFrom = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                QuietTo = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                QuickAmountsMl = table.Column<List<int>>(type: "integer[]", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_hydration_settings", x => x.Id);
                table.ForeignKey(
                    name: "FK_hydration_settings_accounts_Id",
                    column: x => x.Id,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "meal_plans",
            schema: "meals",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Monday = table.Column<DateOnly>(type: "date", nullable: false),
                Revision = table.Column<int>(type: "integer", nullable: false),
                BasedOnRevision = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                InputMark = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                Seed = table.Column<int>(type: "integer", nullable: false),
                PolicyVersion = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                IsReviewed = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_meal_plans", x => x.Id);
                table.ForeignKey(
                    name: "FK_meal_plans_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "meal_preferences",
            schema: "meals",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Details = table.Column<string>(type: "jsonb", nullable: false),
                UnavailableIngredientIds = table.Column<string>(type: "jsonb", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_meal_preferences", x => x.Id);
                table.ForeignKey(
                    name: "FK_meal_preferences_accounts_Id",
                    column: x => x.Id,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "notification_settings",
            schema: "notifications",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Details = table.Column<string>(type: "jsonb", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notification_settings", x => x.Id);
                table.ForeignKey(
                    name: "FK_notification_settings_accounts_Id",
                    column: x => x.Id,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "nutrition_targets",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                EffectiveDate = table.Column<DateOnly>(type: "date", nullable: false),
                Kcal = table.Column<int>(type: "integer", nullable: false),
                ProteinGrams = table.Column<int>(type: "integer", nullable: false),
                WaterMl = table.Column<int>(type: "integer", nullable: false),
                Origin = table.Column<int>(type: "integer", nullable: false),
                PolicyVersion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                IsReviewed = table.Column<bool>(type: "boolean", nullable: false),
                ProposedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DecidedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                ProfileVersion = table.Column<int>(type: "integer", nullable: false),
                WeightEntryId = table.Column<Guid>(type: "uuid", nullable: false),
                GoalRevision = table.Column<Guid>(type: "uuid", nullable: true),
                GuidanceMark = table.Column<string>(type: "text", nullable: false),
                Reasons = table.Column<int[]>(type: "integer[]", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_nutrition_targets", x => x.Id);
                table.ForeignKey(
                    name: "FK_nutrition_targets_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "operation_receipts",
            schema: "operations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                OperationId = table.Column<Guid>(type: "uuid", nullable: false),
                CommandKind = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Fingerprint = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                ResultId = table.Column<Guid>(type: "uuid", nullable: false),
                AppliedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_operation_receipts", x => x.Id);
                table.ForeignKey(
                    name: "FK_operation_receipts_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "pantry_items",
            schema: "pantry",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                IngredientId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                Quantity = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                Unit = table.Column<int>(type: "integer", nullable: false),
                ExpiresOn = table.Column<DateOnly>(type: "date", nullable: true),
                Storage = table.Column<int>(type: "integer", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_pantry_items", x => x.Id);
                table.ForeignKey(
                    name: "FK_pantry_items_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "privacy_settings",
            schema: "accounts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_privacy_settings", x => x.Id);
                table.ForeignKey(
                    name: "FK_privacy_settings_accounts_Id",
                    column: x => x.Id,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "push_devices",
            schema: "notifications",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                SessionFamilyId = table.Column<Guid>(type: "uuid", nullable: false),
                Token = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: false),
                TokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                RegisteredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_push_devices", x => x.Id);
                table.ForeignKey(
                    name: "FK_push_devices_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "recipes",
            schema: "catalog",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerAccountId = table.Column<Guid>(type: "uuid", nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                CurrentNumber = table.Column<int>(type: "integer", nullable: false),
                SearchText = table.Column<string>(type: "text", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_recipes", x => x.Id);
                table.ForeignKey(
                    name: "FK_recipes_accounts_OwnerAccountId",
                    column: x => x.OwnerAccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "routine_lists",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_routine_lists", x => x.Id);
                table.ForeignKey(
                    name: "FK_routine_lists_accounts_Id",
                    column: x => x.Id,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "routine_tasks",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Category = table.Column<int>(type: "integer", nullable: false),
                DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                IsRequired = table.Column<bool>(type: "boolean", nullable: false),
                Placement = table.Column<int>(type: "integer", nullable: false),
                Days = table.Column<int>(type: "integer", nullable: false),
                DependsOnId = table.Column<Guid>(type: "uuid", nullable: true),
                Position = table.Column<int>(type: "integer", nullable: false),
                IsArchived = table.Column<bool>(type: "boolean", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_routine_tasks", x => x.Id);
                table.ForeignKey(
                    name: "FK_routine_tasks_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "schedule_plans",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Revision = table.Column<int>(type: "integer", nullable: false),
                PredecessorId = table.Column<Guid>(type: "uuid", nullable: true),
                ConfirmedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                FromDate = table.Column<DateOnly>(type: "date", nullable: false),
                ToDate = table.Column<DateOnly>(type: "date", nullable: false),
                Days = table.Column<string>(type: "jsonb", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_schedule_plans", x => x.Id);
                table.ForeignKey(
                    name: "FK_schedule_plans_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "schedule_proposals",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                ZoneId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Days = table.Column<string>(type: "jsonb", nullable: false),
                ProfileVersion = table.Column<int>(type: "integer", nullable: false),
                Fingerprint = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_schedule_proposals", x => x.Id);
                table.ForeignKey(
                    name: "FK_schedule_proposals_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "shopping_lists",
            schema: "shopping",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                From = table.Column<DateOnly>(type: "date", nullable: false),
                To = table.Column<DateOnly>(type: "date", nullable: false),
                Revision = table.Column<int>(type: "integer", nullable: false),
                MealMark = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                ActualTotalEur = table.Column<decimal>(type: "numeric(9,2)", precision: 9, scale: 2, nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ClosedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Dismissed = table.Column<string>(type: "jsonb", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_shopping_lists", x => x.Id);
                table.ForeignKey(
                    name: "FK_shopping_lists_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "shopping_preferences",
            schema: "shopping",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Details = table.Column<string>(type: "jsonb", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_shopping_preferences", x => x.Id);
                table.ForeignKey(
                    name: "FK_shopping_preferences_accounts_Id",
                    column: x => x.Id,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "sleep_logs",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                BedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                WokeAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Source = table.Column<int>(type: "integer", nullable: false),
                SourceId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                Quality = table.Column<int>(type: "integer", nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sleep_logs", x => x.Id);
                table.ForeignKey(
                    name: "FK_sleep_logs_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "sleep_profiles",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CommuteMode = table.Column<int>(type: "integer", nullable: false),
                CommuteMinutes = table.Column<int>(type: "integer", nullable: false),
                ArrivalBufferMinutes = table.Column<int>(type: "integer", nullable: false),
                VariabilityBufferMinutes = table.Column<int>(type: "integer", nullable: false),
                SleepNeedMinutes = table.Column<int>(type: "integer", nullable: false),
                SleepOnsetMinutes = table.Column<int>(type: "integer", nullable: false),
                WindDownMinutes = table.Column<int>(type: "integer", nullable: false),
                GetUpMinutes = table.Column<int>(type: "integer", nullable: false),
                MorningBufferMinutes = table.Column<int>(type: "integer", nullable: false),
                FreeDayWake = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                EarliestWake = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                LatestBedtime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sleep_profiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_sleep_profiles_accounts_Id",
                    column: x => x.Id,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "supplements",
            schema: "tracking",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Kind = table.Column<int>(type: "integer", nullable: false),
                Origin = table.Column<int>(type: "integer", nullable: false),
                DoseText = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Weekdays = table.Column<int>(type: "integer", nullable: false),
                RemindersEnabled = table.Column<bool>(type: "boolean", nullable: false),
                IsArchived = table.Column<bool>(type: "boolean", nullable: false),
                Times = table.Column<List<TimeOnly>>(type: "time without time zone[]", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_supplements", x => x.Id);
                table.ForeignKey(
                    name: "FK_supplements_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "water_entries",
            schema: "tracking",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                ConsumedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                AmountMl = table.Column<int>(type: "integer", nullable: false),
                Source = table.Column<int>(type: "integer", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_water_entries", x => x.Id);
                table.ForeignKey(
                    name: "FK_water_entries_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "weight_goals",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Kind = table.Column<int>(type: "integer", nullable: false),
                TargetWeightKg = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                TargetDate = table.Column<DateOnly>(type: "date", nullable: true),
                StartWeightKg = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                StartedOn = table.Column<DateOnly>(type: "date", nullable: false),
                Revision = table.Column<Guid>(type: "uuid", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_weight_goals", x => x.Id);
                table.ForeignKey(
                    name: "FK_weight_goals_accounts_Id",
                    column: x => x.Id,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "weights",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                WeightKg = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                Source = table.Column<int>(type: "integer", nullable: false),
                SourceId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_weights", x => x.Id);
                table.ForeignKey(
                    name: "FK_weights_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "stores",
            schema: "retail",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ChainId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Latitude = table.Column<double>(type: "double precision", nullable: false),
                Longitude = table.Column<double>(type: "double precision", nullable: false),
                Hours = table.Column<string>(type: "jsonb", nullable: false),
                PriceZone = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                IsVerified = table.Column<bool>(type: "boolean", nullable: false),
                ExternalKey = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_stores", x => x.Id);
                table.ForeignKey(
                    name: "FK_stores_chains_ChainId",
                    column: x => x.ChainId,
                    principalSchema: "retail",
                    principalTable: "chains",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "check_in_answers",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Topic = table.Column<int>(type: "integer", nullable: false),
                Outcome = table.Column<int>(type: "integer", nullable: false),
                PlannedOn = table.Column<DateOnly>(type: "date", nullable: true),
                Notes = table.Column<string>(type: "character varying(2009)", maxLength: 2009, nullable: false),
                AnsweredOn = table.Column<DateOnly>(type: "date", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_check_in_answers", x => x.Id);
                table.ForeignKey(
                    name: "FK_check_in_answers_check_ins_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "health",
                    principalTable: "check_ins",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "guidance_revisions",
            schema: "health",
            columns: table => new
            {
                Number = table.Column<int>(type: "integer", nullable: false),
                GuidanceId = table.Column<Guid>(type: "uuid", nullable: false),
                Kind = table.Column<int>(type: "integer", nullable: false),
                ProfessionalName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                ReceivedOn = table.Column<DateOnly>(type: "date", nullable: false),
                MinKcal = table.Column<int>(type: "integer", nullable: true),
                MaxKcal = table.Column<int>(type: "integer", nullable: true),
                MinProteinGrams = table.Column<int>(type: "integer", nullable: true),
                MaxWaterMl = table.Column<int>(type: "integer", nullable: true),
                Note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                SavedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                AvoidIngredientTags = table.Column<List<string>>(type: "text[]", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_guidance_revisions", x => new { x.GuidanceId, x.Number });
                table.ForeignKey(
                    name: "FK_guidance_revisions_guidance_GuidanceId",
                    column: x => x.GuidanceId,
                    principalSchema: "health",
                    principalTable: "guidance",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "meal_slots",
            schema: "meals",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                StableId = table.Column<Guid>(type: "uuid", nullable: false),
                Meal = table.Column<string>(type: "jsonb", nullable: false),
                PlanId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_meal_slots", x => x.Id);
                table.ForeignKey(
                    name: "FK_meal_slots_meal_plans_PlanId",
                    column: x => x.PlanId,
                    principalSchema: "meals",
                    principalTable: "meal_plans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "pantry_adjustments",
            schema: "pantry",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Delta = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                Reason = table.Column<int>(type: "integer", nullable: false),
                AtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ItemId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_pantry_adjustments", x => x.Id);
                table.ForeignKey(
                    name: "FK_pantry_adjustments_pantry_items_ItemId",
                    column: x => x.ItemId,
                    principalSchema: "pantry",
                    principalTable: "pantry_items",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "feature_choices",
            schema: "accounts",
            columns: table => new
            {
                Feature = table.Column<int>(type: "integer", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                ChangedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_feature_choices", x => new { x.AccountId, x.Feature });
                table.ForeignKey(
                    name: "FK_feature_choices_privacy_settings_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "privacy_settings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "purpose_consents",
            schema: "accounts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Purpose = table.Column<int>(type: "integer", nullable: false),
                TextVersion = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                GivenAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                WithdrawnAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_purpose_consents", x => x.Id);
                table.ForeignKey(
                    name: "FK_purpose_consents_privacy_settings_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "privacy_settings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "push_attempts",
            schema: "notifications",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                Outcome = table.Column<int>(type: "integer", nullable: false),
                AtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_push_attempts", x => x.Id);
                table.ForeignKey(
                    name: "FK_push_attempts_push_devices_DeviceId",
                    column: x => x.DeviceId,
                    principalSchema: "notifications",
                    principalTable: "push_devices",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "recipe_versions",
            schema: "catalog",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Number = table.Column<int>(type: "integer", nullable: false),
                Content = table.Column<string>(type: "jsonb", nullable: false),
                IsPublished = table.Column<bool>(type: "boolean", nullable: false),
                RecipeId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_recipe_versions", x => x.Id);
                table.ForeignKey(
                    name: "FK_recipe_versions_recipes_RecipeId",
                    column: x => x.RecipeId,
                    principalSchema: "catalog",
                    principalTable: "recipes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "alarm_instances",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                StableId = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                WakeLocal = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                ZoneId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                RingAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ClockChange = table.Column<int>(type: "integer", nullable: false),
                PlanId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_alarm_instances", x => x.Id);
                table.ForeignKey(
                    name: "FK_alarm_instances_schedule_plans_PlanId",
                    column: x => x.PlanId,
                    principalSchema: "planning",
                    principalTable: "schedule_plans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "task_occurrences",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                StableId = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                TaskId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                StartAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                Placement = table.Column<int>(type: "integer", nullable: false),
                IsRequired = table.Column<bool>(type: "boolean", nullable: false),
                CompletedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                PlanId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_task_occurrences", x => x.Id);
                table.ForeignKey(
                    name: "FK_task_occurrences_schedule_plans_PlanId",
                    column: x => x.PlanId,
                    principalSchema: "planning",
                    principalTable: "schedule_plans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "shopping_lines",
            schema: "shopping",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                StableId = table.Column<Guid>(type: "uuid", nullable: false),
                IsManual = table.Column<bool>(type: "boolean", nullable: false),
                IngredientId = table.Column<Guid>(type: "uuid", nullable: true),
                ReplacedIngredientId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                Needed = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                FromStock = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                ToBuy = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                GivenUp = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                Unit = table.Column<int>(type: "integer", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                PackQuantity = table.Column<decimal>(type: "numeric(20,10)", precision: 20, scale: 10, nullable: true),
                Packs = table.Column<int>(type: "integer", nullable: true),
                Aisle = table.Column<int>(type: "integer", nullable: false),
                SubstituteIds = table.Column<string>(type: "jsonb", nullable: false),
                Edits = table.Column<int>(type: "integer", nullable: false),
                IsChecked = table.Column<bool>(type: "boolean", nullable: false),
                CheckedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ActualPriceEur = table.Column<decimal>(type: "numeric(9,2)", precision: 9, scale: 2, nullable: true),
                ListId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_shopping_lines", x => x.Id);
                table.ForeignKey(
                    name: "FK_shopping_lines_shopping_lists_ListId",
                    column: x => x.ListId,
                    principalSchema: "shopping",
                    principalTable: "shopping_lists",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "sleep_work_days",
            schema: "planning",
            columns: table => new
            {
                Day = table.Column<int>(type: "integer", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Location = table.Column<int>(type: "integer", nullable: false),
                Start = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                End = table.Column<TimeOnly>(type: "time without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sleep_work_days", x => new { x.AccountId, x.Day });
                table.ForeignKey(
                    name: "FK_sleep_work_days_sleep_profiles_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "planning",
                    principalTable: "sleep_profiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "supplement_doses",
            schema: "tracking",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                SupplementId = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                Slot = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                RecordedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_supplement_doses", x => x.Id);
                table.ForeignKey(
                    name: "FK_supplement_doses_accounts_AccountId",
                    column: x => x.AccountId,
                    principalSchema: "accounts",
                    principalTable: "accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_supplement_doses_supplements_SupplementId",
                    column: x => x.SupplementId,
                    principalSchema: "tracking",
                    principalTable: "supplements",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "price_observations",
            schema: "retail",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Barcode = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                StoreId = table.Column<Guid>(type: "uuid", nullable: true),
                PriceZone = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                ChainId = table.Column<Guid>(type: "uuid", nullable: true),
                Channel = table.Column<int>(type: "integer", nullable: false),
                PriceEur = table.Column<decimal>(type: "numeric(9,2)", precision: 9, scale: 2, nullable: false),
                Currency = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                ObservedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ConfirmedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ImportedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Source = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                SourceKey = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Promotion = table.Column<string>(type: "jsonb", nullable: true),
                ProofReference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                QuarantineReason = table.Column<int>(type: "integer", nullable: true),
                ReplacedById = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_price_observations", x => x.Id);
                table.ForeignKey(
                    name: "FK_price_observations_chains_ChainId",
                    column: x => x.ChainId,
                    principalSchema: "retail",
                    principalTable: "chains",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_price_observations_products_ProductId",
                    column: x => x.ProductId,
                    principalSchema: "retail",
                    principalTable: "products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_price_observations_stores_StoreId",
                    column: x => x.StoreId,
                    principalSchema: "retail",
                    principalTable: "stores",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            schema: "retail",
            table: "chains",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { new Guid("0193b000-0000-7000-8000-000000000001"), "Colruyt" },
                { new Guid("0193b000-0000-7000-8000-000000000002"), "Carrefour" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_accounts_Issuer_Subject",
            schema: "accounts",
            table: "accounts",
            columns: new[] { "Issuer", "Subject" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_activity_pauses_AccountId",
            schema: "tracking",
            table: "activity_pauses",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "OpenPause",
            schema: "tracking",
            table: "activity_pauses",
            column: "AccountId",
            unique: true,
            filter: "\"To\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_activity_plans_AccountId",
            schema: "tracking",
            table: "activity_plans",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_activity_sessions_AccountId",
            schema: "tracking",
            table: "activity_sessions",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_activity_sessions_AccountId_Date",
            schema: "tracking",
            table: "activity_sessions",
            columns: new[] { "AccountId", "Date" });

        migrationBuilder.CreateIndex(
            name: "IX_activity_sessions_AccountId_SourceId",
            schema: "tracking",
            table: "activity_sessions",
            columns: new[] { "AccountId", "SourceId" },
            unique: true,
            filter: "\"SourceId\" IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_alarm_instances_PlanId_Date",
            schema: "planning",
            table: "alarm_instances",
            columns: new[] { "PlanId", "Date" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_audit_entries_OccurredAtUtc",
            schema: "operations",
            table: "audit_entries",
            column: "OccurredAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_check_in_answers_AccountId",
            schema: "health",
            table: "check_in_answers",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_daily_steps_AccountId",
            schema: "tracking",
            table: "daily_steps",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_daily_steps_AccountId_Date_Source",
            schema: "tracking",
            table: "daily_steps",
            columns: new[] { "AccountId", "Date", "Source" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_day_overrides_AccountId",
            schema: "planning",
            table: "day_overrides",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_day_overrides_AccountId_Date",
            schema: "planning",
            table: "day_overrides",
            columns: new[] { "AccountId", "Date" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_deleted_imports_AccountId",
            schema: "health",
            table: "deleted_imports",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_deleted_imports_AccountId_Kind_SourceHash",
            schema: "health",
            table: "deleted_imports",
            columns: new[] { "AccountId", "Kind", "SourceHash" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_device_sessions_AccountId",
            schema: "accounts",
            table: "device_sessions",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_device_sessions_FamilyId",
            schema: "accounts",
            table: "device_sessions",
            column: "FamilyId");

        migrationBuilder.CreateIndex(
            name: "IX_device_sessions_TokenHash",
            schema: "accounts",
            table: "device_sessions",
            column: "TokenHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_food_entries_AccountId",
            schema: "tracking",
            table: "food_entries",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_food_entries_AccountId_ConsumedAtUtc",
            schema: "tracking",
            table: "food_entries",
            columns: new[] { "AccountId", "ConsumedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_food_entries_AccountId_Date",
            schema: "tracking",
            table: "food_entries",
            columns: new[] { "AccountId", "Date" });

        migrationBuilder.CreateIndex(
            name: "IX_foods_OwnerAccountId",
            schema: "catalog",
            table: "foods",
            column: "OwnerAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_foods_OwnerAccountId_Barcode",
            schema: "catalog",
            table: "foods",
            columns: new[] { "OwnerAccountId", "Barcode" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_foods_shared_barcode",
            schema: "catalog",
            table: "foods",
            column: "Barcode",
            unique: true,
            filter: "\"OwnerAccountId\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_guidance_AccountId",
            schema: "health",
            table: "guidance",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_import_runs_running",
            schema: "retail",
            table: "import_runs",
            column: "Source",
            unique: true,
            filter: "\"State\" = 0");

        migrationBuilder.CreateIndex(
            name: "IX_import_runs_Source_StartedAtUtc",
            schema: "retail",
            table: "import_runs",
            columns: new[] { "Source", "StartedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_meal_plans_AccountId",
            schema: "meals",
            table: "meal_plans",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_meal_plans_AccountId_Monday_Revision",
            schema: "meals",
            table: "meal_plans",
            columns: new[] { "AccountId", "Monday", "Revision" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_meal_plans_active",
            schema: "meals",
            table: "meal_plans",
            columns: new[] { "AccountId", "Monday" },
            unique: true,
            filter: "\"Status\" = 1");

        migrationBuilder.CreateIndex(
            name: "IX_meal_slots_PlanId",
            schema: "meals",
            table: "meal_slots",
            column: "PlanId");

        migrationBuilder.CreateIndex(
            name: "IX_meal_slots_StableId",
            schema: "meals",
            table: "meal_slots",
            column: "StableId");

        migrationBuilder.CreateIndex(
            name: "IX_nutrition_targets_AccountId",
            schema: "health",
            table: "nutrition_targets",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_nutrition_targets_AccountId_Status",
            schema: "health",
            table: "nutrition_targets",
            columns: new[] { "AccountId", "Status" },
            unique: true,
            filter: "\"Status\" IN (0, 1)");

        migrationBuilder.CreateIndex(
            name: "IX_operation_receipts_AccountId",
            schema: "operations",
            table: "operation_receipts",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_operation_receipts_AccountId_OperationId",
            schema: "operations",
            table: "operation_receipts",
            columns: new[] { "AccountId", "OperationId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_operation_receipts_AppliedAtUtc",
            schema: "operations",
            table: "operation_receipts",
            column: "AppliedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_OutboxMessages_Claim",
            schema: "operations",
            table: "OutboxMessages",
            columns: new[] { "Processed", "NextAttemptAtUtc", "CreatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_pantry_adjustments_ItemId",
            schema: "pantry",
            table: "pantry_adjustments",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_pantry_items_AccountId",
            schema: "pantry",
            table: "pantry_items",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_price_observations_Barcode",
            schema: "retail",
            table: "price_observations",
            column: "Barcode",
            filter: "\"Status\" = 1");

        migrationBuilder.CreateIndex(
            name: "IX_price_observations_ChainId",
            schema: "retail",
            table: "price_observations",
            column: "ChainId");

        migrationBuilder.CreateIndex(
            name: "IX_price_observations_ImportedAtUtc",
            schema: "retail",
            table: "price_observations",
            column: "ImportedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_price_observations_latest",
            schema: "retail",
            table: "price_observations",
            columns: new[] { "ProductId", "StoreId", "ChainId", "PriceZone", "Channel", "ObservedAtUtc" },
            descending: new[] { false, false, false, false, false, true },
            filter: "\"Status\" = 0");

        migrationBuilder.CreateIndex(
            name: "IX_price_observations_ProductId_ObservedAtUtc",
            schema: "retail",
            table: "price_observations",
            columns: new[] { "ProductId", "ObservedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_price_observations_Source_SourceKey",
            schema: "retail",
            table: "price_observations",
            columns: new[] { "Source", "SourceKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_price_observations_StoreId",
            schema: "retail",
            table: "price_observations",
            column: "StoreId");

        migrationBuilder.CreateIndex(
            name: "IX_products_Barcode",
            schema: "retail",
            table: "products",
            column: "Barcode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_products_IngredientId",
            schema: "retail",
            table: "products",
            column: "IngredientId");

        migrationBuilder.CreateIndex(
            name: "IX_purpose_consents_AccountId",
            schema: "accounts",
            table: "purpose_consents",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_push_attempts_AtUtc",
            schema: "notifications",
            table: "push_attempts",
            column: "AtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_push_attempts_DeviceId",
            schema: "notifications",
            table: "push_attempts",
            column: "DeviceId");

        migrationBuilder.CreateIndex(
            name: "IX_push_devices_AccountId",
            schema: "notifications",
            table: "push_devices",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_push_devices_SessionFamilyId",
            schema: "notifications",
            table: "push_devices",
            column: "SessionFamilyId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_push_devices_TokenHash",
            schema: "notifications",
            table: "push_devices",
            column: "TokenHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_recipe_versions_RecipeId_Number",
            schema: "catalog",
            table: "recipe_versions",
            columns: new[] { "RecipeId", "Number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_recipes_OwnerAccountId",
            schema: "catalog",
            table: "recipes",
            column: "OwnerAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_routine_tasks_AccountId",
            schema: "planning",
            table: "routine_tasks",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_schedule_plans_AccountId",
            schema: "planning",
            table: "schedule_plans",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_schedule_plans_AccountId_Revision",
            schema: "planning",
            table: "schedule_plans",
            columns: new[] { "AccountId", "Revision" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_schedule_plans_active",
            schema: "planning",
            table: "schedule_plans",
            column: "AccountId",
            unique: true,
            filter: "\"IsActive\"");

        migrationBuilder.CreateIndex(
            name: "IX_schedule_proposals_AccountId",
            schema: "planning",
            table: "schedule_proposals",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_shopping_lines_ListId",
            schema: "shopping",
            table: "shopping_lines",
            column: "ListId");

        migrationBuilder.CreateIndex(
            name: "IX_shopping_lines_StableId",
            schema: "shopping",
            table: "shopping_lines",
            column: "StableId");

        migrationBuilder.CreateIndex(
            name: "IX_shopping_lists_AccountId",
            schema: "shopping",
            table: "shopping_lists",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_shopping_lists_open",
            schema: "shopping",
            table: "shopping_lists",
            columns: new[] { "AccountId", "From", "To" },
            unique: true,
            filter: "\"Status\" = 0");

        migrationBuilder.CreateIndex(
            name: "IX_sign_in_challenges_ExpiresAtUtc",
            schema: "accounts",
            table: "sign_in_challenges",
            column: "ExpiresAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_sleep_logs_AccountId",
            schema: "planning",
            table: "sleep_logs",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_sleep_logs_AccountId_Date",
            schema: "planning",
            table: "sleep_logs",
            columns: new[] { "AccountId", "Date" },
            unique: true,
            filter: "\"Source\" = 0");

        migrationBuilder.CreateIndex(
            name: "IX_sleep_logs_AccountId_SourceId",
            schema: "planning",
            table: "sleep_logs",
            columns: new[] { "AccountId", "SourceId" },
            unique: true,
            filter: "\"SourceId\" IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_source_grants_SourceName",
            schema: "retail",
            table: "source_grants",
            column: "SourceName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_stores_ChainId",
            schema: "retail",
            table: "stores",
            column: "ChainId");

        migrationBuilder.CreateIndex(
            name: "IX_stores_ExternalKey",
            schema: "retail",
            table: "stores",
            column: "ExternalKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_stores_Latitude_Longitude",
            schema: "retail",
            table: "stores",
            columns: new[] { "Latitude", "Longitude" });

        migrationBuilder.CreateIndex(
            name: "IX_supplement_doses_AccountId",
            schema: "tracking",
            table: "supplement_doses",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_supplement_doses_SupplementId_Date_Slot",
            schema: "tracking",
            table: "supplement_doses",
            columns: new[] { "SupplementId", "Date", "Slot" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_supplements_AccountId",
            schema: "tracking",
            table: "supplements",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_task_occurrences_PlanId_Date_TaskId",
            schema: "planning",
            table: "task_occurrences",
            columns: new[] { "PlanId", "Date", "TaskId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_task_occurrences_StableId",
            schema: "planning",
            table: "task_occurrences",
            column: "StableId");

        migrationBuilder.CreateIndex(
            name: "IX_water_entries_AccountId",
            schema: "tracking",
            table: "water_entries",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_water_entries_AccountId_Date",
            schema: "tracking",
            table: "water_entries",
            columns: new[] { "AccountId", "Date" });

        migrationBuilder.CreateIndex(
            name: "IX_weights_AccountId",
            schema: "health",
            table: "weights",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_weights_AccountId_Date",
            schema: "health",
            table: "weights",
            columns: new[] { "AccountId", "Date" },
            unique: true,
            filter: "\"Source\" = 0");

        migrationBuilder.CreateIndex(
            name: "IX_weights_AccountId_SourceId",
            schema: "health",
            table: "weights",
            columns: new[] { "AccountId", "SourceId" },
            unique: true,
            filter: "\"SourceId\" IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "activity_pauses",
            schema: "tracking");

        migrationBuilder.DropTable(
            name: "activity_plans",
            schema: "tracking");

        migrationBuilder.DropTable(
            name: "activity_sessions",
            schema: "tracking");

        migrationBuilder.DropTable(
            name: "alarm_instances",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "audit_entries",
            schema: "operations");

        migrationBuilder.DropTable(
            name: "check_in_answers",
            schema: "health");

        migrationBuilder.DropTable(
            name: "daily_steps",
            schema: "tracking");

        migrationBuilder.DropTable(
            name: "day_overrides",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "deleted_imports",
            schema: "health");

        migrationBuilder.DropTable(
            name: "device_sessions",
            schema: "accounts");

        migrationBuilder.DropTable(
            name: "erasure_records",
            schema: "operations");

        migrationBuilder.DropTable(
            name: "feature_choices",
            schema: "accounts");

        migrationBuilder.DropTable(
            name: "food_entries",
            schema: "tracking");

        migrationBuilder.DropTable(
            name: "foods",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "guidance_revisions",
            schema: "health");

        migrationBuilder.DropTable(
            name: "health_profiles",
            schema: "health");

        migrationBuilder.DropTable(
            name: "hydration_settings",
            schema: "tracking");

        migrationBuilder.DropTable(
            name: "import_runs",
            schema: "retail");

        migrationBuilder.DropTable(
            name: "ingredients",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "meal_preferences",
            schema: "meals");

        migrationBuilder.DropTable(
            name: "meal_slots",
            schema: "meals");

        migrationBuilder.DropTable(
            name: "notification_settings",
            schema: "notifications");

        migrationBuilder.DropTable(
            name: "nutrition_targets",
            schema: "health");

        migrationBuilder.DropTable(
            name: "operation_receipts",
            schema: "operations");

        migrationBuilder.DropTable(
            name: "OutboxMessageConsumers",
            schema: "operations");

        migrationBuilder.DropTable(
            name: "OutboxMessages",
            schema: "operations");

        migrationBuilder.DropTable(
            name: "pantry_adjustments",
            schema: "pantry");

        migrationBuilder.DropTable(
            name: "price_observations",
            schema: "retail");

        migrationBuilder.DropTable(
            name: "purpose_consents",
            schema: "accounts");

        migrationBuilder.DropTable(
            name: "push_attempts",
            schema: "notifications");

        migrationBuilder.DropTable(
            name: "recipe_versions",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "routine_lists",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "routine_tasks",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "schedule_proposals",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "shopping_lines",
            schema: "shopping");

        migrationBuilder.DropTable(
            name: "shopping_preferences",
            schema: "shopping");

        migrationBuilder.DropTable(
            name: "sign_in_challenges",
            schema: "accounts");

        migrationBuilder.DropTable(
            name: "sleep_logs",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "sleep_work_days",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "source_grants",
            schema: "retail");

        migrationBuilder.DropTable(
            name: "supplement_doses",
            schema: "tracking");

        migrationBuilder.DropTable(
            name: "task_occurrences",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "water_entries",
            schema: "tracking");

        migrationBuilder.DropTable(
            name: "weight_goals",
            schema: "health");

        migrationBuilder.DropTable(
            name: "weights",
            schema: "health");

        migrationBuilder.DropTable(
            name: "check_ins",
            schema: "health");

        migrationBuilder.DropTable(
            name: "guidance",
            schema: "health");

        migrationBuilder.DropTable(
            name: "meal_plans",
            schema: "meals");

        migrationBuilder.DropTable(
            name: "pantry_items",
            schema: "pantry");

        migrationBuilder.DropTable(
            name: "products",
            schema: "retail");

        migrationBuilder.DropTable(
            name: "stores",
            schema: "retail");

        migrationBuilder.DropTable(
            name: "privacy_settings",
            schema: "accounts");

        migrationBuilder.DropTable(
            name: "push_devices",
            schema: "notifications");

        migrationBuilder.DropTable(
            name: "recipes",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "shopping_lists",
            schema: "shopping");

        migrationBuilder.DropTable(
            name: "sleep_profiles",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "supplements",
            schema: "tracking");

        migrationBuilder.DropTable(
            name: "schedule_plans",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "chains",
            schema: "retail");

        migrationBuilder.DropTable(
            name: "accounts",
            schema: "accounts");
    }
}
