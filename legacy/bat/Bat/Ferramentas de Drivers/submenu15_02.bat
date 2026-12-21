@echo off
:submenu15_02 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Drivers
echo ============================
echo.
echo 1. 3DP_Net 
echo 2. DriverPack Offline Full, Network, Online
echo 3. Drivers Easy 
echo 4. Drivers Cloud 
echo 5. Drivers Booster 
echo 6. SDI Full, Lite
echo 7. Outros Drivers 
echo 8. VOLTAR AO MENU ANTERIOR
echo 9. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial....
    start https://www.3dpchip.com/3dpchip/3dp/net_down_pt_br.phpstall
    pause
    goto :submenu15_02
)
if "%escolha%"=="2" (
    echo Abrindo o site Oficial....
    start https://driverpack.io/pt-br/foradmin
    pause
    goto :submenu15_02
)
if "%escolha%"=="3" (
    echo Abrindo o site Terabox....
    start https://terabox.com/s/1oum7fPoXyTnlp8kLl-jjtg
    pause
    goto :submenu15_02
)
if "%escolha%"=="4" (
    echo Abrindo o site Terabox....
    start https://terabox.com/s/1oum7fPoXyTnlp8kLl-jjtg
    pause
    goto :submenu15_02
)
if "%escolha%"=="5" (
    echo Abrindo o site Terabox....
    start https://terabox.com/s/1oum7fPoXyTnlp8kLl-jjtg
    pause
    goto :submenu15_02
)
if "%escolha%"=="6" (
    echo Abrindo o site Oficial....
    start https://sdi-tool.org/download/
    pause
    goto :submenu15_02
)
if "%escolha%"=="7" (
    echo Abrindo o site Terabox....
    start https://terabox.com/s/1oum7fPoXyTnlp8kLl-jjtg
    pause
    goto :submenu15_02
)
if "%escolha%"=="8" (
    @echo off
    call submenu15.bat
)
if "%escolha%"=="9" (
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
goto :submenu15_02