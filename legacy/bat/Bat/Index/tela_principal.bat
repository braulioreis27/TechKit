@echo off
:tela_principal Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  SEJA BEM VINDO! 
echo ============================
echo.
cls
echo ============================
echo  ESCOLHA UMA OPÇÃO!
echo ============================
echo.
echo 1. Softwares
echo 2. Perfis Avançados
echo 3. Comandos Avançados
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
goto :tela_principal