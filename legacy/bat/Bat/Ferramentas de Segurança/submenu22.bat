@echo off
:submenu22 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Segurança
echo ============================
echo.
echo 1. Ferramentas de Anti-Spywares e Adwares
echo 2. Ferramentas de Antí-Virus
echo 3. Ferramentas de Autenticações
echo 4. VOLTAR PARA MENU SOFTWARES
echo 5. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo Ferramentas de Anti-Spywares e Adwares......
    call submenu22_01.bat
    pause
    goto :submenu22
    )
if "%escolha%"=="2" (
    echo Abrindo Ferramentas de Antí-Virus....
    call submenu22_02.bat
    pause
    goto :submenu22
)
if "%escolha%"=="3" (
    echo Abrindo Ferramentas de Autenticações....
    call submenu22_03.bat
    pause
    goto :submenu22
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
goto :submenu22