/* Ejecutar en SQL Server si se desea crear previamente la base. Identity crea sus tablas
   mediante la migración EF Core (dotnet ef database update). */
IF DB_ID(N'AA01_AutenticacionSegura') IS NULL
    CREATE DATABASE [AA01_AutenticacionSegura];
GO
