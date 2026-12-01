# AA01 - Módulo integral de autenticación y seguridad

Proyecto académico desarrollado con **ASP.NET Core MVC, .NET 8, ASP.NET Core Identity, Entity Framework Core y SQL Server**.

## Requisitos

- Visual Studio 2022.
- Carga de trabajo ASP.NET y desarrollo web.
- .NET 8 SDK.
- SQL Server.
- SQL Server Management Studio (SSMS), opcional para administrar la base de datos.

## 1. Abrir el proyecto

1. Abre Visual Studio 2022.
2. Selecciona **Abrir un proyecto o solución**.
3. Busca el archivo `AA01_AutenticacionSegura.csproj`.
4. Espera a que Visual Studio cargue el proyecto y sus dependencias.

## 2. Configurar la cadena de conexión

1. Abre el archivo `appsettings.json`.
2. Busca la sección `ConnectionStrings`.
3. Revisa la cadena de conexión llamada `DefaultConnection`.
4. Modifica el servidor y el nombre de la base de datos según la instancia de SQL Server que tengas instalada.

Ejemplo de configuración para SQL Server:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AA01_AutenticacionSegura;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Importante:** Si utilizas otra instancia de SQL Server, reemplaza `localhost` por el nombre de tu servidor. Por ejemplo, `localhost\\SQLEXPRESS` si esa es tu instancia.

## 3. Crear la base de datos en SQL Server

1. En Visual Studio 2022, ingresa a **Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes**.
2. En la opción **Proyecto predeterminado**, selecciona `AA01_AutenticacionSegura`.
3. Ejecuta el siguiente comando:

```powershell
Update-Database
```

4. Espera a que finalice la ejecución.
5. Abre SQL Server Management Studio o el Explorador de objetos de SQL Server en Visual Studio.
6. Conéctate a la instancia configurada en tu cadena de conexión.
7. Actualiza la sección **Bases de datos** y verifica que aparezca `AA01_AutenticacionSegura`.

Con este procedimiento se crea la base de datos y sus tablas utilizando las migraciones de Entity Framework Core.

## 4. Ejecutar el sistema

1. En Visual Studio, establece `AA01_AutenticacionSegura` como proyecto de inicio.
2. Selecciona el navegador.
3. Presiona **F5** o el botón **Iniciar**.
4. Espera a que se abra la aplicación en el navegador.

## 5. Cuenta administradora inicial

El sistema cuenta con una configuración inicial para crear una cuenta administradora y asignarle el rol correspondiente.

El registro público permite crear cuentas con el rol **Cliente**. El acceso a las funciones administrativas está reservado para el rol **Administrador**.

## 6. Funcionalidades del sistema

- Registro de usuarios.
- Inicio y cierre de sesión.
- Autenticación mediante ASP.NET Core Identity.
- Administración de roles y usuarios.
- Validación de correo electrónico.
- Recuperación y restablecimiento de contraseña.
- Cambio de contraseña.
- Bloqueo temporal por intentos fallidos.
- Protección de páginas según el rol del usuario.

## 7. Pruebas del sistema

- Registrar un usuario nuevo.
- Intentar registrar un correo que ya existe.
- Iniciar y cerrar sesión.
- Comprobar el bloqueo después de varios intentos fallidos.
- Probar la recuperación y el restablecimiento de contraseña.
- Cambiar la contraseña desde el perfil.
- Verificar los permisos de los roles Cliente y Administrador.
- Comprobar el funcionamiento de la sesión en una ventana de incógnito.

## 8. Tecnologías utilizadas

- C#
- ASP.NET Core MVC
- .NET 8
- ASP.NET Core Identity
- Entity Framework Core
- SQL Server
- Bootstrap
- HTML, CSS y JavaScript
