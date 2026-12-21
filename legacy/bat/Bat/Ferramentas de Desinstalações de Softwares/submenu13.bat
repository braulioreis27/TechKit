@echo off
:submenu13 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Desinstalações de Softwares
echo ============================
echo.
echo 1. Geek Uninstaller
echo 2. Revo Uninstaller 
echo 3. VOLTAR PARA MENU SOFTWARES
echo 4. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando Geek Uninstaller....
    winget install --id=GeekUninstaller.GeekUninstaller  -e
    pause
    goto :submenu13
)

if "%escolha%"=="2" (
    echo Instalando Revo Uninstaller ....
    winget install --id=RevoUninstaller.RevoUninstaller  -e
    pause
    goto :submenu13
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
goto :submenu13