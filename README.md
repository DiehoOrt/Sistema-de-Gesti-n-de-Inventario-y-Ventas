# Sistema de Gestión de Inventario y Ventas

Aplicación web empresarial desarrollada con ASP.NET Core 8.0 MVC para la gestión integral de inventario, ventas y distribución de productos electrónicos. Incluye control de stock en tiempo real, facturación electrónica con envío por correo y un dashboard analítico.

---

## Tecnologías

- **Backend:** C# / ASP.NET Core 8.0 MVC
- **ORM:** Entity Framework Core 8.0
- **Base de datos:** SQL Server (SQLEXPRESS)
- **Autenticación:** ASP.NET Core Identity
- **Frontend:** Razor Views, Bootstrap, jQuery
- **PDF:** Rotativa.AspNetCore
- **Correo electrónico:** Resend API

---

## Módulos

| Módulo | Descripción |
|--------|-------------|
| **Admin** | Gestión de usuarios, bloqueo/desbloqueo de cuentas |
| **Almacén** | CRUD de productos, categorías, movimientos de inventario e historial de precios |
| **Ventas** | Creación de órdenes, gestión de clientes, métodos de pago y facturas |
| **Dashboard** | Métricas de ventas, productos más vendidos, márgenes y rendimiento por vendedor |

---

## Arquitectura

El proyecto sigue una arquitectura en capas con separación clara de responsabilidades:

```
SamsungV1/               → Aplicación web (Controllers, Views, Areas)
Sistema.AccesoDatos/     → Capa de acceso a datos (Repository + Unit of Work)
Sistema.Models/          → Entidades de dominio y ViewModels
Sistema.Utilidades/      → Constantes, inicialización de roles y superusuario
```

**Patrones implementados:** Repository, Unit of Work, Dependency Injection, ViewModel.

---

## Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (SQLEXPRESS o superior)
- Cuenta en [Resend](https://resend.com) para el envío de correos

---

## Configuración

1. Clona el repositorio:
   ```bash
   git clone https://github.com/DiehoOrt/Sistema-de-Gesti-n-de-Inventario-y-Ventas.git
   cd repo
   ```

2. Copia el archivo de ejemplo y completa tus valores:
   ```bash
   cp SamsungV1/appsettings.json SamsungV1/appsettings.Development.json
   ```

3. Edita `appsettings.Development.json` con tus credenciales reales:
   ```json
   {
     "ConnectionStrings": {
       "ConexionSQL": "Server=TU_SERVIDOR\\SQLEXPRESS;Database=TU_BD;User ID=tu_usuario;Password=tu_contraseña;TrustServerCertificate=true;MultipleActiveResultSets=true"
     },
     "Resend": {
       "ApiToken": "tu_api_key_de_resend"
     },
     "Email": {
       "Destinatario": "correo_destino@ejemplo.com"
     },
     "SuperAdmin": {
       "Email": "admin@ejemplo.com",
       "Password": "TuContraseñaSegura123$"
     }
   }
   ```

4. Aplica las migraciones (se ejecutan automáticamente al iniciar la app) o manualmente:
   ```bash
   dotnet ef database update --project Sistema.AccesoDatos --startup-project SamsungV1
   ```

5. Ejecuta la aplicación:
   ```bash
   dotnet run --project SamsungV1
   ```

Al iniciar, la aplicación crea automáticamente los roles (`Admin`, `Almacen`, `Venta`) y el superusuario definido en la configuración.

---

## Estructura de roles

| Rol | Acceso |
|-----|--------|
| **Admin** | Gestión de usuarios y acceso completo |
| **Almacen** | Productos, inventario, categorías y movimientos |
| **Venta** | Órdenes de venta, clientes y facturas |

---

## Funcionalidades destacadas

- Control de stock con historial de movimientos y alertas de stock mínimo
- Generación de facturas en PDF con numeración única
- Envío automático de facturas por correo electrónico
- Dashboard con análisis de tendencias mensuales y márgenes de rentabilidad
- Historial de cambios de precios por producto
- Validación de identidad de clientes (formato DUI)
