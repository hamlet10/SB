<#
.SINOPSIS
    Inicia el backend (API de .NET) y el frontend (React con Vite) del Sistema de Gestion
    de Pagos de Empleados.

.DESCRIPCION
    Verifica los requisitos, instala las dependencias del frontend si hacen falta, levanta
    los dos proyectos en ventanas separadas, espera a que la API responda y abre el
    navegador en la aplicacion web. Al presionar Ctrl+C en esta ventana se detienen ambos
    proyectos.

.EJEMPLO
    .\iniciar.ps1
    Inicia el backend y el frontend.

.EJEMPLO
    .\iniciar.ps1 -SoloBackend
    Inicia unicamente la API.

.EJEMPLO
    .\iniciar.ps1 -PuertoApi 5090 -PuertoWeb 5174 -SinNavegador
    Inicia ambos proyectos en puertos alternos y no abre el navegador.
#>

# Las funciones auxiliares usan verbos en espanol de forma deliberada, en linea con el
# resto de la solucion; el analizador de PowerShell solo reconoce el catalogo en ingles.
[Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSUseApprovedVerbs', '')]
[CmdletBinding()]
param(
    [switch] $SoloBackend,
    [switch] $SoloFrontend,
    [switch] $SinNavegador,
    [int]    $PuertoApi = 5080,
    [int]    $PuertoWeb = 5173,
    [int]    $SegundosDeEsperaApi = 120
)

$ErrorActionPreference = 'Stop'

$RaizDelProyecto   = $PSScriptRoot
$RutaApi           = Join-Path $RaizDelProyecto 'src\SB.GestionPagos.Api'
$RutaWeb           = Join-Path $RaizDelProyecto 'sb-gestion-pagos-web'
$DireccionApi      = "http://localhost:$PuertoApi"
$DireccionWeb      = "http://localhost:$PuertoWeb"
$ProcesosIniciados = New-Object System.Collections.ArrayList

# ---------------------------------------------------------------------------
# Presentacion en consola
# ---------------------------------------------------------------------------

function Escribir-Titulo([string] $Texto) {
    Write-Host ''
    Write-Host "  $Texto" -ForegroundColor Cyan
    Write-Host ('  ' + ('-' * $Texto.Length)) -ForegroundColor DarkCyan
}

function Escribir-Paso([string] $Texto) {
    Write-Host "  -  $Texto" -ForegroundColor Gray
}

function Escribir-Exito([string] $Texto) {
    Write-Host "  OK $Texto" -ForegroundColor Green
}

function Escribir-Aviso([string] $Texto) {
    Write-Host "  !  $Texto" -ForegroundColor Yellow
}

function Escribir-Falla([string] $Texto) {
    Write-Host "  X  $Texto" -ForegroundColor Red
}

# ---------------------------------------------------------------------------
# Verificaciones previas
# ---------------------------------------------------------------------------

function Obtener-RutaDeComando([string] $Nombre) {
    try { return (Get-Command $Nombre -ErrorAction Stop).Source }
    catch { return $null }
}

function Confirmar-Requisitos {
    Escribir-Titulo 'Verificando requisitos'

    $faltantes = New-Object System.Collections.ArrayList

    if ($null -eq (Obtener-RutaDeComando 'dotnet')) {
        [void] $faltantes.Add('dotnet (SDK de .NET 8 o superior): https://dotnet.microsoft.com/download')
    }
    else {
        Escribir-Exito ('SDK de .NET ' + (& dotnet --version).Trim())
    }

    if (-not $SoloBackend) {
        if ($null -eq (Obtener-RutaDeComando 'node')) {
            [void] $faltantes.Add('node (Node.js 20 o superior): https://nodejs.org')
        }
        else {
            Escribir-Exito ('Node.js ' + (& node --version).Trim())
        }

        if ($null -eq (Obtener-RutaDeComando 'npm')) {
            [void] $faltantes.Add('npm (se instala junto con Node.js)')
        }
        else {
            Escribir-Exito ('npm ' + (& npm --version).Trim())
        }
    }

    if ($faltantes.Count -gt 0) {
        Escribir-Falla 'Faltan requisitos para iniciar la solucion:'
        foreach ($faltante in $faltantes) {
            Write-Host "     - $faltante" -ForegroundColor Red
        }
        exit 1
    }
}

function Confirmar-PuertoLibre([int] $Puerto, [string] $Descripcion) {
    $conexion = Get-NetTCPConnection -LocalPort $Puerto -State Listen -ErrorAction SilentlyContinue
    if ($null -ne $conexion) {
        Escribir-Falla "El puerto $Puerto ($Descripcion) ya esta en uso."
        Escribir-Aviso 'Detenga el proceso que lo ocupa o indique otro puerto con -PuertoApi / -PuertoWeb.'
        exit 1
    }
}

# ---------------------------------------------------------------------------
# Preparacion del frontend
# ---------------------------------------------------------------------------

function Restaurar-DependenciasWeb {
    if (Test-Path (Join-Path $RutaWeb 'node_modules')) {
        Escribir-Exito 'Dependencias del frontend ya instaladas'
        return
    }

    Escribir-Paso 'Instalando dependencias del frontend (npm install)...'
    Push-Location $RutaWeb
    try {
        & npm install
        if ($LASTEXITCODE -ne 0) {
            Escribir-Falla 'Fallo la instalacion de dependencias del frontend.'
            exit 1
        }
    }
    finally {
        Pop-Location
    }

    Escribir-Exito 'Dependencias del frontend instaladas'
}

function Sincronizar-DireccionApiEnFrontend {
    # El frontend lee la direccion de la API desde la variable VITE_URL_API. El archivo
    # .env del repositorio solo se reescribe cuando se pide un puerto distinto al de por
    # defecto, para no modificar la configuracion entregada sin necesidad.
    if ($PuertoApi -eq 5080) { return }

    $contenido = @(
        '# URL base de la API. Ajustela si la API se publica en otro puerto o servidor.',
        "VITE_URL_API=$DireccionApi"
    ) -join [Environment]::NewLine

    Set-Content -Path (Join-Path $RutaWeb '.env') -Value $contenido -Encoding utf8
    Escribir-Aviso "Se actualizo sb-gestion-pagos-web\.env con VITE_URL_API=$DireccionApi"
}

# ---------------------------------------------------------------------------
# Arranque y parada de los proyectos
# ---------------------------------------------------------------------------

function Iniciar-EnVentana([string] $Titulo, [string] $Directorio, [string] $Comando) {
    # Cada proyecto corre en su propia ventana para poder leer sus registros por separado.
    # -NoExit deja la ventana abierta si el proceso termina con error, de modo que el
    # mensaje siga visible.
    $guion = "`$Host.UI.RawUI.WindowTitle = '$Titulo'; Set-Location '$Directorio'; $Comando"

    return Start-Process -FilePath 'powershell.exe' `
                         -ArgumentList '-NoExit', '-NoProfile', '-Command', $guion `
                         -PassThru
}

function Esperar-RespuestaDeApi {
    Escribir-Paso "Esperando a que la API responda en $DireccionApi ..."

    $limite = (Get-Date).AddSeconds($SegundosDeEsperaApi)
    while ((Get-Date) -lt $limite) {
        try {
            # Cualquier respuesta HTTP indica que el servidor ya escucha; el codigo de
            # estado de la ruta raiz no importa.
            Invoke-WebRequest -Uri $DireccionApi -UseBasicParsing -TimeoutSec 5 | Out-Null
            return $true
        }
        catch {
            if ($null -ne $_.Exception.Response) { return $true }
        }

        Start-Sleep -Milliseconds 700
    }

    return $false
}

function Detener-Procesos {
    if ($ProcesosIniciados.Count -eq 0) { return }

    Escribir-Titulo 'Deteniendo la solucion'
    foreach ($proceso in $ProcesosIniciados) {
        if ($null -eq $proceso) { continue }
        try {
            if (-not $proceso.HasExited) {
                # /T cierra tambien los procesos hijos: dotnet run y vite arrancan uno.
                & taskkill.exe /PID $proceso.Id /T /F | Out-Null
            }
        }
        catch {
            Escribir-Aviso "No se pudo detener el proceso $($proceso.Id): $($_.Exception.Message)"
        }
    }

    [void] $ProcesosIniciados.Clear()
    Escribir-Exito 'Procesos detenidos'
}

# ---------------------------------------------------------------------------
# Flujo principal
# ---------------------------------------------------------------------------

Write-Host ''
Write-Host '  ===========================================================' -ForegroundColor Cyan
Write-Host '   Sistema de Gestion de Pagos de Empleados' -ForegroundColor Cyan
Write-Host '   Superintendencia de Bancos' -ForegroundColor Cyan
Write-Host '  ===========================================================' -ForegroundColor Cyan

if ($SoloBackend -and $SoloFrontend) {
    Escribir-Falla 'No puede combinar -SoloBackend con -SoloFrontend.'
    exit 1
}

Confirmar-Requisitos

try {
    if (-not $SoloFrontend) {
        Confirmar-PuertoLibre -Puerto $PuertoApi -Descripcion 'API'
    }

    if (-not $SoloBackend) {
        Confirmar-PuertoLibre -Puerto $PuertoWeb -Descripcion 'aplicacion web'
        Restaurar-DependenciasWeb
        Sincronizar-DireccionApiEnFrontend
    }

    Escribir-Titulo 'Iniciando proyectos'

    if (-not $SoloFrontend) {
        Escribir-Paso 'Backend: dotnet run (SB.GestionPagos.Api)'
        [void] $ProcesosIniciados.Add((Iniciar-EnVentana `
            -Titulo     'SB Gestion Pagos - API' `
            -Directorio $RutaApi `
            -Comando    "dotnet run --urls '$DireccionApi'"))

        if (-not (Esperar-RespuestaDeApi)) {
            Escribir-Falla "La API no respondio en $SegundosDeEsperaApi segundos. Revise la ventana 'SB Gestion Pagos - API'."
            Detener-Procesos
            exit 1
        }

        Escribir-Exito "API en      $DireccionApi"
        Escribir-Exito "Swagger en  $DireccionApi/swagger"
    }

    if (-not $SoloBackend) {
        Escribir-Paso 'Frontend: vite (sb-gestion-pagos-web)'
        # Se invoca vite directamente y no "npm run dev -- ...": al pasar por npm en
        # Windows el separador -- se pierde y el puerto llega a vite como argumento
        # posicional, es decir como carpeta raiz del proyecto. El guion "dev" del
        # package.json ejecuta exactamente este mismo comando.
        [void] $ProcesosIniciados.Add((Iniciar-EnVentana `
            -Titulo     'SB Gestion Pagos - Web' `
            -Directorio $RutaWeb `
            -Comando    "npx vite --port $PuertoWeb --strictPort"))

        Start-Sleep -Seconds 3
        Escribir-Exito "Aplicacion en $DireccionWeb"

        if (-not $SinNavegador) {
            Start-Process $DireccionWeb | Out-Null
        }
    }

    Escribir-Titulo 'Solucion en ejecucion'
    Write-Host '   Credenciales de ejemplo:' -ForegroundColor Gray
    Write-Host '     administrador / Admin*2025     acceso total' -ForegroundColor Gray
    Write-Host '     usuario       / Usuario*2025   solo consulta' -ForegroundColor Gray
    Write-Host ''
    Write-Host '   Presione Ctrl+C para detener ambos proyectos.' -ForegroundColor DarkGray
    Write-Host ''

    while ($true) {
        Start-Sleep -Seconds 1

        $terminados = @($ProcesosIniciados | Where-Object { $null -ne $_ -and $_.HasExited })
        if ($terminados.Count -gt 0) {
            Escribir-Aviso 'Uno de los proyectos termino. Se detiene el resto.'
            break
        }
    }
}
finally {
    Detener-Procesos
}
