@echo off
:submenu23 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Suites
echo ============================
echo.
echo 1. Microsoft Offices 2007-2021
echo 2. OpenSource Offices
echo 3. VOLTAR PARA MENU SOFTWARES
echo 4. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Terabox......
    start https://terabox.com/s/12DD78Dc60B89TUiLUQsOWA
    pause
    goto :submenu23
    )
if "%escolha%"=="2" (
    echo Abrindo OpenSource Offices....
    call submenu23_01.bat
    pause
    goto :submenu23
)
if "%escolha%"=="3" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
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
goto :submenu23