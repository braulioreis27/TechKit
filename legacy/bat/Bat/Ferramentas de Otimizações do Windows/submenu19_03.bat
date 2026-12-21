@echo off
:submenu19_03 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas Microsoft
echo ============================
echo.
echo 1. Classic Paint
echo 2. Classic Sticky Notes 
echo 3. Calculadora Antiga para Win11 e Win10 
echo 4. WingetUI
echo 5. VOLTAR PARA O MENU ANTERIOR
echo 6. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial....
    start https://win7games.com/#mspaint
    pause
    goto :submenu19_03
)
if "%escolha%"=="2" (
    echo Abrindo o site Oficial....
    start https://win7games.com/#mspaint
    pause
    goto :submenu19_03
)
if "%escolha%"=="3" (
    echo Abrindo o site Oficial....
    start https://win7games.com/#mspaint
    pause
    goto :submenu19_03
)
if "%escolha%"=="4" (
    echo Abrindo o site Oficial....
    start https://github.com/marticliment/WingetUI
    pause
    goto :submenu19_03
)
if "%escolha%"=="5" (
    @echo off
    call submenu19.bat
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
goto :submenu19_03