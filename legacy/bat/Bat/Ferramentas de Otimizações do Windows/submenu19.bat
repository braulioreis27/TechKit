@echo off
:submenu19 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Otimizações do Windows
echo ============================
echo.
echo 1. Ferramentas de Melhorias e Performance
echo 2. Limpadores e Otimizadores 
echo 3. Ferramentas Microsoft
echo 4. VOLTAR PARA MENU SOFTWARES
echo 5. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    @echo off
    call submenu19_01.bat
)
if "%escolha%"=="2" (
    @echo off
    call submenu19_02.bat
)
if "%escolha%"=="3" (
    @echo off
    call submenu19_03.bat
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
goto :submenu19