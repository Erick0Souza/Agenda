@echo off
cd /d "%~dp0"

echo.
echo ATENCAO: este comando apaga os dados locais da Agenda.
pause

docker compose down -v
docker compose up -d

echo.
echo Banco recriado. Execute iniciar.bat.
pause
