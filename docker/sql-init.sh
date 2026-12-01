#!/usr/bin/env bash
set -euo pipefail

scripts=(01_schema.sql 02_stored_procedures.sql 03_seed_data.sql 04_demo_permissions.sql)
sqlcmd=/opt/mssql-tools18/bin/sqlcmd
base=Veterinario_Demo

for archivo in "${scripts[@]}"; do
    if [[ ! -r "/scripts/$archivo" || ! -s "/scripts/$archivo" ]]; then
        echo "Falta un script legible y no vacío: database/$archivo." >&2
        exit 1
    fi
    if LC_ALL=C grep -Eiq '^[[:space:]]*(:[[:alpha:]]|!!)' "/scripts/$archivo"; then
        echo "El script $archivo contiene metacomandos SQLCMD no admitidos." >&2
        exit 1
    fi
done

# El alfabeto evita ambigüedad en .env, SQLCMD y la cadena de conexión.
for clave in "$MSSQL_SA_PASSWORD" "$DEMO_APP_PASSWORD"; do
    if [[ ! "$clave" =~ ^[a-zA-Z0-9_!@%+=.-]{16,128}$ ||
          ! "$clave" =~ [a-z] || ! "$clave" =~ [A-Z] ||
          ! "$clave" =~ [0-9] || ! "$clave" =~ [_!@%+=.-] ]]; then
        echo "Las contraseñas de demostración incumplen el formato documentado." >&2
        exit 1
    fi
done
if [[ "$MSSQL_SA_PASSWORD" == "$DEMO_APP_PASSWORD" ]]; then
    echo "Usa contraseñas diferentes para la administración y la aplicación." >&2
    exit 1
fi

sql_sa() {
    SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" "$sqlcmd" -S sql,1433 -U sa -C -b -l 5 "$@"
}

listo=0
for (( intento=1; intento<=12; intento++ )); do
    if sql_sa -d master -Q "SET NOCOUNT ON; SELECT 1;" >/dev/null 2>&1; then
        listo=1
        break
    fi
    sleep 2
done
if [[ "$listo" != 1 ]]; then
    echo "SQL Server de Compose no aceptó conexiones. Revisa el estado del servicio sql." >&2
    exit 1
fi

validar_usuario() {
    SQLCMDPASSWORD="$DEMO_APP_PASSWORD" "$sqlcmd" -S sql,1433 -U veterinaria_app -d "$base" -C -b -l 10 -Q "
        SET NOCOUNT ON;
        IF ISNULL(IS_SRVROLEMEMBER('sysadmin'), 1) <> 0 OR ISNULL(IS_MEMBER('db_owner'), 1) <> 0
            THROW 50001, 'El usuario de la aplicación tiene privilegios excesivos.', 1;
        IF HAS_PERMS_BY_NAME('dbo.sp_usuario_buscar_por_email', 'OBJECT', 'EXECUTE') <> 1
            THROW 50002, 'Falta permiso para el procedimiento de autenticación.', 1;
        IF HAS_PERMS_BY_NAME(DB_NAME(), 'DATABASE', 'CONTROL') = 1
            THROW 50003, 'El usuario no debe controlar la base.', 1;
        SELECT TOP (0) IdCita, IdDueno FROM dbo.Cita;" >/dev/null
}

existe=$(sql_sa -d master -h -1 -W -Q "SET NOCOUNT ON; SELECT IIF(DB_ID(N'Veterinario_Demo') IS NULL, 0, 1);")
if [[ "$existe" == 1 ]]; then
    marca=$(sql_sa -d "$base" -h -1 -W -Q "
        SET NOCOUNT ON;
        SELECT COUNT(*) FROM sys.extended_properties
        WHERE class = 0 AND name = N'VeterinariaComposeSeed'
          AND CONVERT(nvarchar(10), value) = N'1';")
    if [[ "$marca" != 1 ]]; then
        echo "La base de demostración existe sin marca de finalización. Revisa el fallo previo antes de continuar." >&2
        exit 1
    fi
    if ! validar_usuario; then
        echo "Las credenciales o permisos de veterinaria_app ya no coinciden con el volumen inicializado." >&2
        exit 1
    fi
    echo "La base de demostración ya está inicializada."
    exit 0
fi
if [[ "$existe" != 0 ]]; then
    echo "No se pudo determinar el estado de la base de demostración." >&2
    exit 1
fi

for archivo in "${scripts[@]}"; do
    echo "Aplicando $archivo..."
    flags=(-x)
    if [[ "$archivo" == 04_demo_permissions.sql ]]; then
        export AppPassword="$DEMO_APP_PASSWORD"
        flags=()
    fi
    if sql_sa -d master -f 65001 "${flags[@]}" -i "/scripts/$archivo" >/dev/null 2>&1; then
        unset AppPassword
    else
        estado=$?
        echo "Falló $archivo (sqlcmd: $estado). Conserva el volumen y revisa la recuperación documentada." >&2
        exit "$estado"
    fi
done
if ! validar_usuario; then
    echo "Falló la verificación final del usuario de aplicación. No se marcó la base." >&2
    exit 1
fi
sql_sa -d "$base" -Q "EXEC sys.sp_addextendedproperty @name=N'VeterinariaComposeSeed', @value=N'1';" >/dev/null
echo "Inicialización de Veterinario_Demo completada."
