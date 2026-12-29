using FluentMigrator;

namespace MyRecipeBook.Infrastructure.Migrations_Fluent_.Versions;

[Migration(DatabaseVersions.TABLE_USERS, "Creating users tables")]

public class Version0000001 : ForwardOnlyMigration
{
    public override void Up()
    {
        Create.Table("Users")
            .WithColumn("Id").AsGuid().PrimaryKey().NotNullable()
            .WithColumn("Active").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("Name").AsString(250).NotNullable()
            .WithColumn("Email").AsString(250).NotNullable()
            .WithColumn("Password").AsString(2000).NotNullable();
    }
}