@echo off
:submenu15 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Drivers
echo ============================
echo.
echo 1. Ferramentas de Removação de Drivers
echo 2. Ferramentas Update de  Drivers
echo 3. Ferramentas de Backup de Drivers
echo 4. VOLTAR PARA MENU SOFTWARES
echo 5. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo Ferramentas de Removação de Drivers....
    call submenu15_01.bat
    pause
    goto :submenu15
)
if "%escolha%"=="2" (
    echo Abrindo Ferramentas Updates de Drivers....
    call submenu15_02.bat
    pause
    goto :submenu15
)
if "%escolha%"=="3" (
    echo Abrindo Ferramentas Backup de Drivers....
    call submenu15_03.bat
    pause
    goto :submenu15
)
if "%escolha%"=="4" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
)
if "%escolha%"=="5" (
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
goto :submenu15