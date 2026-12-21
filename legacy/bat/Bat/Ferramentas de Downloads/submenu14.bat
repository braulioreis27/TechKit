@echo off
:submenu14 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Desinstalações de Softwares
echo ============================
echo.
echo 1. Free Download Manager 
echo 2. VOLTAR PARA MENU SOFTWARES
echo 3. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando Free Download Manager ....
    winget install --id=SoftDeluxe.FreeDownloadManager  -e
    pause
    goto :submenu14
)
if "%escolha%"=="2" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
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
goto :submenu14