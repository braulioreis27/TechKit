@echo off
:submenu9 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Android, IOS
echo ============================
echo.
echo 1. ADBAppControl
echo 2. Platform Tools 
echo 3. Scrcpy
echo 4. VOLTAR PARA MENU SOFTWARES
echo 5. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial....
    start https://adbappcontrol.com/en/
    pause
    goto :submenu9
)

if "%escolha%"=="2" (
    echo Abrindo o site Oficial....
    start https://developer.android.com/tools/releases/platform-tools
    pause
    goto :submenu9
)

if "%escolha%"=="3" (
    echo Abrindo o site Oficial....
    start https://github.com/Genymobile/scrcpy 
    pause
    goto :submenu9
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
goto :submenu9