#!/usr/bin/env bash
#
# Inicia el backend (API de .NET) y el frontend (React con Vite) del Sistema de Gestion
# de Pagos de Empleados. Equivalente de iniciar.ps1 para Git Bash, Linux y macOS.
#
# Uso:
#   ./iniciar.sh                        inicia backend y frontend
#   ./iniciar.sh --solo-backend         inicia unicamente la API
#   ./iniciar.sh --solo-frontend        inicia unicamente la aplicacion web
#   ./iniciar.sh --puerto-api 5090      usa otro puerto para la API
#   ./iniciar.sh --puerto-web 5174      usa otro puerto para la aplicacion web
#
# Ambos proyectos escriben sus registros en la carpeta registros/ y se detienen juntos
# con Ctrl+C.

set -o errexit
set -o nounset
set -o pipefail

RAIZ_DEL_PROYECTO="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
RUTA_API="${RAIZ_DEL_PROYECTO}/src/SB.GestionPagos.Api"
RUTA_WEB="${RAIZ_DEL_PROYECTO}/sb-gestion-pagos-web"
RUTA_REGISTROS="${RAIZ_DEL_PROYECTO}/registros"

solo_backend=0
solo_frontend=0
puerto_api=5080
puerto_web=5173
segundos_de_espera_api=120

identificador_api=""
identificador_web=""

# ---------------------------------------------------------------------------
# Presentacion en consola
# ---------------------------------------------------------------------------

if [ -t 1 ]; then
  COLOR_TITULO=$'\033[36m'; COLOR_EXITO=$'\033[32m'; COLOR_AVISO=$'\033[33m'
  COLOR_FALLA=$'\033[31m';  COLOR_TENUE=$'\033[90m'; COLOR_FIN=$'\033[0m'
else
  COLOR_TITULO=""; COLOR_EXITO=""; COLOR_AVISO=""
  COLOR_FALLA="";  COLOR_TENUE=""; COLOR_FIN=""
fi

escribir_titulo() { printf '\n%s  %s%s\n' "${COLOR_TITULO}" "$1" "${COLOR_FIN}"; }
escribir_paso()   { printf '%s  -  %s%s\n' "${COLOR_TENUE}" "$1" "${COLOR_FIN}"; }
escribir_exito()  { printf '%s  OK %s%s\n' "${COLOR_EXITO}" "$1" "${COLOR_FIN}"; }
escribir_aviso()  { printf '%s  !  %s%s\n' "${COLOR_AVISO}" "$1" "${COLOR_FIN}"; }
escribir_falla()  { printf '%s  X  %s%s\n' "${COLOR_FALLA}" "$1" "${COLOR_FIN}"; }

# ---------------------------------------------------------------------------
# Argumentos
# ---------------------------------------------------------------------------

while [ $# -gt 0 ]; do
  case "$1" in
    --solo-backend)  solo_backend=1; shift ;;
    --solo-frontend) solo_frontend=1; shift ;;
    --puerto-api)    puerto_api="$2"; shift 2 ;;
    --puerto-web)    puerto_web="$2"; shift 2 ;;
    -h|--ayuda|--help)
      sed -n '3,17p' "${BASH_SOURCE[0]}" | sed 's/^# \{0,1\}//'
      exit 0
      ;;
    *)
      escribir_falla "Argumento no reconocido: $1"
      exit 1
      ;;
  esac
done

if [ "${solo_backend}" -eq 1 ] && [ "${solo_frontend}" -eq 1 ]; then
  escribir_falla "No puede combinar --solo-backend con --solo-frontend."
  exit 1
fi

direccion_api="http://localhost:${puerto_api}"
direccion_web="http://localhost:${puerto_web}"

# ---------------------------------------------------------------------------
# Verificaciones previas
# ---------------------------------------------------------------------------

# setsid agrupa el proceso y sus hijos para poder detenerlos juntos. No existe en Git
# Bash, asi que se usa solo cuando esta disponible.
if command -v setsid > /dev/null 2>&1; then
  LANZADOR_AISLADO="setsid"
else
  LANZADOR_AISLADO=""
fi

confirmar_requisitos() {
  escribir_titulo "Verificando requisitos"
  local faltantes=()

  if command -v dotnet > /dev/null 2>&1; then
    escribir_exito "SDK de .NET $(dotnet --version)"
  else
    faltantes+=("dotnet (SDK de .NET 8 o superior): https://dotnet.microsoft.com/download")
  fi

  if [ "${solo_backend}" -eq 0 ]; then
    if command -v node > /dev/null 2>&1; then
      escribir_exito "Node.js $(node --version)"
    else
      faltantes+=("node (Node.js 20 o superior): https://nodejs.org")
    fi

    if command -v npm > /dev/null 2>&1; then
      escribir_exito "npm $(npm --version)"
    else
      faltantes+=("npm (se instala junto con Node.js)")
    fi
  fi

  if [ "${#faltantes[@]}" -gt 0 ]; then
    escribir_falla "Faltan requisitos para iniciar la solucion:"
    local faltante
    for faltante in "${faltantes[@]}"; do
      printf '%s     - %s%s\n' "${COLOR_FALLA}" "${faltante}" "${COLOR_FIN}"
    done
    exit 1
  fi
}

# ---------------------------------------------------------------------------
# Preparacion del frontend
# ---------------------------------------------------------------------------

restaurar_dependencias_web() {
  if [ -d "${RUTA_WEB}/node_modules" ]; then
    escribir_exito "Dependencias del frontend ya instaladas"
    return
  fi

  escribir_paso "Instalando dependencias del frontend (npm install)..."
  ( cd "${RUTA_WEB}" && npm install )
  escribir_exito "Dependencias del frontend instaladas"
}

sincronizar_direccion_api_en_frontend() {
  # El frontend lee la direccion de la API desde la variable VITE_URL_API. El archivo
  # .env del repositorio solo se reescribe cuando se pide un puerto distinto al de por
  # defecto, para no modificar la configuracion entregada sin necesidad.
  if [ "${puerto_api}" -eq 5080 ]; then
    return
  fi

  {
    echo "# URL base de la API. Ajustela si la API se publica en otro puerto o servidor."
    echo "VITE_URL_API=${direccion_api}"
  } > "${RUTA_WEB}/.env"

  escribir_aviso "Se actualizo sb-gestion-pagos-web/.env con VITE_URL_API=${direccion_api}"
}

# ---------------------------------------------------------------------------
# Arranque y parada de los proyectos
# ---------------------------------------------------------------------------

esperar_respuesta_de_api() {
  escribir_paso "Esperando a que la API responda en ${direccion_api} ..."

  local intentos=$(( segundos_de_espera_api * 10 / 7 ))
  local intento
  for (( intento = 0; intento < intentos; intento++ )); do
    # Cualquier respuesta HTTP indica que el servidor ya escucha; el codigo de estado
    # de la ruta raiz no importa.
    if curl --silent --output /dev/null --max-time 5 "${direccion_api}"; then
      return 0
    fi
    sleep 0.7
  done

  return 1
}

detener_procesos() {
  local codigo=$?
  trap - EXIT INT TERM

  if [ -n "${identificador_api}${identificador_web}" ]; then
    escribir_titulo "Deteniendo la solucion"
    local identificador
    for identificador in "${identificador_api}" "${identificador_web}"; do
      if [ -n "${identificador}" ] && kill -0 "${identificador}" 2> /dev/null; then
        # dotnet run y vite arrancan procesos hijos: se termina el grupo completo cuando
        # setsid estuvo disponible y, en cualquier caso, los descendientes directos.
        kill -- "-${identificador}" 2> /dev/null || true
        if command -v pkill > /dev/null 2>&1; then
          pkill -P "${identificador}" 2> /dev/null || true
        fi
        kill "${identificador}" 2> /dev/null || true
      fi
    done
    wait 2> /dev/null || true
    escribir_exito "Procesos detenidos"
  fi

  exit "${codigo}"
}

# ---------------------------------------------------------------------------
# Flujo principal
# ---------------------------------------------------------------------------

printf '\n%s  ===========================================================\n' "${COLOR_TITULO}"
printf '   Sistema de Gestion de Pagos de Empleados\n'
printf '   Superintendencia de Bancos\n'
printf '  ===========================================================%s\n' "${COLOR_FIN}"

confirmar_requisitos

if [ "${solo_backend}" -eq 0 ]; then
  restaurar_dependencias_web
  sincronizar_direccion_api_en_frontend
fi

mkdir -p "${RUTA_REGISTROS}"
trap detener_procesos EXIT INT TERM

escribir_titulo "Iniciando proyectos"

if [ "${solo_frontend}" -eq 0 ]; then
  escribir_paso "Backend: dotnet run (SB.GestionPagos.Api)"
  ( cd "${RUTA_API}" && exec ${LANZADOR_AISLADO} dotnet run --urls "${direccion_api}" ) \
    > "${RUTA_REGISTROS}/api.log" 2>&1 &
  identificador_api=$!

  if ! esperar_respuesta_de_api; then
    escribir_falla "La API no respondio en ${segundos_de_espera_api} segundos."
    escribir_aviso "Revise ${RUTA_REGISTROS}/api.log"
    exit 1
  fi

  escribir_exito "API en      ${direccion_api}"
  escribir_exito "Swagger en  ${direccion_api}/swagger"
  escribir_paso  "Registro:   registros/api.log"
fi

if [ "${solo_backend}" -eq 0 ]; then
  escribir_paso "Frontend: vite (sb-gestion-pagos-web)"
  # Se invoca vite directamente y no "npm run dev -- ...": al pasar por npm en Windows el
  # separador -- se pierde y el puerto llega a vite como argumento posicional, es decir
  # como carpeta raiz del proyecto. El guion "dev" del package.json ejecuta este mismo
  # comando.
  ( cd "${RUTA_WEB}" && exec ${LANZADOR_AISLADO} npx vite --port "${puerto_web}" --strictPort ) \
    > "${RUTA_REGISTROS}/web.log" 2>&1 &
  identificador_web=$!

  sleep 3
  escribir_exito "Aplicacion en ${direccion_web}"
  escribir_paso  "Registro:     registros/web.log"
fi

escribir_titulo "Solucion en ejecucion"
printf '%s   Credenciales de ejemplo:\n' "${COLOR_TENUE}"
printf '     administrador / Admin*2025     acceso total\n'
printf '     usuario       / Usuario*2025   solo consulta\n\n'
printf '   Presione Ctrl+C para detener ambos proyectos.%s\n\n' "${COLOR_FIN}"

wait
