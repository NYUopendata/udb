param(
    [string]$EnvFile = ".env"
)

$ErrorActionPreference = "Stop"

Push-Location $PSScriptRoot
try {
    docker compose --env-file $EnvFile up --build --abort-on-container-exit
}
finally {
    docker compose --env-file $EnvFile down -v --remove-orphans
    Pop-Location
}
