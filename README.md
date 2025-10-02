# RSS Notifier

Este proyecto implementa el flujo de notificación de un sistema RSS.  
Permite enviar notificaciones a los usuarios registrados cuando se publica una nueva noticia en un feed, a través de distintos canales (ejemplo: SMS y correo electrónico).

## Contexto académico
Este proyecto corresponde a la materia **Diseño Orientado a Objetos** de la **Especialización en Desarrollo de Software** en la **Universidad del Magdalena**.  

## Características principales
- Procesamiento de noticias provenientes de feeds RSS.
- Implementación del patrón **Observer** para el manejo de notificaciones.
- Envío de notificaciones a través de:
  - SMS (Twilio).
  - Correo electrónico (SendGrid).
- Integración con **MediatR** para gestión de comandos y eventos.
- Soporte para autenticación con **JWT** y autorización basada en roles.
- Documentación de API con **Swagger**.

## Arquitectura
El sistema está estructurado bajo principios de **arquitectura limpia**, dividiendo la solución en capas:
- **Application**: Lógica de negocio y casos de uso (ej. creación de noticias).
- **Domain**: Entidades y contratos.
- **Infrastructure**: Implementación de repositorios, servicios externos y configuración de notificaciones.
- **Presentation (API)**: Controladores y exposición de endpoints.

## Requisitos previos
- [.NET 8 SDK](https://dotnet.microsoft.com/)
- [SQL Server](https://www.microsoft.com/sql-server)
- Cuenta en [Twilio](https://www.twilio.com/) (para SMS).
- Cuenta en [SendGrid](https://sendgrid.com/) (para correos).

## Ejecución
1. Clonar el repositorio.
2. Configurar las variables de entorno en `appsettings.json` o en el sistema:
   - ConnectionStrings: DefaultConnection
   - TwilioSMS: AccountSID, AuthToken
   - SendGrid: ApiKey, FromEmail, FromName
3. Ejecutar las migraciones de base de datos con el comando `dotnet ef database update`.
4. Ejecutar la aplicación utilizando el comando `dotnet run --project Co.Edu.Unimagdalena.RSS`.
5. Acceder a la documentación de la API en la URL `https://localhost:5001/swagger`.
