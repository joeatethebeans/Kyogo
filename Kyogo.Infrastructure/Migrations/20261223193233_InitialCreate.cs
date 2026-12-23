using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kyogo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "dictionary_releases",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    jmdict_date = table.Column<DateOnly>(type: "date", nullable: false),
                    kanjidic_date = table.Column<DateOnly>(type: "date", nullable: false),
                    imported_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    model_id = table.Column<string>(type: "text", nullable: false),
                    prompt_version = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dictionary_releases", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "refinement_cache",
                columns: table => new
                {
                    entry_sequence_number = table.Column<int>(type: "integer", nullable: false),
                    content_hash = table.Column<byte[]>(type: "bytea", nullable: false),
                    model_id = table.Column<string>(type: "text", nullable: false),
                    prompt_version = table.Column<string>(type: "text", nullable: false),
                    output = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refinement_cache", x => new { x.entry_sequence_number, x.content_hash, x.model_id, x.prompt_version });
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    username = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    privacy_notice_accepted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "kanji",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    onyoumi_readings = table.Column<string[]>(type: "text[]", nullable: false),
                    kunyoumi_readings = table.Column<string[]>(type: "text[]", nullable: false),
                    meanings = table.Column<string[]>(type: "text[]", nullable: false),
                    has_dictionary_entry = table.Column<bool>(type: "boolean", nullable: false),
                    retired_in_release_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_kanji", x => x.id);
                    table.ForeignKey(
                        name: "fk_kanji_dictionary_releases_retired_in_release_id",
                        column: x => x.retired_in_release_id,
                        principalTable: "dictionary_releases",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "terms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    entry_sequence_number = table.Column<int>(type: "integer", nullable: false),
                    content_hash = table.Column<byte[]>(type: "bytea", nullable: false),
                    dictionary_release_id = table.Column<Guid>(type: "uuid", nullable: false),
                    retired_in_release_id = table.Column<Guid>(type: "uuid", nullable: true),
                    components = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_terms", x => x.id);
                    table.ForeignKey(
                        name: "fk_terms_dictionary_releases_dictionary_release_id",
                        column: x => x.dictionary_release_id,
                        principalTable: "dictionary_releases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_terms_dictionary_releases_retired_in_release_id",
                        column: x => x.retired_in_release_id,
                        principalTable: "dictionary_releases",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "decks",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    description = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: true),
                    artwork_path = table.Column<string>(type: "text", nullable: true),
                    deck_type = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_decks", x => x.id);
                    table.CheckConstraint("ck_decks_parent_matches_type", "(deck_type = 'deck' AND parent_id IS NULL) OR (deck_type = 'sub_deck' AND parent_id IS NOT NULL)");
                    table.CheckConstraint("ck_decks_type", "deck_type IN ('deck', 'sub_deck')");
                    table.ForeignKey(
                        name: "fk_decks_decks_parent_id",
                        column: x => x.parent_id,
                        principalTable: "decks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_decks_users_owner_id",
                        column: x => x.owner_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    token_hash = table.Column<byte[]>(type: "bytea", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    expires = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    revoked = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refresh_tokens", x => x.id);
                    table.CheckConstraint("ck_refresh_tokens_hash_length", "octet_length(token_hash) = 32");
                    table.ForeignKey(
                        name: "fk_refresh_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "progress_records",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    term_id = table.Column<Guid>(type: "uuid", nullable: false),
                    card_type = table.Column<string>(type: "text", nullable: false),
                    fluent = table.Column<bool>(type: "boolean", nullable: false),
                    stage = table.Column<string>(type: "text", nullable: false),
                    due_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    interval = table.Column<TimeSpan>(type: "interval", nullable: false),
                    step = table.Column<int>(type: "integer", nullable: true),
                    retained_interval = table.Column<TimeSpan>(type: "interval", nullable: true),
                    ease = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false, defaultValue: 2.50m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_progress_records", x => x.id);
                    table.CheckConstraint("ck_progress_records_card_type", "card_type IN ('VocabProduction', 'VocabRecognition', 'KanjiProduction', 'KanjiRecognition')");
                    table.CheckConstraint("ck_progress_records_ease", "ease >= 1.30");
                    table.CheckConstraint("ck_progress_records_stage", "stage IN ('Learning', 'Reviewing', 'Relearning')");
                    table.ForeignKey(
                        name: "fk_progress_records_terms_term_id",
                        column: x => x.term_id,
                        principalTable: "terms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_progress_records_users_owner_id",
                        column: x => x.owner_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "senses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<short>(type: "smallint", nullable: false),
                    part_of_speech = table.Column<string>(type: "text", nullable: false),
                    common = table.Column<bool>(type: "boolean", nullable: false),
                    tags = table.Column<string[]>(type: "text[]", nullable: false),
                    term_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_senses", x => x.id);
                    table.ForeignKey(
                        name: "fk_senses_terms_term_id",
                        column: x => x.term_id,
                        principalTable: "terms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "term_forms",
                columns: table => new
                {
                    position = table.Column<short>(type: "smallint", nullable: false),
                    term_id = table.Column<Guid>(type: "uuid", nullable: false),
                    written = table.Column<string>(type: "text", nullable: false),
                    reading = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_term_forms", x => new { x.term_id, x.position });
                    table.ForeignKey(
                        name: "fk_term_forms_terms_term_id",
                        column: x => x.term_id,
                        principalTable: "terms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "term_kanji",
                columns: table => new
                {
                    term_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kanji_id = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_term_kanji", x => new { x.term_id, x.kanji_id });
                    table.ForeignKey(
                        name: "fk_term_kanji_kanji_kanji_id",
                        column: x => x.kanji_id,
                        principalTable: "kanji",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_term_kanji_terms_term_id",
                        column: x => x.term_id,
                        principalTable: "terms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "term_modifications",
                columns: table => new
                {
                    term_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_term_modifications", x => new { x.term_id, x.owner_id });
                    table.ForeignKey(
                        name: "fk_term_modifications_terms_term_id",
                        column: x => x.term_id,
                        principalTable: "terms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_term_modifications_users_owner_id",
                        column: x => x.owner_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "deck_kanji",
                columns: table => new
                {
                    deck_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kanji_id = table.Column<string>(type: "text", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_deck_kanji", x => new { x.deck_id, x.kanji_id });
                    table.ForeignKey(
                        name: "fk_deck_kanji_decks_deck_id",
                        column: x => x.deck_id,
                        principalTable: "decks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_deck_kanji_kanji_kanji_id",
                        column: x => x.kanji_id,
                        principalTable: "kanji",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "deck_subscriptions",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    deck_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_deck_subscriptions", x => new { x.deck_id, x.user_id });
                    table.ForeignKey(
                        name: "fk_deck_subscriptions_decks_deck_id",
                        column: x => x.deck_id,
                        principalTable: "decks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_deck_subscriptions_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "deck_terms",
                columns: table => new
                {
                    deck_id = table.Column<Guid>(type: "uuid", nullable: false),
                    term_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_deck_terms", x => new { x.deck_id, x.term_id });
                    table.ForeignKey(
                        name: "fk_deck_terms_decks_deck_id",
                        column: x => x.deck_id,
                        principalTable: "decks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_deck_terms_terms_term_id",
                        column: x => x.term_id,
                        principalTable: "terms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "review_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    progress_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reviewed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    grade = table.Column<string>(type: "text", nullable: false),
                    stage_before = table.Column<string>(type: "text", nullable: false),
                    interval_before = table.Column<TimeSpan>(type: "interval", nullable: false),
                    interval_after = table.Column<TimeSpan>(type: "interval", nullable: false),
                    ease_before = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false),
                    ease_after = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false),
                    response_time_ms = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_review_logs", x => x.id);
                    table.CheckConstraint("ck_review_logs_grade", "grade IN ('Nothing', 'Something', 'VeryHard', 'Hard', 'Good', 'Easy')");
                    table.CheckConstraint("ck_review_logs_stage_before", "stage_before IN ('Learning', 'Reviewing', 'Relearning')");
                    table.ForeignKey(
                        name: "fk_review_logs_progress_records_progress_record_id",
                        column: x => x.progress_record_id,
                        principalTable: "progress_records",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "glosses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<short>(type: "smallint", nullable: false),
                    text = table.Column<string>(type: "text", nullable: false),
                    primary = table.Column<bool>(type: "boolean", nullable: false),
                    sense_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_glosses", x => x.id);
                    table.ForeignKey(
                        name: "fk_glosses_senses_sense_id",
                        column: x => x.sense_id,
                        principalTable: "senses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sense_additions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    part_of_speech = table.Column<string>(type: "text", nullable: false),
                    common = table.Column<bool>(type: "boolean", nullable: false),
                    tags = table.Column<string[]>(type: "text[]", nullable: false),
                    insertion_index = table.Column<int>(type: "integer", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    term_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sense_additions", x => x.id);
                    table.ForeignKey(
                        name: "fk_sense_additions_term_modifications_term_id_owner_id",
                        columns: x => new { x.term_id, x.owner_id },
                        principalTable: "term_modifications",
                        principalColumns: new[] { "term_id", "owner_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sense_modifications",
                columns: table => new
                {
                    sense_id = table.Column<Guid>(type: "uuid", nullable: false),
                    term_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    part_of_speech_override = table.Column<string>(type: "text", nullable: true),
                    common_override = table.Column<bool>(type: "boolean", nullable: true),
                    tags_override = table.Column<string[]>(type: "text[]", nullable: true),
                    is_unmatched = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sense_modifications", x => new { x.term_id, x.owner_id, x.sense_id });
                    table.ForeignKey(
                        name: "fk_sense_modifications_term_modifications_term_id_owner_id",
                        columns: x => new { x.term_id, x.owner_id },
                        principalTable: "term_modifications",
                        principalColumns: new[] { "term_id", "owner_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sense_removals",
                columns: table => new
                {
                    remove_sense_id = table.Column<Guid>(type: "uuid", nullable: false),
                    term_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_unmatched = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sense_removals", x => new { x.term_id, x.owner_id, x.remove_sense_id });
                    table.ForeignKey(
                        name: "fk_sense_removals_term_modifications_term_id_owner_id",
                        columns: x => new { x.term_id, x.owner_id },
                        principalTable: "term_modifications",
                        principalColumns: new[] { "term_id", "owner_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "custom_glosses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    text = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    primary = table.Column<bool>(type: "boolean", nullable: false),
                    position = table.Column<short>(type: "smallint", nullable: false),
                    sense_addition_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_custom_glosses", x => x.id);
                    table.ForeignKey(
                        name: "fk_custom_glosses_sense_additions_sense_addition_id",
                        column: x => x.sense_addition_id,
                        principalTable: "sense_additions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gloss_additions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    text = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    primary = table.Column<bool>(type: "boolean", nullable: false),
                    insertion_index = table.Column<int>(type: "integer", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sense_id = table.Column<Guid>(type: "uuid", nullable: false),
                    term_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_gloss_additions", x => x.id);
                    table.ForeignKey(
                        name: "fk_gloss_additions_sense_modifications_term_id_owner_id_sense_",
                        columns: x => new { x.term_id, x.owner_id, x.sense_id },
                        principalTable: "sense_modifications",
                        principalColumns: new[] { "term_id", "owner_id", "sense_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gloss_modifications",
                columns: table => new
                {
                    modify_gloss_id = table.Column<Guid>(type: "uuid", nullable: false),
                    term_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sense_id = table.Column<Guid>(type: "uuid", nullable: false),
                    text_override = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    primary_override = table.Column<bool>(type: "boolean", nullable: true),
                    is_unmatched = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_gloss_modifications", x => new { x.term_id, x.owner_id, x.sense_id, x.modify_gloss_id });
                    table.ForeignKey(
                        name: "fk_gloss_modifications_sense_modifications_term_id_owner_id_se",
                        columns: x => new { x.term_id, x.owner_id, x.sense_id },
                        principalTable: "sense_modifications",
                        principalColumns: new[] { "term_id", "owner_id", "sense_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gloss_removals",
                columns: table => new
                {
                    remove_gloss_id = table.Column<Guid>(type: "uuid", nullable: false),
                    term_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sense_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_unmatched = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_gloss_removals", x => new { x.term_id, x.owner_id, x.sense_id, x.remove_gloss_id });
                    table.ForeignKey(
                        name: "fk_gloss_removals_sense_modifications_term_id_owner_id_sense_id",
                        columns: x => new { x.term_id, x.owner_id, x.sense_id },
                        principalTable: "sense_modifications",
                        principalColumns: new[] { "term_id", "owner_id", "sense_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_custom_glosses_sense_addition_id",
                table: "custom_glosses",
                column: "sense_addition_id");

            migrationBuilder.CreateIndex(
                name: "ix_deck_kanji_kanji_id",
                table: "deck_kanji",
                column: "kanji_id");

            migrationBuilder.CreateIndex(
                name: "ix_deck_subscriptions_user_id",
                table: "deck_subscriptions",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_deck_terms_term_id",
                table: "deck_terms",
                column: "term_id");

            migrationBuilder.CreateIndex(
                name: "ix_decks_owner_id",
                table: "decks",
                column: "owner_id");

            migrationBuilder.CreateIndex(
                name: "ix_decks_parent_id",
                table: "decks",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_dictionary_releases_jmdict_date",
                table: "dictionary_releases",
                column: "jmdict_date",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_gloss_additions_term_id_owner_id_sense_id",
                table: "gloss_additions",
                columns: new[] { "term_id", "owner_id", "sense_id" });

            migrationBuilder.CreateIndex(
                name: "ix_glosses_sense_id",
                table: "glosses",
                column: "sense_id");

            migrationBuilder.CreateIndex(
                name: "ix_kanji_retired_in_release_id",
                table: "kanji",
                column: "retired_in_release_id");

            migrationBuilder.CreateIndex(
                name: "ix_progress_records_owner_id_due_date",
                table: "progress_records",
                columns: new[] { "owner_id", "due_date" });

            migrationBuilder.CreateIndex(
                name: "ix_progress_records_owner_id_term_id_card_type",
                table: "progress_records",
                columns: new[] { "owner_id", "term_id", "card_type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_progress_records_term_id",
                table: "progress_records",
                column: "term_id");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_token_hash",
                table: "refresh_tokens",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_user_id",
                table: "refresh_tokens",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_review_logs_progress_record_id_reviewed_at",
                table: "review_logs",
                columns: new[] { "progress_record_id", "reviewed_at" });

            migrationBuilder.CreateIndex(
                name: "ix_sense_additions_term_id_owner_id",
                table: "sense_additions",
                columns: new[] { "term_id", "owner_id" });

            migrationBuilder.CreateIndex(
                name: "ix_sense_modifications_sense_id",
                table: "sense_modifications",
                column: "sense_id");

            migrationBuilder.CreateIndex(
                name: "ix_senses_term_id",
                table: "senses",
                column: "term_id");

            migrationBuilder.CreateIndex(
                name: "ix_term_forms_written_reading",
                table: "term_forms",
                columns: new[] { "written", "reading" });

            migrationBuilder.CreateIndex(
                name: "ix_term_kanji_kanji_id",
                table: "term_kanji",
                column: "kanji_id");

            migrationBuilder.CreateIndex(
                name: "ix_term_modifications_owner_id",
                table: "term_modifications",
                column: "owner_id");

            migrationBuilder.CreateIndex(
                name: "ix_terms_dictionary_release_id",
                table: "terms",
                column: "dictionary_release_id");

            migrationBuilder.CreateIndex(
                name: "ix_terms_entry_sequence_number",
                table: "terms",
                column: "entry_sequence_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_terms_retired_in_release_id",
                table: "terms",
                column: "retired_in_release_id");

            migrationBuilder.Sql("CREATE UNIQUE INDEX ux_users_email_lower ON users (lower(email));");
            migrationBuilder.Sql("CREATE UNIQUE INDEX ux_users_username_lower ON users (lower(username));");
            migrationBuilder.Sql("ALTER TABLE senses ADD CONSTRAINT uq_senses_term_position UNIQUE (term_id, position) DEFERRABLE INITIALLY DEFERRED;");
            migrationBuilder.Sql("ALTER TABLE glosses ADD CONSTRAINT uq_glosses_sense_position UNIQUE (sense_id, position) DEFERRABLE INITIALLY DEFERRED;");
            migrationBuilder.Sql("ALTER TABLE deck_terms ADD CONSTRAINT uq_deck_terms_position UNIQUE (deck_id, position) DEFERRABLE INITIALLY DEFERRED;");
            migrationBuilder.Sql("ALTER TABLE deck_kanji ADD CONSTRAINT uq_deck_kanji_position UNIQUE (deck_id, position) DEFERRABLE INITIALLY DEFERRED;");
            migrationBuilder.Sql("ALTER TABLE custom_glosses ADD CONSTRAINT uq_custom_glosses_position UNIQUE (sense_addition_id, position) DEFERRABLE INITIALLY DEFERRED;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE custom_glosses DROP CONSTRAINT uq_custom_glosses_position;");
            migrationBuilder.Sql("ALTER TABLE deck_kanji DROP CONSTRAINT uq_deck_kanji_position;");
            migrationBuilder.Sql("ALTER TABLE deck_terms DROP CONSTRAINT uq_deck_terms_position;");
            migrationBuilder.Sql("ALTER TABLE glosses DROP CONSTRAINT uq_glosses_sense_position;");
            migrationBuilder.Sql("ALTER TABLE senses DROP CONSTRAINT uq_senses_term_position;");
            migrationBuilder.Sql("DROP INDEX ux_users_username_lower;");
            migrationBuilder.Sql("DROP INDEX ux_users_email_lower;");

            migrationBuilder.DropTable(
                name: "custom_glosses");

            migrationBuilder.DropTable(
                name: "deck_kanji");

            migrationBuilder.DropTable(
                name: "deck_subscriptions");

            migrationBuilder.DropTable(
                name: "deck_terms");

            migrationBuilder.DropTable(
                name: "gloss_additions");

            migrationBuilder.DropTable(
                name: "gloss_modifications");

            migrationBuilder.DropTable(
                name: "gloss_removals");

            migrationBuilder.DropTable(
                name: "glosses");

            migrationBuilder.DropTable(
                name: "refinement_cache");

            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropTable(
                name: "review_logs");

            migrationBuilder.DropTable(
                name: "sense_removals");

            migrationBuilder.DropTable(
                name: "term_forms");

            migrationBuilder.DropTable(
                name: "term_kanji");

            migrationBuilder.DropTable(
                name: "sense_additions");

            migrationBuilder.DropTable(
                name: "decks");

            migrationBuilder.DropTable(
                name: "sense_modifications");

            migrationBuilder.DropTable(
                name: "senses");

            migrationBuilder.DropTable(
                name: "progress_records");

            migrationBuilder.DropTable(
                name: "kanji");

            migrationBuilder.DropTable(
                name: "term_modifications");

            migrationBuilder.DropTable(
                name: "terms");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "dictionary_releases");
        }
    }
}
