# AA01 - Módulo integral de autenticación y seguridad

Proyecto académico ASP.NET Core MVC con .NET 8, ASP.NET Core Identity, Entity Framework Core y SQL Server.

## Requisitos
- Visual Studio 2022 con carga de trabajo ASP.NET y desarrollo web.
- .NET 8 SDK.
- SQL Server LocalDB o SQL Server.
- Cuenta de correo con SMTP habilitado para probar recuperación real.

## Configuración
1. Abre `AA01_AutenticacionSegura.csproj` en Visual Studio.
2. Revisa `appsettings.json`. La cadena de conexión predeterminada usa `(localdb)\\MSSQLLocalDB`.
3. En la terminal, dentro de la carpeta del proyecto, ejecuta:

```bash
dotnet user-secrets init
dotnet user-secrets set "Email:User" "TU_CORREO@gmail.com"
dotnet user-secrets set "Email:Password" "TU_CONTRASENA_DE_APLICACION_GMAIL"
dotnet user-secrets set "Email:From" "TU_CORREO@gmail.com"
dotnet user-secrets set "AdminSeed:Password" "UnaClaveAdminSegura123!"
```

No uses la contraseña normal de Gmail. Usa una contraseña de aplicación y nunca publiques secretos.

## Base de datos y ejecución
```bash
dotnet restore
dotnet ef database update
dotnet run
```
Si no tienes `dotnet-ef`, instala la herramienta:
```bash
dotnet tool install --global dotnet-ef --version 8.0.11
```
También puedes abrir la Consola del Administrador de paquetes y ejecutar `Update-Database`.

## Cuenta administradora inicial
El seeding toma el nombre, correo y contraseña de `AdminSeed` en configuración. La contraseña debe establecerse mediante User Secrets como se indica arriba. El registro público asigna solamente el rol Cliente.

## Correo de recuperación
La recuperación usa SMTP real. En Gmail configura la verificación en dos pasos y genera una contraseña de aplicación. `Email:Port` es 587 y `Email:UseSsl` es false porque se usa STARTTLS en el servicio SMTP.

## Pruebas
Verifica registro, correo duplicado, login/logout, bloqueo por intentos fallidos, recuperación y restablecimiento con token, cambio de contraseña, aislamiento de roles y sesión en incógnito. El envío SMTP y las pruebas de navegador deben verificarse en tu equipo.

## Seguridad
No guardes contraseñas, tokens ni claves SMTP en `appsettings.json` ni en Git. Los valores privados se suministran mediante User Secrets durante desarrollo y variables de entorno en despliegue.
