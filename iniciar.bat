@echo off
cd /d "%~dp0"

echo.
echo ============================================
echo       Agenda - ambiente local
echo ============================================
echo.

docker compose up -d
if errorlevel 1 (
    echo.
    echo Nao foi possivel iniciar o PostgreSQL.
    pause
    exit /b 1
)

echo.
echo Aguardando o PostgreSQL ficar saudavel...
set /a TENTATIVAS=0

:AGUARDAR_BANCO
set /a TENTATIVAS+=1
set STATUS=
for /f "delims=" %%i in ('docker inspect --format="{{.State.Health.Status}}" agenda-postgres 2^>nul') do set STATUS=%%i

if "%STATUS%"=="healthy" goto BANCO_OK

if %TENTATIVAS% GEQ 20 (
    echo O banco nao ficou saudavel a tempo.
    docker compose ps
    pause
    exit /b 1
)

timeout /t 2 /nobreak >nul
goto AGUARDAR_BANCO

:BANCO_OK
echo PostgreSQL pronto.

echo.
echo Restaurando pacotes...
dotnet restore
if errorlevel 1 (
    pause
    exit /b 1
)

echo.
echo Compilando...
dotnet build --no-restore
if errorlevel 1 (
    pause
    exit /b 1
)

echo.
echo Iniciando a Agenda...
dotnet run --project Agenda.Api --no-build

pause
