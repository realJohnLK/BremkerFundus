dotnet ef migrations add InitMigration --project src/BremkerFundus.Web -o Data/Migrations

dotnet ef database update --project src/BremkerFundus.Web