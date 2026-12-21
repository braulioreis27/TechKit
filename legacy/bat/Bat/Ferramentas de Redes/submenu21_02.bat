@echo off
:submenu21_02 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de IP SCANNER
echo ============================
echo.
echo 1. Advanced IP Scanner
echo 2. Angry IP Scanner
echo 3. Wireshark
echo 4. VOLTAR PARA MENU ANTERIOR
echo 5. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial......
    start https://www.advanced-ip-scanner.com/br/
    pause
    goto :submenu21_02
    )
if "%escolha%"=="2" (
    echo Abrindo o site Oficial....
    start https://angryip.org/download/#windows
    pause
    goto :submenu21_02
)
if "%escolha%"=="3" (
   echo Abrindo o site Oficial....
    start https://www.wireshark.org/download.html
    pause
    goto :submenu21_02
)
if "%escolha%"=="4" (
    @echo off
    call submenu21.bat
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
goto :submenu21_02