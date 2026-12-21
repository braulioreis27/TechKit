@echo off
:submenu21 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Redes
echo ============================
echo.
echo 1. Ferramentas de DNS
echo 2. Ferramentas de IP SCANNER
echo 3. VOLTAR PARA MENU SOFTWARES
echo 4. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo Ferramentas de DNS......
    call submenu21_01.bat
    pause
    goto :submenu21
    )
if "%escolha%"=="2" (
    echo Abrindo Ferramentas de IP SCANNER....
    call submenu21_02.bat
    pause
    goto :submenu21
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
goto :submenu21