@echo off
:submenu6 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  CRIAÇÃO DE DISCOS VIRTUAIS
echo ============================
echo.
echo 1. ÁLCOOL 120%
echo 2. DAEMON TOOLS LITE 
echo 3. VOLTAR PARA MENU SOFTWARES
echo 4. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo site Terabox....
    start https://terabox.com/s/10VyTQ2mn2vF31hLI4DaLhA
    pause
    goto :submenu6
)

if "%escolha%"=="2" (
   echo Abrindo site Terabox....
    start https://terabox.com/s/10VyTQ2mn2vF31hLI4DaLhA
    pause
    goto :submenu64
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
goto :submenu6