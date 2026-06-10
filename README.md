# Soft Restaurant 607

Aplicacion de escritorio para consultar y exportar la informacion del formato 607 desde una base de datos de Soft Restaurant.

El proyecto fue desarrollado en Windows con interfaz WinForms y componentes DevExpress, orientado a uso operativo local en restaurantes o equipos administrativos que necesitan consultar comprobantes en un rango de fechas, exportarlos a Excel y generar un reporte imprimible.

## Caracteristicas

- Consulta de informacion 607 por rango de fechas.
- Filtro correcto para campos `fecha` con hora:
  - `fecha >= desde`
  - `fecha < hasta + 1 dia`
- Exportacion a Excel.
- Vista previa e impresion de reporte.
- Pantalla de configuracion de conexion al primer inicio.
- Edicion posterior de la conexion desde la aplicacion.
- Instalador `EXE` con acceso directo de escritorio.
- Pantalla final del instalador con branding de itSoluclick SRL.

## Columnas consultadas

La consulta del proyecto recupera estas columnas:

- `cancelado`
- `estacion`
- `folio`
- `convert(date, fecha) as fecha`
- `ncf`
- `clientes.nombre`
- `rfc`
- `subtotal`
- `TOTALIMPUESTO1`
- `total`
- `efectivo`
- `tarjeta`
- `vales`
- `otros`
- `propina`

El script fue ajustado para permitir registros con `ncf` vacio o `null`.

## Estructura del proyecto

- `SoftRestaurant607.sln`
  - Solucion principal.
- `SoftRestaurant607.App`
  - Aplicacion de escritorio WinForms.
  - Formularios principales, UI, exportacion e impresion.
- `SoftRestaurant607.Core`
  - Logica de negocio, configuracion, acceso a datos y definicion de consulta.
- `SoftRestaurant607.Tests`
  - Pruebas simples de verificacion para logica critica del nucleo.
- `Installer`
  - Scripts y recursos del instalador.
- `BuildInstaller.ps1`
  - Script para compilar y generar el instalador.

## Requisitos

- Windows
- .NET Framework 4.8 o superior
- DevExpress 24.2 instalado en la maquina de compilacion
- Acceso a SQL Server donde resida la base de datos de Soft Restaurant

## Configuracion de conexion

La aplicacion no usa `App.config` para guardar la conexion del usuario final.

La conexion se guarda localmente en el perfil del usuario:

`%LocalAppData%\SoftRestaurant607\connection-settings.json`

Si ocurre un error de inicio o de conexion, la aplicacion deja trazas en:

- `%LocalAppData%\SoftRestaurant607\startup-error.log`
- `%LocalAppData%\SoftRestaurant607\connection-error.log`

## Compilar el proyecto

Desde PowerShell en la raiz del repositorio:

```powershell
dotnet build .\SoftRestaurant607.App\SoftRestaurant607.App.csproj -c Release
```

## Ejecutar pruebas

```powershell
dotnet run --project .\SoftRestaurant607.Tests\SoftRestaurant607.Tests.csproj
```

## Generar instalador

```powershell
powershell -ExecutionPolicy Bypass -File .\BuildInstaller.ps1
```

El instalador generado queda en:

`artifacts\installer\SoftRestaurant607-Setup.exe`

## Instalacion

Al instalar:

- se copia la aplicacion en la carpeta local del usuario
- se crea acceso directo en escritorio
- se crea acceso en menu inicio
- se muestra una pantalla final con logo y datos de itSoluclick SRL

## Uso basico

1. Abrir la aplicacion.
2. Configurar la conexion si es el primer inicio.
3. Indicar fecha `Desde` y `Hasta`.
4. Consultar los datos.
5. Exportar a Excel o imprimir el reporte.

## Notas tecnicas

- El proyecto fue ajustado para evitar errores de carga que se presentaban con combinaciones incorrectas de runtime y ensamblados de DevExpress.
- La salida final se oriento a `net48` para una compatibilidad mas estable con WinForms clasico, SQL Server y DevExpress Framework en este entorno.
- Los artefactos generados (`bin`, `obj`, `artifacts`) no se versionan.

## Creditos

Desarrollado por itSoluclick SRL  
Sitio web: [https://itsoluclick.com/](https://itsoluclick.com/)  
Telefono de ventas: `1-809-563-9180`
