@echo off
:submenu10 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Banco de Dados
echo ============================
echo.
echo 1. Firebird 
echo 2. MySQL 
echo 3. PostgreSQL
echo 4. VOLTAR PARA MENU SOFTWARES
echo 5. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando Firebird....
    winget install --id=FirebirdProject.Firebird.4  -e
    pause
    goto :submenu10
)

if "%escolha%"=="2" (
    echo Instalando MySQL....
    winget install --id=Oracle.MySQL  -e
    pause
    goto :submenu10
)

if "%escolha%"=="3" (
    echo Instalando PostgreSQL....
    winget install --id=PostgreSQL.PostgreSQL  -e
    pause
    goto :submenu8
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
goto :submenu10