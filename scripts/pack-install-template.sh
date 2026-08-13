#!/usr/bin/env bash
# ─────────────────────────────────────────────────────────────────────────────
# Empaqueta e instala localmente la plantilla 'hexapi8'.
#
# Uso:
#   ./scripts/pack-install-template.sh              # valida, empaqueta (nupkg) e instala
#   ./scripts/pack-install-template.sh --local      # instala directamente desde la carpeta
#   ./scripts/pack-install-template.sh --no-build   # omite el build de validación
#   ./scripts/pack-install-template.sh --uninstall  # desinstala la plantilla
#   ./scripts/pack-install-template.sh --test       # instala y genera un proyecto de prueba
# ─────────────────────────────────────────────────────────────────────────────
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
TEMPLATE_ROOT="$(cd "${SCRIPT_DIR}/.." && pwd)"
PACKAGE_PROJECT="${TEMPLATE_ROOT}/HexApiBase.Templates.csproj"
SOLUTION="${TEMPLATE_ROOT}/HexApiBase.sln"
ARTIFACTS_DIR="${TEMPLATE_ROOT}/artifacts"
PACKAGE_ID="HexApiBase.Templates"
TEMPLATE_SHORT_NAME="hexapi8"

MODO_LOCAL=false
EJECUTAR_BUILD=true
SOLO_DESINSTALAR=false
EJECUTAR_PRUEBA=false

for argumento in "$@"; do
  case "${argumento}" in
    --local)     MODO_LOCAL=true ;;
    --no-build)  EJECUTAR_BUILD=false ;;
    --uninstall) SOLO_DESINSTALAR=true ;;
    --test)      EJECUTAR_PRUEBA=true ;;
    -h|--help)
      grep '^#' "${BASH_SOURCE[0]}" | sed 's/^# \{0,1\}//'
      exit 0
      ;;
    *)
      echo "Argumento no reconocido: ${argumento}" >&2
      exit 1
      ;;
  esac
done

info()  { printf '\n\033[1;34m==> %s\033[0m\n' "$1"; }
ok()    { printf '\033[1;32m%s\033[0m\n' "$1"; }
warn()  { printf '\033[1;33m%s\033[0m\n' "$1"; }
error() { printf '\033[1;31m%s\033[0m\n' "$1" >&2; }

if ! command -v dotnet >/dev/null 2>&1; then
  error "No se encontró el SDK de .NET en el PATH."
  exit 1
fi

desinstalar_si_existe() {
  info "Desinstalando versiones previas de la plantilla"
  dotnet new uninstall "${PACKAGE_ID}" >/dev/null 2>&1 && ok "Paquete ${PACKAGE_ID} desinstalado." || true
  dotnet new uninstall "${TEMPLATE_ROOT}" >/dev/null 2>&1 && ok "Instalación por carpeta desinstalada." || true
}

if [[ "${SOLO_DESINSTALAR}" == true ]]; then
  desinstalar_si_existe
  ok "Listo."
  exit 0
fi

if [[ "${EJECUTAR_BUILD}" == true ]]; then
  info "Validando que la plantilla compile"
  dotnet build "${SOLUTION}" --nologo -v minimal
  ok "Compilación correcta."
fi

desinstalar_si_existe

if [[ "${MODO_LOCAL}" == true ]]; then
  info "Instalando la plantilla desde la carpeta ${TEMPLATE_ROOT}"
  dotnet new install "${TEMPLATE_ROOT}"
else
  info "Empaquetando la plantilla"
  rm -rf "${ARTIFACTS_DIR}"
  dotnet pack "${PACKAGE_PROJECT}" -o "${ARTIFACTS_DIR}" --nologo -v minimal

  NUPKG="$(find "${ARTIFACTS_DIR}" -maxdepth 1 -name "${PACKAGE_ID}.*.nupkg" | head -n 1)"
  if [[ -z "${NUPKG}" ]]; then
    error "No se generó el paquete .nupkg."
    exit 1
  fi

  ok "Paquete generado: ${NUPKG}"
  info "Instalando la plantilla desde el paquete"
  dotnet new install "${NUPKG}"
fi

info "Plantillas instaladas que coinciden con '${TEMPLATE_SHORT_NAME}'"
dotnet new list "${TEMPLATE_SHORT_NAME}" || warn "Revise la salida de 'dotnet new list'."

if [[ "${EJECUTAR_PRUEBA}" == true ]]; then
  DIRECTORIO_PRUEBA="$(mktemp -d)"
  info "Generando proyecto de prueba en ${DIRECTORIO_PRUEBA}"
  (
    cd "${DIRECTORIO_PRUEBA}"
    dotnet new "${TEMPLATE_SHORT_NAME}" -n PruebaPlantilla
    cd PruebaPlantilla
    dotnet build --nologo -v minimal
  )
  ok "Proyecto de prueba compilado correctamente."
  rm -rf "${DIRECTORIO_PRUEBA}"
  ok "Directorio de prueba eliminado."
fi

cat <<EOF

$(ok "Plantilla lista para usarse.")

Crear un proyecto nuevo:
  dotnet new ${TEMPLATE_SHORT_NAME} -n MiNuevoProyecto

Opciones disponibles:
  dotnet new ${TEMPLATE_SHORT_NAME} --help

Ejemplo sin el módulo de ejemplo y sin MCP:
  dotnet new ${TEMPLATE_SHORT_NAME} -n MiNuevoProyecto --incluirModuloEjemplo false --incluirMcp false
EOF
