@echo off
:submenu1 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Acesso Remoto
echo ============================
echo.
echo 1. AnyDesk
echo 2. RustDesk
echo 3. TeamViewer
echo 4. VOLTAR PARA MENU SOFTWARES
echo 5. VOLTAR PARA MENU TELA PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando AnydDesk....
    winget install --id=AnyDeskSoftwareGmbH.AnyDesk  -e
    pause
    goto :submenu1
)

if "%escolha%"=="2" (
    echo Instalando RustDesk....
    winget install --id=RustDesk.RustDesk  -e
    pause
    goto :submenu1
)

if "%escolha%"=="3" (
    echo Instalando TeamViewer....
    winget install --id=TeamViewer.TeamViewer  -e
    pause
    goto :submenu1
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
goto :submenu1