@echo off
:submenu22_01 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Anti-Spywares e Adwares
echo ============================
echo.
echo 1. AdwCleaner 
echo 2. Kaspersky Virus Remover Tool
echo 3. Malwarebytes
echo 4. McAfee Labs Stringer
echo 5. SUPERAntiSpyware
echo 6. Loaris Trojan Remover   
echo 7. Spybot - Search Destroy
echo 8. VOLTAR PARA MENU ANTERIOR
echo 9. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial......
    start https://br.malwarebytes.com/adwcleaner/
    pause
    goto :submenu22_01
    )
if "%escolha%"=="2" (
    echo Abrindo o site Oficial......
    start https://www.kaspersky.com.br/downloads/free-virus-removal-tool
    pause
    goto :submenu22_01
    )
if "%escolha%"=="3" (
    echo Abrindo o site Oficial......
    start https://br.malwarebytes.com/mwb-download/
    pause
    goto :submenu22_01
    )
if "%escolha%"=="4" (
    echo Abrindo o site Oficial......
    start https://www.mcafee.com/en-us/consumer-corporate/mcafee-labs/free-tools/stinger.html
    pause
    goto :submenu22_01
    )
if "%escolha%"=="5" (
    echo Abrindo o site Oficial......
    start https://www.superantispyware.com/
    pause
    goto :submenu22_01
    )
if "%escolha%"=="6" (
    echo Abrindo o site Oficial......
    start https://loaris.app/
    pause
    goto :submenu22_01
    )
if "%escolha%"=="7" (
    echo Abrindo o site Oficial......
    start https://www.safer-networking.org/products/spybot-free-edition/
    pause
    goto :submenu22_01
    )
if "%escolha%"=="8" (
    @echo off
    call submenu22.bat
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
goto :submenu22_01