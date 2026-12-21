@echo off
:submenu21_01 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de DNS
echo ============================
echo.
echo 1. DNS Jumper
echo 2. DNS Lock
echo 3. DNS Benchmark
echo 4. VOLTAR PARA MENU ANTERIOR
echo 5. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial......
    start https://www.sordum.org/7952/dns-jumper-v2-2/
    pause
    goto :submenu21_01
    )
if "%escolha%"=="2" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/9432/dns-lock-v1-5/
    pause
    goto :submenu21_01
)
if "%escolha%"=="3" (
   echo Abrindo o site Oficial....
    start https://www.grc.com/dns/benchmark.htm
    pause
    goto :submenu21_01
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
goto :submenu21_01