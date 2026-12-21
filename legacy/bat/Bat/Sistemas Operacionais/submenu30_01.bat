@echo off
:submenu30_01 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Windows Desktops e Servidores
echo ============================
echo.
echo 1. Windows 10 22H2
echo 2. Windows 11 22H_v2
echo 3. Windows 7
echo 4. Windows 8.1 Pro
echo 5. Windows Server 2012 R2 VL DataCenter
echo 6. Windows Server 2016 Sandard
echo 7. VOLTAR PARA MENU ANTERIOR
echo 8. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Terabox.....
    start https://terabox.com/s/1HUa6a4toKk0OiL-bgcxrDg
    pause
    goto :submenu30_01
    )
if "%escolha%"=="2" (
    echo Abrindo o site Terabox.....
    start https://terabox.com/s/1HUa6a4toKk0OiL-bgcxrDg
    pause
    goto :submenu30_01
    )
if "%escolha%"=="3" (
    echo Abrindo o site Terabox.....
    start https://terabox.com/s/1HUa6a4toKk0OiL-bgcxrDg
    pause
    goto :submenu30_01
    )
if "%escolha%"=="4" (
    echo Abrindo o site Terabox.....
    start https://terabox.com/s/1HUa6a4toKk0OiL-bgcxrDg
    pause
    goto :submenu30_01
    )
if "%escolha%"=="5" (
    echo Abrindo o site Terabox.....
    start https://terabox.com/s/1HUa6a4toKk0OiL-bgcxrDg
    pause
    goto :submenu30_01
    )
if "%escolha%"=="6" (
    echo Abrindo o site Terabox.....
    start https://terabox.com/s/1HUa6a4toKk0OiL-bgcxrDg
    pause
    goto :submenu30_01
    )
if "%escolha%"=="7" (
    @echo off
    call submenu30.bat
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
goto :submenu30_01