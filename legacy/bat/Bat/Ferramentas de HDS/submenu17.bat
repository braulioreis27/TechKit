@echo off
:submenu17 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de HDS
echo ============================
echo.
echo 1. Ferramentas de Particionar HDs
echo 2. Ferramentas de Recuperação de Arquivos
echo 3. Ferramentas de Resetar Senha do Windows 
echo 4. Ferramentas para Clonagem, Backups de HDs
echo 5. VOLTAR PARA MENU SOFTWARES
echo 6. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo Ferramentas de Particionar HDs....
    start https://terabox.com/s/1idoZOiqKgqLzFcLW-LY-EQ
    pause
    goto :submenu17
)
if "%escolha%"=="2" (
    echo Abrindo Ferramentas de Recuperação de Arquivos....
    start https://terabox.com/s/147QDV_3piyfFUfyLsFgR-g
    pause
    goto :submenu17
)
if "%escolha%"=="3" (
    echo Abrindo Ferramentas de Resetar Senha do Windows ....
    start https://terabox.com/s/1FSkkjym_iB-1sjpEjlM4ng
    pause
    goto :submenu17
)
if "%escolha%"=="4" (
    echo Abrindo Ferramentas para Clonagem, Backups de HDs....
    start https://terabox.com/s/1FF37H7fdFL2CLnQ8QU0P8w
    pause
    goto :submenu17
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
goto :submenu17