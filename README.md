# Sistema de Gestión - UaiDas TP3 Parte 2

## Descripción del Proyecto

Sistema de gestión empresarial desarrollado en **Avalonia UI** con **.NET 8** que implementa un sistema completo de login/logout con bloqueo de usuarios, gestión de productos y categorías, y logging de actividades. La aplicación utiliza **ADO.NET** para la conexión directa con **SQL Server**.

## Características Principales

### 🔐 Sistema de Autenticación (Ejercicio 3)
- **Login/Logout seguro** con hash de contraseñas SHA256
- **Bloqueo automático** después de 3 intentos fallidos
- **Desbloqueo de usuarios** solo por administradores
- **Gestión de usuarios** con roles (Admin/Usuario)

### 📦 Gestión de Productos y Categorías (Ejercicio 4)
- **CRUD completo** de productos y categorías
- **Validación de integridad** referencial
- **Interfaz intuitiva** con formularios y grillas
- **Búsqueda y filtrado** de datos

### 📊 Sistema de Auditoría (Ejercicio 5)
- **Log automático** de todas las operaciones (ABM, Login, Logout)
- **Registro detallado** con fecha, operación, usuario y detalles
- **Consultas de actividad** por usuario y rango de fechas
- **Interfaz de reportes** con filtros avanzados

## Tecnologías Utilizadas

- **Framework**: .NET 8
- **UI Framework**: Avalonia UI 11.3.6
- **Base de Datos**: SQL Server (localhost:1433)
- **Acceso a Datos**: ADO.NET con Microsoft.Data.SqlClient
- **Patrón de Arquitectura**: MVVM (Model-View-ViewModel)
- **Inyección de Dependencias**: Microsoft.Extensions.DependencyInjection
- **Linter**: EditorConfig para convenciones de código .NET 8

## Estructura del Proyecto

```
UaiDasTpn3Pt2/
├── Models/                 # Entidades de datos
│   ├── User.cs
│   ├── Product.cs
│   ├── Category.cs
│   └── ActivityLog.cs
├── DataAccess/            # Capa de acceso a datos (ADO.NET)
│   ├── DatabaseConnection.cs
│   ├── UserRepository.cs
│   ├── ProductRepository.cs
│   ├── CategoryRepository.cs
│   └── ActivityLogRepository.cs
├── Services/              # Lógica de negocio
│   ├── AuthService.cs
│   └── ProductService.cs
├── ViewModels/            # ViewModels para MVVM
│   ├── ViewModelBase.cs
│   ├── MainWindowViewModel.cs
│   ├── LoginViewModel.cs
│   ├── ProductViewModel.cs
│   ├── CategoryViewModel.cs
│   ├── ActivityLogViewModel.cs
│   └── UserManagementViewModel.cs
├── Views/                 # Vistas de la UI (XAML)
│   ├── LoginView.axaml
│   ├── ProductView.axaml
│   ├── CategoryView.axaml
│   ├── ActivityLogView.axaml
│   └── UserManagementView.axaml
├── Scripts/               # Scripts de base de datos
│   └── database_setup.sql
└── .editorconfig         # Configuración del linter
```

## Configuración de la Base de Datos

### Variables de Entorno

El sistema utiliza las siguientes variables de entorno para la conexión a la base de datos:

```bash
DB_SERVER=localhost,1433          # Servidor de base de datos (por defecto: localhost,1433)
DB_DATABASE=UaiDasTpn3Pt2        # Nombre de la base de datos (por defecto: UaiDasTpn3Pt2)
DB_USERNAME=sa                   # Usuario de SQL Server (por defecto: sa)
DB_PASSWORD=YourPassword123!     # Contraseña de SQL Server (por defecto: YourPassword123!)
DB_TRUST_CERTIFICATE=true       # Confiar en certificado del servidor (por defecto: true)
```

### Configuración del Script SQL

El archivo `Scripts/database_setup.sql` es **idempotente** y puede ejecutarse múltiples veces sin problemas. Contiene:

1. **Creación de base de datos** si no existe
2. **Creación de tablas** con todas las relaciones
3. **Índices** para optimizar consultas
4. **Datos iniciales** (usuarios, categorías, productos de ejemplo)
5. **Triggers** para auditoría automática

### Ejecución del Script

```bash
# Usando SQL Server Management Studio (SSMS)
# Abrir el archivo Scripts/database_setup.sql y ejecutarlo

# O usando sqlcmd desde terminal
sqlcmd -S localhost,1433 -U sa -P YourPassword123! -i Scripts/database_setup.sql
```

## Instalación y Configuración

### Prerrequisitos

1. **.NET 8 SDK** instalado
2. **SQL Server** ejecutándose en localhost:1433
3. **Usuario sa** con contraseña configurada
4. **IDE**: JetBrains Rider, Visual Studio, o VS Code

### Pasos de Instalación

1. **Clonar o descargar** el proyecto
```bash
cd UaiDasTpn3Pt2
```

2. **Configurar SQL Server** y asegurar que esté ejecutándose en puerto 1433

3. **Ejecutar el script de base de datos**
```bash
sqlcmd -S localhost,1433 -U sa -P YourPassword123! -i Scripts/database_setup.sql
```

4. **Configurar variables de entorno** (opcional si usa valores por defecto)
```bash
export DB_SERVER="localhost,1433"
export DB_DATABASE="UaiDasTpn3Pt2"
export DB_USERNAME="sa"
export DB_PASSWORD="YourPassword123!"
```

5. **Restaurar paquetes NuGet**
```bash
dotnet restore
```

6. **Compilar el proyecto**
```bash
dotnet build
```

7. **Ejecutar la aplicación**
```bash
dotnet run
```

## Usuarios por Defecto

El sistema viene con usuarios precargados:

| Usuario | Contraseña | Rol           | Descripción |
|---------|-----------|---------------|-------------|
| admin   | admin123  | Administrador | Puede gestionar usuarios y desbloquear cuentas |
| user    | user123   | Usuario       | Acceso estándar al sistema |

## Funcionalidades por Pantalla

### 🔐 Pantalla de Login
- Validación de credenciales con hash SHA256
- Control de intentos fallidos (máximo 3)
- Bloqueo automático de usuarios
- Mensajes informativos de estado

### 📦 Gestión de Productos
- Listado completo con búsqueda
- Formulario de creación/edición
- Validaciones de negocio
- Eliminación con confirmación
- Asociación obligatoria con categorías

### 🏷️ Gestión de Categorías
- CRUD completo de categorías
- Validación de eliminación (no se puede eliminar si tiene productos)
- Interfaz simplificada y eficiente

### 📊 Log de Actividades
- Visualización de todas las operaciones
- Filtrado por usuario y rango de fechas
- Detalles completos de cada actividad
- Actualización en tiempo real

### 👥 Gestión de Usuarios (Solo Administradores)
- Listado de todos los usuarios del sistema
- Creación de nuevos usuarios
- Desbloqueo de usuarios bloqueados
- Asignación de roles (Admin/Usuario)

## Linter y Convenciones de Código

El proyecto incluye un archivo `.editorconfig` que define:

- **Codificación**: UTF-8
- **Indentación**: 4 espacios para C#, 2 para XAML
- **Naming conventions**: PascalCase para métodos/propiedades, camelCase con _ para campos privados
- **Preferencias de código**: var solo cuando es evidente, llaves obligatorias, etc.
- **Formato**: Espaciado, nueva línea, ordenamiento de using statements

## Logging de Actividades

El sistema registra automáticamente las siguientes operaciones:

- **Autenticación**: Login exitoso, login fallido, logout, bloqueo de usuario
- **Productos**: Creación, actualización, eliminación
- **Categorías**: Creación, actualización, eliminación
- **Usuarios**: Creación, desbloqueo (solo admins)

Cada log incluye:
- **Fecha y hora** exacta
- **Operación** realizada
- **Usuario** que ejecutó la acción
- **Detalles** adicionales cuando corresponde

## Arquitectura del Sistema

### Patrón MVVM
- **Models**: Entidades de datos planas
- **Views**: Interfaces de usuario en XAML
- **ViewModels**: Lógica de presentación y comandos

### Capa de Datos (ADO.NET)
- **Repositories**: Acceso directo a base de datos con SqlCommand
- **Connection Management**: Pool de conexiones optimizado
- **Transaccional**: Operaciones seguras con manejo de errores

### Servicios de Negocio
- **AuthService**: Manejo de autenticación y autorización
- **ProductService**: Lógica de negocio para productos/categorías

## Seguridad

- **Contraseñas hasheadas** con SHA256
- **Validación de entrada** en todos los formularios
- **Control de acceso** basado en roles
- **Logging de seguridad** para auditoría
- **Manejo seguro** de conexiones a base de datos

## Manejo de Errores

- **Try-catch** completo en todas las operaciones de base de datos
- **Mensajes informativos** para el usuario
- **Logging** de errores para debugging
- **Validaciones** tanto en cliente como en base de datos

## Notas de Desarrollo

- El proyecto está desarrollado siguiendo las mejores prácticas de .NET 8
- Utiliza async/await para operaciones no bloqueantes
- Implementa INotifyPropertyChanged para binding automático
- Separación clara de responsabilidades entre capas
- Código limpio y bien documentado

## Autor

**Tomás Pais** - Desarrollo y Arquitectura de Software - UaiDas TP3 Parte 2

---

*Sistema desarrollado para macOS usando Avalonia UI como alternativa multiplataforma a Windows Forms, cumpliendo con todos los requerimientos del TP3 utilizando ADO.NET para acceso a datos y SQL Server como motor de base de datos.*
