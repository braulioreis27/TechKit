@echo off
:submenu15_03 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Drivers
echo ============================
echo.
echo 1. DriverBackup! 
echo 2. VOLTAR PARA MENU ANTERIOR
echo 3. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial....
    start https://sourceforge.net/projects/drvback/
    pause
    goto :submenu15_03
)
if "%escolha%"=="2" (
    @echo off
    call submenu15.bat
)
if "%escolha%"=="3" (
    @echo off
    cd ..
    cd ./Index
    call tela_principal.bat
)
if "%escolha%"=="0" (
    exit
)
echo Escolha inválida. Tente novamente.
pause
goto :submenu15_03