@echo off
:submenu18 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Editores Gráficos
echo ============================
echo.
echo 1. Ferramentas ADOBE
echo 2. Ferramentas CORELCAD, COREDRAW
echo 3. Ferramentas GOOGLE SKETCHUP
echo 4. Gimp
echo 5. Paint.Net
echo 6. VOLTAR PARA MENU SOFTWARES
echo 7. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo Ferramentas ADOBE....
    start https://terabox.com/s/1O_woa0ZQmgN35rkxOB0erg
    pause
    goto :submenu18
)
if "%escolha%"=="2" (
    echo Abrindo Ferramentas CORELCAD, COREDRAW....
    start https://terabox.com/s/1UjwOxVjldZuKfHdic0T97g
    pause
    goto :submenu18
)
if "%escolha%"=="3" (
    echo Abrindo Ferramentas GOOGLE SKETCHUP....
    start https://terabox.com/s/18n882z33CkansL7JUSDUeQ
    pause
    goto :submenu18
)
if "%escolha%"=="4" (
    echo Instalando Gimp....
    winget install --id=GIMP.GIMP  -e
    pause
    goto :submenu18
)
if "%escolha%"=="5" (
    echo Instalando Paint.Net....
    winget install --id=dotPDNLLC.paintdotnet  -e
    pause
    goto :submenu18
)
if "%escolha%"=="6" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
)
if "%escolha%"=="7" (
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
goto :submenu18