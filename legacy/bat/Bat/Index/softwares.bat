@echo off
:softwares Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  ESCOLHA UMA OPÇÃO DE SOFTWARES!
echo ============================
echo.
echo 1. Acesso Remoto                      11. Ferramentas de Codecs e Java                 22. Ferramentas de Leitores de PDFs 
echo 2. Ativadores Windows Office          12. Ferramentas de Comunicação                   23. Ferramentas de Navegadores
echo 3. Compactadores                      13. Ferramentas de Criação Sistemas Bootavel     24. Ferramentas de Otimizações do Windows
echo 4. Conversores de Video               14. Ferramentas de Desenvolvimento               25. Ferramentas de Players
echo 5. Criacao de Discos Virtais          15. Ferramentas de Desinstalações de Softwares   26. Ferramentas de Redes
echo 6. Desfragmentadores de Discos        16. Ferramentas de Downloads                     27. Ferramentas de Segurança
echo 7. Diagnósticos de Hardware e CPUS    17. Ferramentas de Drivers                       28. Ferramentas de Suites
echo 8. Ferramentas de Android, IOS        18. Ferramentas de Editores Gráficos             29. Ferramentas de Suporte TI
echo 9. Ferramentas de Banco de Dados      19. Ferramentas de FTP                           30. Ferramentas de Virtualização OS
echo 10.VOLTAR PARA MENU TELA PRINCIPAL    20. Ferramentas de Gravações de Discos           31. Sistemas Operacionais
echo 0.Sair                                21. Ferramentas de HDS
echo.                                      

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo Acesso Remoto.
    @echo off
    cd ..
    cd .\Acesso Remoto
    call submenu1.bat
)
if "%escolha%"=="2" (
    echo Abrindo AAtivadores Windows Office.
    @echo off
    cd ..
    cd .\Ativadores Windows Office
    call submenu2.bat
)
if "%escolha%"=="3" (
    echo Abrindo Compactadores.
    @echo off
    cd ..
    cd .\Compactadores
    call submenu4.bat
)
if "%escolha%"=="4" (
    echo Abrindo Conversores de Video.
    @echo off
    cd ..
    cd .\Conversores de Video
    call submenu5.bat
)
if "%escolha%"=="5" (
    echo Abrindo Criacao de Discos Virtais.
    @echo off
    cd ..
    cd .\Criacao de Discos Virtais
    call submenu6.bat
)
if "%escolha%"=="6" (
    echo Abrindo Desfragmentadores de Discos.
    @echo off
    cd .. 
    cd .\Desfragmentadores de Discos
    call submenu7.bat
)
if "%escolha%"=="7" (
    echo Abrindo Diagnósticos de Hardware e CPUS.
    @echo off
    cd ..
    cd .\Diagnósticos de Hardware e CPUS
    call submenu8.bat
)
if "%escolha%"=="8" (
    echo  Abrindo Ferramentas de Android, IOS.
    @echo off
    cd ..
    cd .\Ferramentas de Android - IOS
    call submenu9.bat
)
if "%escolha%"=="9" (
    echo Abrindo Ferramentas de Banco de Dado. 
    @echo off
    cd ..
    cd .\Ferramentas de Banco de Dados 
    call submenu10.bat
)
if "%escolha%"=="11" (
    echo Abrindo Ferramentas de Codecs e Java.
    @echo off
    cd ..
    cd .\Ferramentas de Codecs e Java 
    call submenu3.bat
)
if "%escolha%"=="12" (
    echo Abrindo Ferramentas de Comunicação.
    @echo off
    cd ..
    cd .\Ferramentas de Comunicação 
    call submenu11.bat
)
if "%escolha%"=="13" (
    echo Abrindo Ferramentas de Criação Sistemas Bootavel.
    @echo off
    cd ..
    cd .\Ferramentas de Criação Sistemas Bootavel
    call submenu20.bat
)
if "%escolha%"=="14" (
    echo Abrindo Ferramentas de Desenvolvimento.
    @echo off
    cd ..
    cd .\Ferramentas de Desenvolvimento 
    call submenu12.bat
)
if "%escolha%"=="15" (
    echo Abrindo Ferramentas de Desinstalações de Softwares.
    @echo off
    cd ..
    cd .\Ferramentas de Desinstalações de Softwares
    call submenu13.bat
)
if "%escolha%"=="16" (
    echo Abrindo Ferramentas de Downloads.
    @echo off
    cd ..
    cd .\Ferramentas de Downloads
    call submenu14.bat
)
if "%escolha%"=="17" (
    echo Abrindo Ferramentas de Drivers.
    @echo off
    cd ..
    cd .\Ferramentas de Drivers 
    call submenu15.bat
)
if "%escolha%"=="18" (
    echo Abrindo Ferramentas de Editores Gráficos.
    @echo off
    cd ..
    cd .\Ferramentas de Editores Gráficos 
    call submenu18.bat
)
if "%escolha%"=="19" (
    echo Abrindo Ferramentas de FTP. 
    @echo off
    cd ..
    cd .\Ferramentas de FTP 
    call submenu16.bat
)
if "%escolha%"=="20" (
    echo Abrindo Ferramentas de Gravações de Discos.
    @echo off
    cd ..
    cd .\Ferramentas de Gravações de Discos
    call submenu26.bat
)
if "%escolha%"=="21" (
    echo Abrindo Ferramentas de HDS.
    @echo off
    cd ..
    cd .\Ferramentas de HDS
    call submenu17.bat
)
if "%escolha%"=="22" (
    echo Abrindo Ferramentas de Leitores de PDFs.
    @echo off
    cd ..
    cd .\Ferramentas de Leitores de PDFs 
    call submenu27.bat
)
if "%escolha%"=="23" (
    echo Abrindo Ferramentas de Navegadores.
    @echo off
    cd ..
    cd .\Ferramentas de Navegadores
    call submenu28.bat
)
if "%escolha%"=="24" (
    echo Abrindo Ferramentas de Otimizações do Windows.
    @echo off
    cd ..
    cd .\Ferramentas de Otimizações do Windows
    call submenu19.bat
)
if "%escolha%"=="25" (
    echo Abrindo Ferramentas de Players.
    @echo off
    cd ..
    cd .\Ferramentas de Players
    call submenu29.bat
)
if "%escolha%"=="26" (
    echo Abrindo Ferramentas de Redes.
    @echo off
    cd ..
    cd .\Ferramentas de Redes
    call submenu21.bat
)
if "%escolha%"=="27" (
    echo Abrindo Ferramentas de Segurança.
    @echo off
    cd ..
    cd .\Ferramentas de Segurança
    call submenu22.bat
)
if "%escolha%"=="28" (
    echo Abrindo Ferramentas de Suites.
    @echo off
    cd ..
    cd .\Ferramentas de Suites
    call submenu23.bat
)
if "%escolha%"=="29" (
    echo Abrindo Ferramentas de Suporte TI.
    @echo off
    cd ..
    cd .\Ferramentas de Suporte TI
    call submenu24.bat
)
if "%escolha%"=="30" (
    echo Abrindo Ferramentas de Virtualização OS
    @echo off
    cd ..
    cd .\Ferramentas de Virtualização Sistemas Operacionais
    call submenu25.bat
)
if "%escolha%"=="31" (
    echo Abrindo Sistemas Operacionais.
    @echo off
    cd ..
    cd .\Sistemas Operacionais
    call submenu30.bat
)
if "%escolha%"=="10" (
    @echo off
    call tela_principal.bat
)
if "%escolha%"=="0" (
    exit
)
echo Escolha inválida. Tente novamente.
pause
goto :softwares

