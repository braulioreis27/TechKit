@echo off
:submenu19_01 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Melhorias e Performance
echo ============================
echo.
echo 1. AskAdmin 
echo 2. Ativar GPEDIT
echo 3. Defender Control 
echo 4. Easy Context Menu
echo 5. Fix Print Spooler 
echo 6. Hibernate Enable or Disable 
echo 7. Ntfs Drive Protection   
echo 8. PowerToys   
echo 9. PyDebloatX 
echo 10. Rectify 11
echo 11. RunAsTool
echo 12. Safe Mode Launcher
echo 13. Switch Power Scheme 
echo 14. Temp Cleaner   
echo 15. Windows Update Blocker 
echo 16. Reduce Memory
echo 17. Firemin
echo 18. Win Memory Cleaner 
echo 19. VOLTAR PARA O MENU ANTERIOR
echo 20. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/7941/askadmin-v2-0/
    pause
    goto :submenu19_01
)
if "%escolha%"=="2" (
    echo Abrindo Ferramentas Microsoft....
    start https://terabox.com/s/1i1qiOTAh6wLFwyREO592LQ
    pause
    goto :submenu19_01
)
if "%escolha%"=="3" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/9480/defender-control-v2-1/
    pause
    goto :submenu19_01
)
if "%escolha%"=="4" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/7615/easy-context-menu-v1-6/
    pause
    goto :submenu19_01
)
if "%escolha%"=="5" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/9199/fix-print-spooler-v1-3/
    pause
    goto :submenu19_01
)
if "%escolha%"=="6" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/9502/hibernate-enable-or-disable-v1-3/
    pause
    goto :submenu19_01
)
if "%escolha%"=="7" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/8117/ntfs-drive-protection-v1-5/
    pause
    goto :submenu19_01
)
if "%escolha%"=="8" (
    echo Abrindo o site Oficial....
    start https://learn.microsoft.com/pt-br/windows/powertoys/
    pause
    goto :submenu19_01
)
if "%escolha%"=="9" (
    echo Abrindo o site Oficial....
    start https://github.com/Teraskull/PyDebloatX
    pause
    goto :submenu19_01
)
if "%escolha%"=="10" (
    echo Abrindo o site Oficial....
    start https://github.com/Rectify11/Installer
    pause
    goto :submenu19_01
)
if "%escolha%"=="11" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/8727/runastool-v1-5/
    pause
    goto :submenu19_01
)
if "%escolha%"=="12" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/12964/safe-mode-launcher-v1-1/
    pause
    goto :submenu19_01
)
if "%escolha%"=="13" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/12818/switch-power-scheme-v1-3/
    pause
    goto :submenu19_01
)
if "%escolha%"=="14" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/9190/temp-cleaner-v1-3/
    pause
    goto :submenu19_01
)
if "%escolha%"=="15" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/9470/windows-update-blocker-v1-8/
    pause
    goto :submenu19_01
)
if "%escolha%"=="16" (
    echo Abrindo o site Oficial....
    start https://www.sordum.org/9197/reduce-memory-v1-6/
    pause
    goto :submenu19_01
)
if "%escolha%"=="17" (
    echo Abrindo o site Oficial....
    start https://www.rizonesoft.com/downloads/firemin/
    pause
    goto :submenu19_01
)
if "%escolha%"=="18" (
    echo Abrindo o site Oficial....
    start https://github.com/IgorMundstein/WinMemoryCleaner
    pause
    goto :submenu19_01
)
if "%escolha%"=="19" (
    @echo off
    call submenu19.bat
)
if "%escolha%"=="20" (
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
goto :submenu19_01