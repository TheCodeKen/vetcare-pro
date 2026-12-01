#!/bin/sh
set -eu

modelo=qwen3:4b-instruct-2507-q4_K_M
inventario=$(ollama list)
if printf '%s\n' "$inventario" | awk -v esperado="$modelo" '$1 == esperado { existe=1 } END { exit !existe }'; then
    echo "El modelo ya está disponible en esta instancia."
    exit 0
fi

if [ "${OLLAMA_PERMITIR_DESCARGA:-0}" != 1 ]; then
    echo "El modelo falta. Autoriza su descarga y establece OLLAMA_PERMITIR_DESCARGA=1 en .env." >&2
    exit 1
fi
ollama pull "$modelo"
