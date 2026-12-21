@echo off
:submenu5 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Conversores de Vídeos
echo ============================
echo.
echo 1. Format Factory
echo 2. VOLTAR PARA MENU SOFTWARES
echo 3. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o Site Oficial do Desenvolvedor
    start http://www.pcfreetime.com/formatfactory/index.php?language=pt
    pause
    goto :submenu5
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
goto :submenu5