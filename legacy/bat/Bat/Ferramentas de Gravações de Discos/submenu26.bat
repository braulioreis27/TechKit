@echo off
:submenu26 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Gravações de Discos
echo ============================
echo.
echo 1. DVD Shrink
echo 2. Nero Burning ROM 
echo 3. Nero Platinum 2019 
echo 4. Nero Burning ROM 2020 
echo 5. VOLTAR PARA MENU SOFTWARES
echo 6. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Terabox......
    start https://terabox.com/s/1mnawpQNZz6KHdF4PzrhcGw
    pause
    goto :submenu26
    )
if "%escolha%"=="2" (
    echo Abrindo o site Terabox......
    start https://terabox.com/s/1mnawpQNZz6KHdF4PzrhcGw
    pause
    goto :submenu26
    )
if "%escolha%"=="3" (
    echo Abrindo o site Terabox......
    start https://terabox.com/s/1mnawpQNZz6KHdF4PzrhcGw
    pause
    goto :submenu26
    )
if "%escolha%"=="4" (
    echo Abrindo o site Terabox......
    start https://terabox.com/s/1mnawpQNZz6KHdF4PzrhcGw
    pause
    goto :submenu26
    )
if "%escolha%"=="5" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
)
if "%escolha%"=="6" (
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
goto :submenu26