<#
.SYNOPSIS
    Empaqueta e instala localmente la plantilla 'hexapi8'.

.DESCRIPTION
    Valida que la plantilla compile, genera el paquete NuGet de tipo Template
    y lo instala con 'dotnet new install'. También permite instalar directamente
    desde la carpeta, desinstalar o ejecutar una prueba de generación.

.PARAMETER Local
    Instala la plantilla directamente desde la carpeta, sin generar el .nupkg.

.PARAMETER NoBuild
    Omite el build de validación previo.

.PARAMETER Uninstall
    Solo desinstala la plantilla y termina.

.PARAMETER Test
    Después de instalar, genera un proyecto temporal y lo compila.

.EXAMPLE
    ./scripts/pack-install-template.ps1

.EXAMPLE
    ./scripts/pack-install-template.ps1 -Local -Test
#>
[CmdletBinding()]
param(
    [switch]$Local,
    [switch]$NoBuild,
    [switch]$Uninstall,
    [switch]$Test
)

$ErrorActionPreference = 'Stop'

$scriptDir       = Split-Path -Parent $MyInvocation.MyCommand.Path
$templateRoot    = Resolve-Path (Join-Path $scriptDir '..')
$packageProject  = Join-Path $templateRoot 'HexApiBase.Templates.csproj'
$solution        = Join-Path $templateRoot 'HexApiBase.sln'
$artifactsDir    = Join-Path $templateRoot 'artifacts'
$packageId       = 'HexApiBase.Templates'
$templateShortName = 'hexapi8'

function Write-Info  { param([string]$Message) Write-Host "`n==> $Message" -ForegroundColor Cyan }
function Write-Ok    { param([string]$Message) Write-Host $Message -ForegroundColor Green }
function Write-Warn2 { param([string]$Message) Write-Host $Message -ForegroundColor Yellow }

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'No se encontró el SDK de .NET en el PATH.'
}

function Uninstall-Template {
    Write-Info 'Desinstalando versiones previas de la plantilla'
    & dotnet new uninstall $packageId 2>$null | Out-Null
    & dotnet new uninstall $templateRoot 2>$null | Out-Null
    Write-Ok 'Desinstalación previa completada (si existía).'
}

if ($Uninstall) {
    Uninstall-Template
    Write-Ok 'Listo.'
    return
}

if (-not $NoBuild) {
    Write-Info 'Validando que la plantilla compile'
    & dotnet build $solution --nologo -v minimal
    if ($LASTEXITCODE -ne 0) { throw 'La plantilla no compila. Corrija los errores antes de empaquetar.' }
    Write-Ok 'Compilación correcta.'
}

Uninstall-Template

if ($Local) {
    Write-Info "Instalando la plantilla desde la carpeta $templateRoot"
    & dotnet new install $templateRoot
    if ($LASTEXITCODE -ne 0) { throw 'Falló la instalación desde la carpeta.' }
}
else {
    Write-Info 'Empaquetando la plantilla'
    if (Test-Path $artifactsDir) { Remove-Item $artifactsDir -Recurse -Force }
    & dotnet pack $packageProject -o $artifactsDir --nologo -v minimal
    if ($LASTEXITCODE -ne 0) { throw 'Falló el empaquetado de la plantilla.' }

    $nupkg = Get-ChildItem -Path $artifactsDir -Filter "$packageId.*.nupkg" | Select-Object -First 1
    if (-not $nupkg) { throw 'No se generó el paquete .nupkg.' }

    Write-Ok "Paquete generado: $($nupkg.FullName)"
    Write-Info 'Instalando la plantilla desde el paquete'
    & dotnet new install $nupkg.FullName
    if ($LASTEXITCODE -ne 0) { throw 'Falló la instalación del paquete.' }
}

Write-Info "Plantillas instaladas que coinciden con '$templateShortName'"
& dotnet new list $templateShortName

if ($Test) {
    $testDir = Join-Path ([System.IO.Path]::GetTempPath()) ([System.Guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $testDir | Out-Null
    Write-Info "Generando proyecto de prueba en $testDir"
    Push-Location $testDir
    try {
        & dotnet new $templateShortName -n PruebaPlantilla
        if ($LASTEXITCODE -ne 0) { throw 'Falló la generación del proyecto de prueba.' }

        Push-Location (Join-Path $testDir 'PruebaPlantilla')
        try {
            & dotnet build --nologo -v minimal
            if ($LASTEXITCODE -ne 0) { throw 'El proyecto generado no compila.' }
            Write-Ok 'Proyecto de prueba compilado correctamente.'
        }
        finally { Pop-Location }
    }
    finally { Pop-Location }

    Remove-Item $testDir -Recurse -Force
    Write-Ok 'Directorio de prueba eliminado.'
}

Write-Ok "`nPlantilla lista para usarse."
Write-Host @"

Crear un proyecto nuevo:
  dotnet new $templateShortName -n MiNuevoProyecto

Opciones disponibles:
  dotnet new $templateShortName --help

Ejemplo sin el módulo de ejemplo y sin MCP:
  dotnet new $templateShortName -n MiNuevoProyecto --incluirModuloEjemplo false --incluirMcp false
"@
