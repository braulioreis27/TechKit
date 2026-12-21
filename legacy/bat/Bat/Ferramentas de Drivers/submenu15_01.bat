@echo off
:submenu15_01 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Drivers
echo ============================
echo.
echo 1. DDU 
echo 2. Driver Store Explorer
echo 3. VOLTAR PARA MENU ANTERIOR
echo 4. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial....
    start https://www.wagnardsoft.com/display-driver-uninstaller-ddu-?ref=winstall
    pause
    goto :submenu15_01
)
if "%escolha%"=="2" (
    echo Abrindo o site Oficial....
    start https://github.com/lostindark/DriverStoreExplorer
    pause
    goto :submenu15_01
)
if "%escolha%"=="3" (
    @echo off
    call submenu15.bat
)
if "%escolha%"=="4" (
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
goto :submenu15_01