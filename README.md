# Sistema de Gestión Académica (Desktop)

Aplicación de escritorio desarrollada bajo la arquitectura **Windows Forms (.NET)** para la administración integral de procesos educativos. Diseñada para operar en entornos locales de alto rendimiento, permitiendo el control de matrículas, calificaciones y gestión docente.

Descripción 

El sistema centraliza la información académica sustituyendo procesos manuales por un flujo de trabajo digital automatizado. Se enfoca en la integridad de los datos y una experiencia de usuario (UX) nativa de Windows.

Arquitectura: MVC (Modelo, Vista Controlador)
              Interfaz: Windows Forms con controles personalizados para mejorar la usabilidad.
              Reportes: Generación de boletines y listas oficiales.

Stack Tecnológico

Lenguaje: C#
Framework: .NET Framework / .NET Core
Base de Datos: SQL Server
UI: Windows Forms (WinForms)
Patrón de Acceso a Datos: ADO.NET / Entity Framework

Funcionalidades Principales

Gestión de Estudiantes: Académica.
Módulo Académico: Asignación de cursos, materias y docentes.
Control de Notas: Registro de calificaciones por periodos.
Seguridad: Sistema de login con roles y permisos encriptados.

Requisitos de Instalación

1.  Clonar el repositorio.
2.  Abrir el archivo de solución (`.sln`) con Visual Studio 2022.
3.  Restaurar los paquetes NuGet.
4.  Ejecutar el script de base de datos incluido en la carpeta `/Database` (si aplica).
5.  Compilar y ejecutar.
