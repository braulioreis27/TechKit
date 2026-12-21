#!/usr/bin/env python3
"""Importa o legado (Menu_Principal.md + my_softwares_dev.py) para o catálogo YAML do TechKit.

Este script é a fonte de verdade da migração (Fase 0/1). Ele:

1. Lê `SystemTI/Sofwares/Menu_Principal.md` (fonte principal) e
   `Projeto-Softwares/my_softwares_dev.py` (itens extras e kits) via as fontes
   copiadas para `legacy/`.
2. Aplica as decisões editoriais registradas abaixo:
   - remove links de TeraBox, ativadores e bios-pw.org;
   - move softwares descontinuados para `catalog/_retired.yaml`;
   - corrige links quebrados, nomes e IDs de pacote (winget/choco);
   - adiciona itens extras que existiam só no app Python (WhatsApp, Sublime Text);
   - consolida os kits em `catalog/kits/`.
3. Gera `catalog/*.yaml`, `catalog/_retired.yaml`, `catalog/_removed.yaml`,
   `catalog/kits/*.yaml`, `docs/Menu_Principal.md`, `docs/MIGRACAO.md` e
   `docs/STATUS.md`.

Requer PyYAML (`pip install pyyaml`). Uso:

    python3 tools/migrate/import_catalog.py \
        --source-md /caminho/SystemTI/Sofwares/Menu_Principal.md

Sem `--source-md` o script usa o arquivo de referência no repositório legado
vizinho (`../SystemTI/Sofwares/Menu_Principal.md`).
"""

from __future__ import annotations

import argparse
import re
import sys
from collections import Counter
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[2]
CATALOG_DIR = ROOT / "catalog"
KITS_DIR = CATALOG_DIR / "kits"
DOCS_DIR = ROOT / "docs"

# ---------------------------------------------------------------------------
# Categorias do catálogo (ordem de exibição no app e na documentação)
# ---------------------------------------------------------------------------

CATEGORIES: list[dict[str, str]] = [
    {"id": "acesso-remoto", "name": "Acesso Remoto"},
    {"id": "compactadores", "name": "Compactadores"},
    {"id": "conversores-de-video", "name": "Conversores de Vídeo"},
    {"id": "discos-virtuais", "name": "Criação de Discos Virtuais"},
    {"id": "desfragmentadores", "name": "Desfragmentadores de Discos"},
    {"id": "diagnostico-hardware", "name": "Diagnóstico de Hardware e CPU"},
    {"id": "android-ios", "name": "Ferramentas de Android & iOS"},
    {"id": "bancos-de-dados", "name": "Ferramentas de Bancos de Dados"},
    {"id": "codecs-e-java", "name": "Ferramentas de Codecs e Java"},
    {"id": "comunicacao", "name": "Ferramentas de Comunicação"},
    {"id": "criacao-de-sistemas-bootaveis", "name": "Criação de Sistemas Bootáveis"},
    {"id": "desenvolvimento", "name": "Ferramentas de Desenvolvimento"},
    {"id": "desinstalacao", "name": "Desinstalação de Softwares"},
    {"id": "downloads", "name": "Ferramentas de Downloads"},
    {"id": "drivers", "name": "Ferramentas de Drivers"},
    {"id": "editores-graficos", "name": "Editores Gráficos"},
    {"id": "ftp", "name": "Ferramentas de FTP"},
    {"id": "gravacao-de-discos", "name": "Gravação de Discos"},
    {"id": "ferramentas-hd", "name": "Ferramentas de HDs"},
    {"id": "leitores-pdf", "name": "Leitores de PDF"},
    {"id": "navegadores", "name": "Navegadores"},
    {"id": "otimizacao-windows", "name": "Otimizações do Windows"},
    {"id": "players", "name": "Players"},
    {"id": "redes", "name": "Ferramentas de Redes"},
    {"id": "seguranca", "name": "Ferramentas de Segurança"},
    {"id": "suites-escritorio", "name": "Suítes de Escritório"},
    {"id": "suporte-ti", "name": "Ferramentas de Suporte TI"},
    {"id": "virtualizacao", "name": "Virtualização de Sistemas Operacionais"},
    {"id": "sistemas-operacionais", "name": "Sistemas Operacionais"},
]

CATEGORY_IDS = {c["id"] for c in CATEGORIES}

# Título da seção no Markdown legado -> (categoria, subcategoria opcional)
HEADING_MAP: dict[str, tuple[str, str | None]] = {
    "Acesso Remoto": ("acesso-remoto", None),
    "Ativadores Windows e Offices": ("", None),  # removido por política
    "Compactadores": ("compactadores", None),
    "Conversores de Vídeos": ("conversores-de-video", None),
    "Criações de Discos Virtuais": ("discos-virtuais", None),
    "Desfragmentadores de Discos": ("desfragmentadores", None),
    "Diagnósticos de Hardware e CPUs": ("diagnostico-hardware", None),
    "Ferramentas de Android & IOS": ("android-ios", None),
    "Ferramentas de Bancos de Dados": ("bancos-de-dados", None),
    "Ferramentas de Codecs e Java": ("codecs-e-java", None),
    "Ferramentas de Comunicação": ("comunicacao", None),
    "Ferramentas de Criação de Sistemas Bootáveis": ("criacao-de-sistemas-bootaveis", None),
    "Ferramentas de Desenvolvimento": ("desenvolvimento", None),
    "Ferramentas de Desinstalação de Softwares": ("desinstalacao", None),
    "Ferramentas de Downloads": ("downloads", None),
    "Ferramentas de Remoção de Drivers": ("drivers", "Remoção de Drivers"),
    "Ferramentas de Atualizações de Drivers": ("drivers", "Atualização de Drivers"),
    "Ferramentas de Backups de Drivers": ("drivers", "Backup de Drivers"),
    "Ferramentas de Editores Gráficos": ("editores-graficos", None),
    "Ferramentas de FTP": ("ftp", None),
    "Ferramentas de Gravações de Discos": ("gravacao-de-discos", None),
    "Ferramentas de HDs": ("ferramentas-hd", None),
    "Ferramentas de Leitores de PDFs": ("leitores-pdf", None),
    "Ferramentas de Navegadores": ("navegadores", None),
    "Ferramentas de Melhorias & Performances": ("otimizacao-windows", "Melhorias & Desempenho"),
    "Limpadores & Otimizadores": ("otimizacao-windows", "Limpadores & Otimizadores"),
    "Ferramentas Microsoft": ("otimizacao-windows", "Ferramentas Microsoft"),
    "Ferramentas de Players": ("players", None),
    "Ferramentas de DNSs": ("redes", "DNS"),
    "Ferramentas de IP Scanners": ("redes", "Scanner de Rede"),
    "Ferramentas de Anti-Spywares & Adwares": ("seguranca", "Anti-spyware & Adware"),
    "Ferramentas de Anti-Vírus": ("seguranca", "Antivírus"),
    "Ferramentas de Autenticação": ("seguranca", "Autenticação"),
    "Microsoft Office 207-2024": ("", None),  # removido (somente TeraBox)
    "Open Source Offices": ("suites-escritorio", None),
    "Ferramentas de Suporte TI": ("suporte-ti", None),
    "Ferramentas de Virtualizações de Sistemas Operacionais": ("virtualizacao", None),
    "Windows": ("sistemas-operacionais", "Windows"),
    "Distribuições Linux": ("sistemas-operacionais", "Distribuições Linux"),
}

# Links/hosts proibidos por política do projeto (TeraBox, ativadores, bios-pw).
DENY_HOSTS = {"terabox.com", "www.terabox.com", "bios-pw.org", "www.bios-pw.org"}
DENY_URL_FRAGMENTS = ("massgrave", "Microsoft-Activation-Scripts")

# ---------------------------------------------------------------------------
# Overrides editoriais (por nome original no Menu_Principal.md)
# Campos aceitos: id, name, homepage, winget, choco, tags, notes, subcategory,
#                  drop (bool), download, download_args, sha256
# ---------------------------------------------------------------------------

OVERRIDES: dict[str, dict] = {
    "TeamViewer": {"homepage": "https://www.teamviewer.com/pt-br/download/windows/"},
    "Winrar": {"id": "winrar", "name": "WinRAR"},
    "7-zip": {"name": "7-Zip"},
    "Peazip": {"name": "PeaZip"},
    "Formart Factory": {
        "id": "format-factory",
        "name": "Format Factory",
        "homepage": "https://www.pcfreetime.com/formatfactory/index.php?language=pt",
    },
    "Crystal Disk Info": {"name": "CrystalDiskInfo"},
    "Crystal Disk Mark": {"name": "CrystalDiskMark"},
    "Firebird": {"winget": "FirebirdProject.Firebird"},
    "PostgreSQL": {"winget": "PostgreSQL.PostgreSQL"},
    ".NET": {
        "id": "dotnet-desktop-runtime",
        "name": ".NET Desktop Runtime 10 (LTS)",
        "homepage": "https://dotnet.microsoft.com/pt-br/download/dotnet/10.0",
        "winget": "Microsoft.DotNet.DesktopRuntime.10",
        "choco": "dotnet-10.0-desktopruntime",
        "tags": ["runtime", "dotnet"],
    },
    "K-Lite Codec Pack Full": {"id": "k-lite-codec-pack-full"},
    "Java Runtime Environment": {
        "id": "eclipse-temurin-jre",
        "name": "Eclipse Temurin JRE 25 (LTS)",
        "homepage": "https://adoptium.net/temurin/releases/?os=windows&arch=x64&package=jre",
        "winget": "EclipseAdoptium.Temurin.25.JRE",
        "choco": "temurin25jre",
        "tags": ["java", "runtime"],
    },
    "Visual C++": {
        "id": "visual-cpp-redistributable",
        "name": "Visual C++ Redistributable (x64)",
        "winget": "Microsoft.VCRedist.2015+.x64",
        "choco": "vcredist-all",
    },
    "Visual C++ Redistributable All-in-One": {"id": "visual-cpp-redistributable-all-in-one"},
    "Microsoft Teams": {"id": "microsoft-teams"},
    "Rufus": {"winget": "Rufus.Rufus", "choco": "rufus"},
    "Ventoy": {"winget": "Ventoy.Ventoy", "choco": "ventoy"},
    "Balena Etcher": {"choco": "etcher"},
    "Dev C++": {
        "id": "dev-cpp",
        "name": "Dev-C++",
        "homepage": "https://github.com/Embarcadero/Dev-Cpp",
    },
    "XAMPP": {"winget": "ApacheFriends.Xampp"},
    "Paint.NET": {"id": "paint-net", "name": "Paint.NET", "winget": "dotPDN.PaintDotNet"},
    "McAfee Labs Stinger": {
        "id": "trellix-stinger",
        "name": "Trellix Stinger",
        "homepage": "https://www.trellix.com/downloads/free-tools/stinger",
        "choco": "stinger",
    },
    "WingetUI": {
        "id": "unigetui",
        "name": "UniGetUI",
        "homepage": "https://github.com/marticliment/UniGetUI",
        "winget": "Devolutions.UniGetUI",
        "choco": "unigetui",
        "notes": "Antigo WingetUI; gerenciador gráfico para winget, choco, pip e outros.",
    },
    "LibreOffice": {"homepage": "https://www.libreoffice.org/download/"},
    "WinPE Sergei Strelec": {"homepage": "https://sergeistrelec.name/"},
    "OnlyOffice Desktop": {"id": "onlyoffice-desktop"},
    "Notepad++": {"id": "notepad-plus-plus"},
    "Oracle VirtualBox": {"id": "oracle-virtualbox"},
    "Foxit PDF Reader": {"id": "foxit-pdf-reader", "homepage": "https://www.foxit.com/pt-br/downloads/"},
    "Logitech Options+": {
        "id": "logitech-options-plus",
        "homepage": "https://www.logitech.com/pt-br/software/logi-options-plus.html",
    },
    "Avira": {"homepage": "https://www.avira.com/pt-br/downloads"},
    "AdwCleaner": {"winget": "Malwarebytes.AdwCleaner", "choco": "adwcleaner"},
    "Malwarebytes": {"winget": "Malwarebytes.Malwarebytes", "choco": "malwarebytes"},
    "Kaspersky Vírus Remover Tools": {"id": "kaspersky-virus-removal-tool"},
    "VLC Media Player": {"id": "vlc-media-player"},
    "Geek Uninstaller": {"id": "geek-uninstaller"},
    "Revo Uninstaller": {"id": "revo-uninstaller"},
    "Google Chrome": {"id": "google-chrome"},
    "Mozilla Firefox": {"id": "mozilla-firefox"},
    "Microsoft Edge": {"id": "microsoft-edge"},
    "Hiren's BootCD": {"id": "hirens-bootcd", "name": "Hiren's BootCD PE"},
    "Tor Browser": {
        "id": "tor-browser",
        "homepage": "https://www.torproject.org/download/",
    },
    "Free Download Manager": {"id": "free-download-manager"},
    "Transmission": {"id": "transmission"},
    "Windows Sysinternals": {"id": "windows-sysinternals"},
    "Display Driver Uninstaller (DDU)": {"id": "display-driver-uninstaller"},
    "Driver Store Explorer": {"id": "driver-store-explorer"},
    "GPU-Z": {"id": "gpu-z"},
    "DNS Jumper": {"id": "dns-jumper"},
    "DNS Lock": {"id": "dns-lock"},
    "DNS Benchmark": {"id": "dns-benchmark"},
    "Windows Update Blocker": {"id": "windows-update-blocker"},
    "Defender Control": {"id": "defender-control"},
    "Easy Context Menu": {"id": "easy-context-menu"},
    "Safe Mode Launcher": {"id": "safe-mode-launcher"},
    "Switch Power Scheme": {"id": "switch-power-scheme"},
    "Temp Cleaner": {"id": "temp-cleaner"},
    "Run As Tools": {"id": "run-as-tools"},
    "Hibernate Enable or Disable": {"id": "hibernate-enable-or-disable"},
    "NTFS Drive Protection": {"id": "ntfs-drive-protection"},
    "Fix Print Spooler": {"id": "fix-print-spooler"},
    "Reduce Memory": {"id": "reduce-memory"},
    "Win Memory Cleaner": {"id": "win-memory-cleaner"},
    "Defender Remover": {"id": "defender-remover"},
    "Win11Debloat": {"id": "win11debloat"},
    "WinUtil": {"id": "winutil"},
    "Clean Mgr Plus": {"id": "clean-mgr-plus"},
    "Glary Utilities": {"id": "glary-utilities"},
    "CCleaner": {"id": "ccleaner"},
    "Optimizer": {"id": "optimizer"},
    "DISM++": {"id": "dism-plus-plus", "name": "Dism++"},
    "Scripts Cleaner Baboo": {"id": "scripts-cleaner-baboo"},
    "AskAdmin": {"id": "askadmin"},
    "PyDebloatX": {"id": "pydebloatx"},
    "Rectify": {"id": "rectify11"},
    "Firemin": {"id": "firemin"},
    "PowerToys": {
        "id": "power-toys",
        "name": "Microsoft PowerToys",
        "winget": "Microsoft.PowerToys",
        "choco": "powertoys",
    },
    "Wireshark": {"choco": "wireshark"},
    "Advanced IP Scanner": {"choco": "advanced-ip-scanner"},
    "Angry IP Scanner": {"id": "angry-ip-scanner"},
    "AnyDesk": {"id": "anydesk"},
    "RustDesk": {"id": "rustdesk"},
    "Oracle MySQL": {"id": "oracle-mysql"},
    "K-Lite": {"id": "k-lite-codec-pack-full"},
    "XAMPP": {"winget": "ApacheFriends.Xampp"},
    "3DP Net": {"id": "3dp-net"},
    "Driver SDI": {"id": "driver-sdi"},
    "Driver Backup!": {"id": "driver-backup"},
    "Driver Cloud": {"id": "driver-cloud"},
    "Driver AMD Ryzen 5 3500U": {"id": "driver-amd-ryzen-5-3500u"},
    "Driver ASUS M515D": {"id": "driver-asus-m515d"},
    "Avast": {"id": "avast-free-antivirus", "name": "Avast Free Antivirus"},
    "AVG": {"id": "avg-free-antivirus", "name": "AVG Free Antivirus"},
    "Bitdefender Anti-Vírus": {"id": "bitdefender-free-antivirus", "name": "Bitdefender Free Antivirus"},
    "Panda": {"id": "panda-free-antivirus", "name": "Panda Free Antivirus"},
    "Bitwarden Desktop": {"id": "bitwarden-desktop"},
    "Spotify": {"id": "spotify"},
    "Audacity": {"id": "audacity"},
    "AIMP": {"id": "aimp"},
    "GIMP": {"id": "gimp"},
    "Git": {"id": "git"},
    "GitHub Desktop": {"id": "github-desktop"},
    "Lazarus": {"id": "lazarus"},
    "NetBeans": {"id": "netbeans"},
    "Android Studio": {"id": "android-studio"},
    "Visual Studio Code": {"id": "visual-studio-code"},
    "WAMP Server": {"id": "wamp-server"},
    "Argo UML": {"id": "argo-uml"},
    "DVD Shrink": {"id": "dvd-shrink"},
    "Telegram": {"id": "telegram"},
    "Mozilla Thunderbird": {"id": "mozilla-thunderbird"},
    "FileZilla": {"id": "filezilla"},
    "PuTTY": {"id": "putty"},
    "Adobe Acrobat Reader DC": {"id": "adobe-acrobat-reader-dc"},
    "Brave": {"id": "brave"},
    "Opera": {"id": "opera", "choco": None},
    "Vivaldi": {"id": "vivaldi"},
    "ThrottleStop": {"id": "throttlestop"},
    "OCCT": {"id": "occt"},
    "Crystal Disk Info": {"name": "CrystalDiskInfo"},
    "Crystal Disk Mark": {"name": "CrystalDiskMark"},
    "Geekbench": {"id": "geekbench"},
    "HWiNFO": {"id": "hwinfo"},
    "Speccy": {"id": "speccy"},
    "AIDA64 Extreme": {"id": "aida64-extreme"},
    "CPU-Z": {"id": "cpu-z"},
    "ADB App Control": {"id": "adb-app-control"},
    "Platform Tools": {"id": "platform-tools", "name": "Android Platform Tools"},
    "Scrcpy": {"id": "scrcpy"},
    "iTunes": {"id": "itunes"},
    "Free Download Manager": {"id": "free-download-manager"},
    "Transmission": {"id": "transmission"},
    "SQL Server": {"id": "sql-server"},
    "WinRAR": {"id": "winrar"},
    "iTunes": {"id": "itunes"},
    "MySQL": {"id": "mysql"},
    "PostgreSQL": {"winget": "PostgreSQL.PostgreSQL"},
    "Firebird": {"winget": "FirebirdProject.Firebird"},
    "Avira": {"homepage": "https://www.avira.com/pt-br/downloads"},
    "Avast": {"id": "avast-free-antivirus", "name": "Avast Free Antivirus"},
    "AVG": {"id": "avg-free-antivirus", "name": "AVG Free Antivirus"},
    "Bitdefender Anti-Vírus": {"id": "bitdefender-free-antivirus", "name": "Bitdefender Free Antivirus"},
    "Panda": {"id": "panda-free-antivirus", "name": "Panda Free Antivirus"},
}

# URLs canônicas após a verificação de links (tools/linkcheck.py).
# Chave = URL original (legado ou override), valor = URL final sem redirecionamento.
LINK_FIXES: dict[str, str] = {
    "https://adoptium.net/temurin/releases/?os=windows&arch=x64&package=jre": "https://adoptium.net/pt-BR/temurin/releases?os=windows&arch=x64&package=jre",
    "https://br.malwarebytes.com/adwcleaner/": "https://www.malwarebytes.com/pt-br/adwcleaner",
    "https://br.malwarebytes.com/mwb-download/": "https://www.malwarebytes.com/pt-br/mwb-download",
    "https://crystalmark.info/en/download": "https://crystalmark.info/en/download/",
    "https://desktop.github.com/download": "https://desktop.github.com/download/",
    "https://developer.android.com/studio?hl=pt-br": "https://developer.android.com/studio?hl=pt-br&auto_signin=false",
    "https://developer.android.com/tools/releases/platform-tools?hl=pt-br": "https://developer.android.com/tools/releases/platform-tools?hl=pt-br&auto_signin=false",
    "https://etcher.balena.io": "https://etcher.io/",
    "https://fedoraproject.org/workstation/download": "https://fedoraproject.org/workstation/download/",
    "https://git-scm.com/downloads": "https://git-scm.com/downloads/",
    "https://github.com/marticliment/UniGetUI": "https://github.com/Devolutions/UniGetUI",
    "https://netbeans.apache.org/front/main/download": "https://netbeans.apache.org/front/main/download/",
    "https://notepad-plus-plus.org/downloads": "https://notepad-plus-plus.org/downloads/",
    "https://pendrivelinux.com/yumi-multiboot-usb-creator": "https://pendrivelinux.com/yumi-multiboot-usb-creator/",
    "https://pop.system76.com/": "https://system76.com/pop",
    "https://rufus.ie/pt_BR": "https://rufus.ie/pt_BR/",
    "https://www.aimp.ru/?do=download": "https://aimp.ru/?do=download",
    "https://www.apple.com/br/itunes": "https://www.apple.com/br/itunes/",
    "https://www.asus.com/br/supportonly/m515da/helpdesk_download": "https://www.asus.com/br/supportonly/m515da/helpdesk_download/",
    "https://www.baboo.com.br/windows-10/conteudo-essencial-windows/script-que-substitui-o-ccleaner": "https://www.baboo.com.br/tutorial-windows/script-do-baboo-para-apagar-arquivos-temporarios/",
    "https://www.biglinux.com.br/download/": "https://www.biglinux.com.br/pt-br/download/",
    "https://www.bitdefender.com/pt-br/Downloads/": "https://www.bitdefender.com/pt-br/consumer/downloads",
    "https://www.easyuefi.com/wintousb": "https://www.easyuefi.com/wintousb/",
    "https://www.firebirdsql.org/en/server-packages/": "https://firebirdsql.org/en/server-packages/",
    "https://www.foxit.com/pt-br/downloads/": "https://www.foxit.com/pt/downloads/",
    "https://www.getpaint.net/download.html": "https://paint.net/download.html",
    "https://www.google.com/intl/pt-BR/chrome": "https://www.google.com/intl/pt-BR/chrome/",
    "https://www.hirensbootcd.org/download": "https://www.hirensbootcd.org/download/",
    "https://www.hwinfo.com/download": "https://www.hwinfo.com/download/",
    "https://www.logitech.com/pt-br/software/logi-options-plus.html?": "https://www.logitech.com/pt-br/software/logi-options-plus",
    "https://www.microsoft.com/pt-br/edge/download?form=MA13FJ": "https://explore.microsoft.com/pt-br/edge/download?form=MA13FJ",
    "https://www.ocbase.com/download": "https://www.ocbase.com/download-personal",
    "https://www.onlyoffice.com/pt/download-desktop.aspx": "https://www.onlyoffice.com/pt/download-desktop",
    "https://www.rizonesoft.com/downloads/firemin/": "https://rizonesoft.com/downloads/firemin/",
    "https://www.sordum.org/7615/easy-context-menu-v1-6": "https://www.sordum.org/7615/easy-context-menu-v1-6/",
    "https://www.sordum.org/7941/askadmin-v2-0/": "https://www.sordum.org/7941/askadmin-v2-1/",
    "https://www.sordum.org/7952/dns-jumper-v2-2/": "https://www.sordum.org/7952/dns-jumper-v2-3/",
    "https://www.sordum.org/8117/ntfs-drive-protection-v1-5": "https://www.sordum.org/8117/ntfs-drive-protection-v1-5/",
    "https://www.sordum.org/8727/runastool-v1-5/": "https://www.sordum.org/8727/runastool-v1-7/",
    "https://www.sordum.org/9197/reduce-memory-v1-6": "https://www.sordum.org/9197/reduce-memory-v1-8/",
    "https://www.sordum.org/9199/fix-print-spooler-v1-3": "https://www.sordum.org/9199/fix-print-spooler-v1-3/",
    "https://www.sordum.org/9480/defender-control-v2-1": "https://www.sordum.org/9480/defender-control-v2-1/",
    "https://www.sordum.org/9502/hibernate-enable-or-disable-v1-3": "https://www.sordum.org/9502/hibernate-enable-or-disable-v1-5/",
    "https://www.system-rescue.org/Download": "https://www.system-rescue.org/Download/",
    "https://www.techpowerup.com/download/techpowerup-throttlestop": "https://www.techpowerup.com/download/techpowerup-throttlestop/",
    "https://www.techpowerup.com/download/visual-c-redistributable-runtime-package-all-in-one": "https://www.techpowerup.com/download/visual-c-redistributable-runtime-package-all-in-one/",
    "https://www.truenas.com/download-truenas-core": "https://www.truenas.com/download/",
    "https://zorin.com/os/download": "https://zorin.com/os/download/",
}

# Itens aposentados: saem do catálogo ativo e vão para catalog/_retired.yaml.
# Chave = nome original (ou "Skype"/"Twilio Authy", que só existiam no Python).
RETIRED_BY_SOURCE: dict[str, dict] = {
    "Skype": {
        "id": "skype",
        "name": "Skype",
        "since": "2025-05-05",
        "reason": "Descontinuado pela Microsoft; dados e contatos migram para o Microsoft Teams Free.",
        "replaced_by": ["microsoft-teams"],
    },
    "Twilio Authy": {
        "id": "twilio-authy",
        "name": "Authy Desktop",
        "since": "2024-08-19",
        "reason": "Apps desktop do Authy descontinuados pela Twilio.",
        "replaced_by": ["bitwarden-desktop"],
    },
    "Defraggler": {
        "id": "defraggler",
        "name": "Defraggler",
        "since": "2026-09-11",
        "reason": "End of life (Piriform/Gen Digital); download e suporte removidos.",
        "replaced_by": ["auslogics-disk-defrag"],
    },
    "VMware Player Free": {
        "id": "vmware-player-free",
        "name": "VMware Player Free",
        "since": "2024-04-30",
        "reason": "VMware Player foi descontinuado; o VMware Workstation Pro passou a ser gratuito para todos os usos.",
        "replaced_by": ["vmware-workstation-pro", "oracle-virtualbox"],
    },
    "Kaspersky Security Cloud": {
        "id": "kaspersky-security-cloud",
        "name": "Kaspersky Security Cloud",
        "since": "2022-08-04",
        "reason": "Linha descontinuada em 2022; sucessores são Kaspersky Standard/Plus/Premium.",
        "replaced_by": [],
    },
    "UNetbootin": {
        "id": "unetbootin",
        "name": "UNetbootin",
        "since": "2021-02-04",
        "reason": "Sem novos releases desde 2021 (versão 702); projeto estagnado.",
        "replaced_by": ["rufus", "ventoy", "balena-etcher"],
    },
    "Argo UML": {
        "id": "argo-uml",
        "name": "ArgoUML",
        "since": "2011-12-09",
        "reason": "Sem releases desde 2011; projeto praticamente abandonado.",
        "replaced_by": [],
    },
    "DVD Shrink": {
        "id": "dvd-shrink",
        "name": "DVD Shrink",
        "since": "2004-07-25",
        "reason": "Último release em 2004; não é mantido e tem baixa compatibilidade com Windows atual.",
        "replaced_by": [],
    },
    "DriverPack": {
        "id": "driverpack",
        "name": "DriverPack Solution",
        "since": "2021-01-01",
        "reason": "Distribuição polêmica com instaladores de terceiros/riskware; preferir Snappy Driver Installer Origin.",
        "replaced_by": ["driver-sdi"],
    },
    "Classic Paint & Sticky Notes & Calculadora Antiga": {
        "id": "classic-win7-apps",
        "name": "Classic Paint, Sticky Notes e Calculadora (win7games)",
        "since": "2026-12-21",
        "reason": "Portes não oficiais de aplicativos do Windows 7; risco de segurança e falta de atualizações.",
        "replaced_by": [],
    },
    # Removidos por política (não são 'descontinuados', mas ficam registrados para auditoria)
}

# Itens descontinuados que só existiam no app Python (Skype e Authy) entram
# apenas em `_retired.yaml`; `_removed.yaml` guarda somente remoções por política.
POLICY_REMOVED_EXTRA: list[dict] = []

# Itens extras que existiam apenas no app Python (ou substitutos diretos).
ADDITIONS: list[dict] = [
    {
        "category": "comunicacao",
        "id": "whatsapp",
        "name": "WhatsApp Desktop",
        "homepage": "https://www.whatsapp.com/download",
        "notes": "Sem pacote winget/choco confiável; o TechKit abre a página oficial de download.",
    },
    {
        "category": "desenvolvimento",
        "id": "sublime-text",
        "name": "Sublime Text 4",
        "homepage": "https://www.sublimetext.com/download",
        "winget": "SublimeHQ.SublimeText.4",
        "choco": "sublimetext4",
    },
    {
        "category": "virtualizacao",
        "id": "vmware-workstation-pro",
        "name": "VMware Workstation Pro",
        "homepage": "https://www.vmware.com/products/desktop-hypervisor/workstation-and-fusion",
        "choco": "vmwareworkstation",
        "notes": "Gratuito para uso pessoal e comercial desde 2024/2025 (substitui o VMware Player).",
    },
]

# Kits (perfis) — substituem os antigos perfis do Python.
# O terceiro perfil ("Servidores - Clientes") era idêntico ao primeiro e foi
# substituído por um perfil de servidor enxuto.
KITS: list[dict] = [
    {
        "id": "essenciais-clientes",
        "name": "Essenciais - Clientes",
        "description": "Pacote básico para estações de trabalho: navegador, acesso remoto, multimídia e documentos.",
        "items": [
            "spotify",
            "google-chrome",
            "anydesk",
            "teamviewer",
            "vlc-media-player",
            "winrar",
            "foxit-pdf-reader",
            "gimp",
            "eclipse-temurin-jre",
            "7-zip",
            "k-lite-codec-pack-full",
        ],
    },
    {
        "id": "perfil-br",
        "name": "Perfil BR - Avançado",
        "description": "Perfil completo para técnicos e uso profissional no Brasil.",
        "items": [
            "google-chrome",
            "bitwarden-desktop",
            "free-download-manager",
            "visual-studio-code",
            "spotify",
            "onlyoffice-desktop",
            "notepad-plus-plus",
            "anydesk",
            "teamviewer",
            "vlc-media-player",
            "winrar",
            "foxit-pdf-reader",
            "gimp",
            "oracle-virtualbox",
            "eclipse-temurin-jre",
            "7-zip",
            "k-lite-codec-pack-full",
        ],
    },
    {
        "id": "perfil-servidor",
        "name": "Perfil Servidor",
        "description": "Ferramentas enxutas para servidores Windows: utilitários, acesso remoto e runtime.",
        "items": [
            "7-zip",
            "winrar",
            "notepad-plus-plus",
            "visual-studio-code",
            "anydesk",
            "teamviewer",
            "putty",
            "google-chrome",
            "vlc-media-player",
            "eclipse-temurin-jre",
            "dotnet-desktop-runtime",
            "windows-sysinternals",
        ],
    },
]


def slugify(name: str) -> str:
    s = name.lower()
    s = (
        s.replace("++", "-plus-plus")
        .replace("#", "-sharp")
        .replace("&", " e ")
        .replace("+", "-plus")
    )
    s = re.sub(r"[^a-z0-9]+", "-", s)
    return s.strip("-")


def clean_url(url: str) -> str:
    return url.strip().rstrip("`'\".,;").replace(" ", "%20")


def is_denied_url(url: str) -> bool:
    low = url.lower()
    if any(low.startswith(f"http://{h}") or low.startswith(f"https://{h}") for h in DENY_HOSTS):
        return True
    return any(frag.lower() in low for frag in DENY_URL_FRAGMENTS)


def parse_menu_md(text: str) -> list[dict]:
    """Extrai os itens do Menu_Principal.md (tabelas Markdown)."""
    lines = text.splitlines()
    records: list[dict] = []
    current_heading: str | None = None
    i = 0
    while i < len(lines):
        line = lines[i].strip()
        # Linha de título de categoria: | **Título** | + |---|
        m_heading = re.match(r"^\|\s*\*\*(.+?)\*\*\s*\|\s*$", line)
        if (
            m_heading
            and i + 1 < len(lines)
            and re.match(r"^\|\s*-+(?:\s*\|\s*-+)*\s*\|?\s*$", lines[i + 1].strip())
        ):
            current_heading = m_heading.group(1).strip()
            i += 2
            continue
        # Linha de item de software: | **Nome** | ... |
        m_item = re.match(r"^\|\s*\*\*(.+?)\*\*\s*\|(.*)$", line)
        if m_item and current_heading is not None and not line.startswith("| **Software"):
            name = m_item.group(1).strip()
            rest = m_item.group(2)
            winget_m = re.search(r"--id=([^\s`]+)", line)
            choco_m = re.search(r"choco install ([\w.\-]+)", line)
            urls = [clean_url(u) for u in re.findall(r"\((https?://[^)]*)\)", rest)]
            records.append(
                {
                    "source_name": name,
                    "heading": current_heading,
                    "winget": winget_m.group(1).strip() if winget_m else None,
                    "choco": choco_m.group(1).strip() if choco_m else None,
                    "urls": urls,
                }
            )
        i += 1
    return records


def build_catalog(records: list[dict]) -> tuple[list[dict], list[dict], list[dict]]:
    """Retorna (categorias com itens, retired, removed)."""
    categories: dict[str, dict] = {
        c["id"]: {"id": c["id"], "name": c["name"], "items": []} for c in CATEGORIES
    }
    retired: list[dict] = []
    removed: list[dict] = list(POLICY_REMOVED_EXTRA)
    seen_retired: set[str] = set()

    def add_removed(name: str, reason: str, source: str = "Menu_Principal.md") -> None:
        removed.append({"name": name, "reason": reason, "source": source})

    def add_retired(entry: dict) -> None:
        if entry["id"] in seen_retired:
            return
        seen_retired.add(entry["id"])
        retired.append(entry)

    for rec in records:
        source_name = rec["source_name"]
        heading = rec["heading"]
        mapping = HEADING_MAP.get(heading)
        if mapping is None or not mapping[0]:
            # Categoria removida por política ou desconhecida
            if mapping is None:
                print(f"[aviso] seção desconhecida ignorada: {heading!r} (item {source_name})", file=sys.stderr)
            add_removed(source_name, f"Seção removida por política: {heading}")
            continue
        category_id, subcategory = mapping

        if source_name in RETIRED_BY_SOURCE:
            add_retired(RETIRED_BY_SOURCE[source_name])
            continue

        ov = OVERRIDES.get(source_name, {})
        if ov.get("drop"):
            add_removed(source_name, ov.get("drop_reason", "Removido por decisão editorial"))
            continue

        urls = [u for u in rec["urls"] if not is_denied_url(u)]
        if not urls:
            if rec["urls"]:
                reason = "Link em host removido por política (TeraBox/ativador/bios-pw)"
            else:
                reason = "Sem link oficial válido"
            add_removed(source_name, reason)
            continue

        homepage = ov.get("homepage") or urls[0]
        if homepage.startswith("http://"):
            homepage = "https://" + homepage[len("http://") :]
        homepage = LINK_FIXES.get(homepage, homepage)

        name = ov.get("name") or source_name
        item_id = ov.get("id") or slugify(name)
        item: dict = {
            "id": item_id,
            "name": name,
            "homepage": homepage,
        }
        winget = ov.get("winget") if "winget" in ov else rec["winget"]
        choco = ov.get("choco") if "choco" in ov else rec["choco"]
        if winget:
            item["winget"] = winget
        if choco:
            item["choco"] = choco
        if ov.get("download"):
            item["download"] = ov["download"]
        if ov.get("download_args"):
            item["download_args"] = ov["download_args"]
        if ov.get("sha256"):
            item["sha256"] = ov["sha256"]
        if ov.get("requires_admin"):
            item["requires_admin"] = True
        item_subcategory = ov.get("subcategory") or subcategory
        if item_subcategory:
            item["subcategory"] = item_subcategory
        if ov.get("tags"):
            item["tags"] = list(ov["tags"])
        if ov.get("notes"):
            item["notes"] = ov["notes"]
        categories[category_id]["items"].append(item)

    # Adições do Python / substituições diretas
    for add in ADDITIONS:
        item = {k: v for k, v in add.items() if k != "category" and v is not None}
        categories[add["category"]]["items"].append(item)

    # Itens extras do Python que foram aposentados
    for source in ("Skype", "Twilio Authy"):
        if source in RETIRED_BY_SOURCE:
            add_retired(RETIRED_BY_SOURCE[source])

    # Garante que IDs sejam únicos
    seen_ids: dict[str, str] = {}
    for cat in categories.values():
        for item in cat["items"]:
            if item["id"] in seen_ids:
                raise SystemExit(
                    f"ID duplicado: {item['id']} ({item['name']} e {seen_ids[item['id']]})"
                )
            seen_ids[item["id"]] = item["name"]

    # Remove categorias vazias
    active = [c for c in CATEGORIES if categories[c["id"]]["items"]]
    return [categories[c["id"]] for c in active], retired, removed


def category_label(item: dict) -> str:
    return item.get("subcategory", "")


def dump_yaml(path: Path, data: dict) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    body = yaml.safe_dump(data, sort_keys=False, allow_unicode=True, width=110)
    path.write_text(body, encoding="utf-8")


def write_catalog(categories: list[dict], retired: list[dict], removed: list[dict]) -> dict[str, dict]:
    CATALOG_DIR.mkdir(parents=True, exist_ok=True)
    # Limpa arquivos YAML antigos de categorias (mantendo _retired/_removed e kits/)
    for old in CATALOG_DIR.glob("*.yaml"):
        if old.name not in {"_retired.yaml", "_removed.yaml"}:
            old.unlink()

    index: dict[str, dict] = {}
    for cat in categories:
        data = {"id": cat["id"], "name": cat["name"], "items": cat["items"]}
        dump_yaml(CATALOG_DIR / f"{cat['id']}.yaml", data)
        for item in cat["items"]:
            index[item["id"]] = {
                "name": item["name"],
                "category": cat["id"],
                "category_name": cat["name"],
                "subcategory": item.get("subcategory"),
                "winget": item.get("winget"),
                "choco": item.get("choco"),
                "homepage": item.get("homepage"),
            }

    dump_yaml(
        CATALOG_DIR / "_retired.yaml",
        {
            "retired": sorted(retired, key=lambda r: r["name"].lower()),
        },
    )
    dump_yaml(CATALOG_DIR / "_removed.yaml", {"removed": removed})
    return index


def write_kits(index: dict[str, dict]) -> list[dict]:
    KITS_DIR.mkdir(parents=True, exist_ok=True)
    for old in KITS_DIR.glob("*.yaml"):
        old.unlink()
    written = []
    for kit in KITS:
        missing = [i for i in kit["items"] if i not in index]
        if missing:
            raise SystemExit(f"Kit {kit['id']} referencia itens inexistentes: {missing}")
        data = {
            "id": kit["id"],
            "name": kit["name"],
            "description": kit["description"],
            "items": kit["items"],
        }
        dump_yaml(KITS_DIR / f"{kit['id']}.yaml", data)
        written.append(data)
    return written


def write_menu_doc(categories: list[dict], kits: list[dict]) -> None:
    out: list[str] = []
    out.append("<!-- Documento gerado por tools/migrate/import_catalog.py. Não edite manualmente. -->")
    out.append("# Menu Principal - TechKit")
    out.append("")
    out.append(
        "Catálogo de softwares do TechKit. A instalação usa **winget** ou **Chocolatey** como "
        "prioridade; quando não existe pacote, o app abre o **site oficial** (ou baixa o "
        "instalador quando o catálogo possui uma URL direta verificada)."
    )
    out.append("")
    total = sum(len(c["items"]) for c in categories)
    winget = sum(1 for c in categories for i in c["items"] if i.get("winget"))
    choco = sum(1 for c in categories for i in c["items"] if i.get("choco"))
    out.append(
        f"**Resumo:** {total} itens em {len(categories)} categorias · "
        f"{winget} com winget · {choco} com Chocolatey · {len(kits)} kits."
    )
    out.append("")
    out.append("## Kits")
    out.append("")
    for kit in kits:
        out.append(f"### {kit['name']} (`{kit['id']}`)")
        out.append("")
        out.append(kit["description"])
        out.append("")
        out.append(", ".join(kit["items"]))
        out.append("")
    for cat in categories:
        out.append(f"## {cat['name']}")
        out.append("")
        groups: list[tuple[str | None, list[dict]]] = []
        for item in cat["items"]:
            sub = item.get("subcategory")
            if not groups or groups[-1][0] != sub:
                groups.append((sub, []))
            groups[-1][1].append(item)
        for sub, group_items in groups:
            if sub:
                out.append(f"### {sub}")
                out.append("")
            out.append("| Software | Site Oficial | Chocolatey | Winget |")
            out.append("|----------|--------------|------------|--------|")
            for item in group_items:
                choco_cmd = f"`choco install {item['choco']}`" if item.get("choco") else ""
                winget_cmd = (
                    f"`winget install --id={item['winget']} -e`" if item.get("winget") else ""
                )
                extra = ""
                if item.get("download"):
                    extra = f" [Download direto]({item['download']})"
                out.append(
                    f"| **{item['name']}** | [Site Oficial]({item['homepage']}){extra} | {choco_cmd} | {winget_cmd} |"
                )
            out.append("")
    (DOCS_DIR / "Menu_Principal.md").write_text("\n".join(out) + "\n", encoding="utf-8")


def write_migration_doc(
    categories: list[dict],
    retired: list[dict],
    removed: list[dict],
    kits: list[dict],
) -> None:
    total = sum(len(c["items"]) for c in categories)
    winget = sum(1 for c in categories for i in c["items"] if i.get("winget"))
    choco = sum(1 for c in categories for i in c["items"] if i.get("choco"))
    offline = [i for c in categories for i in c["items"] if not i.get("winget") and not i.get("choco")]
    no_winget = [i for c in categories for i in c["items"] if not i.get("winget")]
    no_choco = [i for c in categories for i in c["items"] if not i.get("choco")]
    retired_tb = sum(1 for r in removed if "TeraBox" in r["reason"] or "terabox" in r["reason"].lower())

    out: list[str] = []
    out.append("<!-- Documento gerado por tools/migrate/import_catalog.py. Não edite manualmente. -->")
    out.append("# Migração - SystemTI + Projeto-Softwares → TechKit")
    out.append("")
    out.append("Este documento registra o que foi importado, corrigido, adicionado e removido")
    out.append("ao consolidar os dois repositórios legados no catálogo do TechKit.")
    out.append("")
    out.append("## Resumo")
    out.append("")
    out.append(f"- Itens ativos no catálogo: **{total}** em **{len(categories)}** categorias")
    out.append(f"- Itens com pacote **winget**: **{winget}** ({total - winget} sem winget)")
    out.append(f"- Itens com pacote **Chocolatey**: **{choco}** ({total - choco} sem choco)")
    out.append(f"- Itens **somente via site/download oficial**: **{len(offline)}**")
    out.append(f"- Itens descontinuados/retirados para `_retired.yaml`: **{len(retired)}**")
    out.append(f"- Itens removidos por política (TeraBox/ativadores/etc.): **{len(removed)}**")
    out.append(f"- Kits disponíveis: **{len(kits)}**")
    out.append("")
    out.append("## Decisões aplicadas")
    out.append("")
    out.append("- **Fonte única**: `catalog/*.yaml`; `docs/Menu_Principal.md` é gerado a partir dele.")
    out.append("- **Links removidos por política**: TeraBox (softwares pagos/ativadores), ativadores")
    out.append("  MAS/massgrave e `bios-pw.org` não fazem parte do catálogo.")
    out.append("- **Descontinuados**: Skype, Defraggler, VMware Player Free, Kaspersky Security Cloud,")
    out.append("  UNetbootin, ArgoUML, DVD Shrink, DriverPack, pacotes do win7games e Authy Desktop foram")
    out.append("  movidos para `catalog/_retired.yaml` com motivo e substituto.")
    out.append("- **Correções de links**: TeamViewer (apontava para download Linux), LibreOffice, Tor")
    out.append("  Browser, Sergei Strelec, VMware, Format Factory (nome/URL), Foxit, Logitech, Avira,")
    out.append("  CrystalDiskInfo (backtick solto na tabela) e Hiren's BootCD PE.")
    out.append("- **Pacotes padronizados**: IDs sem versão (Firebird, PostgreSQL, XAMPP), `.NET Desktop")
    out.append("  Runtime 10`, Eclipse Temurin JRE 25 (no lugar do Oracle JRE 8), Paint.NET,")
    out.append("  Visual C++ Redistributable, UniGetUI (antigo WingetUI), Trellix Stinger.")
    out.append("- **Itens adicionados a partir do app Python**: WhatsApp Desktop, Sublime Text 4 e")
    out.append("  VMware Workstation Pro (gratuito, substitui o Player).")
    out.append("- **Kits**: `essenciais-clientes`, `perfil-br` e `perfil-servidor`. O antigo perfil")
    out.append("  \"Servidores - Clientes\" era idêntico ao de Essenciais e virou um perfil enxuto.")
    out.append("  O perfil BR perdeu o Authy (descontinuado) e mantém o Bitwarden.")
    out.append("")
    out.append("## Itens ativos por categoria")
    out.append("")
    for cat in categories:
        out.append(f"### {cat['name']} (`{cat['id']}`) — {len(cat['items'])}")
        out.append("")
        for item in cat["items"]:
            extras = []
            if item.get("winget"):
                extras.append(f"winget `{item['winget']}`")
            if item.get("choco"):
                extras.append(f"choco `{item['choco']}`")
            if not extras:
                extras.append("somente site oficial")
            out.append(f"- **{item['name']}** — " + ", ".join(extras))
        out.append("")
    out.append("## Itens sem pacote (somente link oficial)")
    out.append("")
    for item in sorted(offline, key=lambda i: i["name"].lower()):
        out.append(f"- {item['name']} — {item['homepage']}")
    out.append("")
    out.append("## Itens descontinuados / retirados (`_retired.yaml`)")
    out.append("")
    out.append("| Item | Desde | Motivo | Substitutos |")
    out.append("|------|-------|--------|-------------|")
    for r in sorted(retired, key=lambda r: r["name"].lower()):
        repl = ", ".join(r["replaced_by"]) if r["replaced_by"] else "—"
        out.append(f"| **{r['name']}** | {r['since']} | {r['reason']} | {repl} |")
    out.append("")
    out.append("## Itens removidos por política (`_removed.yaml`)")
    out.append("")
    out.append(
        f"Total: {len(removed)} (links em hosts removidos por política: {retired_tb})."
    )
    out.append("")
    out.append("| Item | Origem | Motivo |")
    out.append("|------|--------|--------|")
    for r in removed:
        out.append(f"| {r['name']} | {r['source']} | {r['reason']} |")
    out.append("")
    out.append("## Observações sobre o legado")
    out.append("")
    out.append("- As fontes Python/Bat foram copiadas para `legacy/` apenas para consulta; nenhum")
    out.append("  executável/binário foi trazido do repositório antigo.")
    out.append("- A pasta `Ativadores Windows Office` do legado Bat foi omitida do TechKit.")
    out.append("- `my_softwares_dev.py` tinha URLs de Scrcpy/iTunes trocadas, URL quebrada do 3DP Net")
    out.append("  (`...phpstall`), kits duplicados e IDs conflitantes; tudo isso foi normalizado no")
    out.append("  catálogo YAML.")
    (DOCS_DIR / "MIGRACAO.md").write_text("\n".join(out) + "\n", encoding="utf-8")


def write_status_doc(categories: list[dict], retired: list[dict], removed: list[dict]) -> None:
    total = sum(len(c["items"]) for c in categories)
    winget = sum(1 for c in categories for i in c["items"] if i.get("winget"))
    choco = sum(1 for c in categories for i in c["items"] if i.get("choco"))
    neither = [i for c in categories for i in c["items"] if not i.get("winget") and not i.get("choco")]
    out: list[str] = []
    out.append("<!-- Documento gerado por tools/migrate/import_catalog.py. Não edite manualmente. -->")
    out.append("# Status do catálogo TechKit")
    out.append("")
    out.append("| Métrica | Valor |")
    out.append("|---------|-------|")
    out.append(f"| Itens ativos | {total} |")
    out.append(f"| Categorias | {len(categories)} |")
    out.append(f"| Com winget | {winget} ({winget * 100 // max(total, 1)}%) |")
    out.append(f"| Com Chocolatey | {choco} ({choco * 100 // max(total, 1)}%) |")
    out.append(f"| Somente link oficial | {len(neither)} |")
    out.append(f"| Descontinuados registrados | {len(retired)} |")
    out.append(f"| Removidos por política | {len(removed)} |")
    out.append("")
    out.append("## Cobertura por categoria")
    out.append("")
    out.append("| Categoria | Itens | winget | choco | Só link |")
    out.append("|-----------|-------|--------|-------|---------|")
    for cat in categories:
        w = sum(1 for i in cat["items"] if i.get("winget"))
        c = sum(1 for i in cat["items"] if i.get("choco"))
        n = sum(1 for i in cat["items"] if not i.get("winget") and not i.get("choco"))
        out.append(f"| {cat['name']} | {len(cat['items'])} | {w} | {c} | {n} |")
    out.append("")
    out.append("## Itens mantidos em observação")
    out.append("")
    out.append("- **Dism++**: último release em 2023; mantido com aviso de baixa manutenção.")
    out.append("- **Speccy / CCleaner**: ainda mantidos pela Piriform/Gen Digital, porém com ofertas")
    out.append("  comerciais no instalador; o winget/choco evita o instalador casado quando possível.")
    out.append("- **Driver SDI**: usar Snappy Driver Installer Origin; DriverPack foi retirado.")
    out.append("- **.NET Desktop Runtime 10 / Temurin 25 JRE**: versões LTS atuais.")
    out.append("- **WhatsApp Desktop**: sem ID winget/choco confiável verificado; abre o link oficial.")
    out.append("")
    out.append("Os resultados de verificação de links ficam em `docs/LINK-REPORT.md` e")
    out.append("`catalog/link-status.json` (atualizados por `tools/linkcheck.py`).")
    (DOCS_DIR / "STATUS.md").write_text("\n".join(out) + "\n", encoding="utf-8")


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument(
        "--source-md",
        type=Path,
        default=ROOT.parent / "SystemTI" / "Sofwares" / "Menu_Principal.md",
        help="Caminho do Menu_Principal.md legado",
    )
    args = parser.parse_args()
    if not args.source_md.exists():
        print(f"Arquivo não encontrado: {args.source_md}", file=sys.stderr)
        return 1

    records = parse_menu_md(args.source_md.read_text(encoding="utf-8"))
    print(f"Lidos {len(records)} itens de {args.source_md}")
    categories, retired, removed = build_catalog(records)
    index = write_catalog(categories, retired, removed)
    kits = write_kits(index)
    DOCS_DIR.mkdir(parents=True, exist_ok=True)
    write_menu_doc(categories, kits)
    write_migration_doc(categories, retired, removed, kits)
    write_status_doc(categories, retired, removed)

    total = sum(len(c["items"]) for c in categories)
    print(
        f"Catálogo gerado: {total} itens ativos em {len(categories)} categorias, "
        f"{len(retired)} aposentados, {len(removed)} removidos, {len(kits)} kits."
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
