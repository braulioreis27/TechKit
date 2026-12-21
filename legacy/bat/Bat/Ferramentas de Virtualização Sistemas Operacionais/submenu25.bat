@echo off
:submenu25 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Virtualização Sistemas Operacionais
echo ============================
echo.
echo 1. Oracle VirtualBox
echo 2. VMware Player
echo 3. VOLTAR PARA MENU SOFTWARES
echo 4. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial......
    start https://www.virtualbox.org/wiki/Downloads
    pause
    goto :submenu25
    )
if "%escolha%"=="2" (
    echo Abrindo o site Oficial......
    start https://www.vmware.com/br/products/workstation-player/workstation-player-evaluation.html
    pause
    goto :submenu25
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
goto :submenu25