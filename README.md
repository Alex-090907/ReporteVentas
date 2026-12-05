# Reporte de Ventas

Aplicación WinForms (C#) con Entity Framework Core (Database First)
sobre la base AdventureWorks2025 en SQL Server.

## Funciones
- Filtros por rango de fechas y nombre de cliente
- Exportación a CSV
- Vista previa e impresión con logotipo y número de página

## Capas
- UI: FrmReporte
- Servicios: consulta, exportación e impresión
- Datos: contexto y modelos generados por EF Core

## Cómo ejecutar
1. Descargar AdventureWorks2025.bak desde
   https://learn.microsoft.com/en-us/sql/samples/adventureworks-install-configure
2. Restaurarlo con SSMS (o con restaurar.sql, ajustando las rutas).
3. En Datos/AdventureWorksContext.cs, cambiar el nombre del servidor.
4. Abrir la solución en Visual Studio y presionar F5.

## Seguridad
Las consultas usan LINQ, que envía los valores como parámetros
y evita la inyección SQL.

## Autor
Alexis Vera