@echo off
:perfil_avancados Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  ESCOLHA UMA OPÇÃO DE PERFIL!
echo ============================
echo.
echo 1. Meu Perfil BR
echo 2. Máquinas Clientes (Recém Formatadas)
echo 3. Máqinas Clientes (Servidores)
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    @echo off
    call softwares.bat
)

if "%escolha%"=="0" (
    echo Saindo do Menu de Categorias.
    exit
)

echo Escolha inválida. Tente novamente.
pause
goto :perfil_avancados