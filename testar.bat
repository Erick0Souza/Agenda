@echo off
cd /d "%~dp0"

dotnet restore
if errorlevel 1 goto ERRO

dotnet build --no-restore
if errorlevel 1 goto ERRO

dotnet test --no-build
if errorlevel 1 goto ERRO

echo.
echo Tudo certo: build e testes concluidos.
pause
exit /b 0

:ERRO
echo.
echo Ocorreu um erro durante a validacao.
pause
exit /b 1
