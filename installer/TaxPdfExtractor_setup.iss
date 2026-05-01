#define AppName      "세금계산서 PDF 추출기"
#define AppNameEn    "TaxPdfExtractor"
#define AppVersion   "1.0"
#define AppPublisher "STTax"
#define AppExeName   "TaxPdfExtractor.exe"
#define SourceDir    "E:\D_Project\TaxPdfExtractor\publish"
#define ResDir       "E:\D_Project\installer_resources\bin"
#define OutputDir    "H:\내 드라이브\AutoTaxSystem"

[Setup]
AppId={{C5D6E7F8-A9B0-1234-CDEF-012345678902}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
AppComments=PDF 세금계산서를 엑셀로 변환하는 추출 프로그램
DefaultDirName={autopf}\{#AppNameEn}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
OutputDir={#OutputDir}
OutputBaseFilename={#AppNameEn}_Setup_v{#AppVersion}
SetupIconFile={#ResDir}\TaxPdfExtractor.ico
WizardImageFile={#ResDir}\TaxPdfExtractor_wizard.bmp
WizardSmallImageFile={#ResDir}\TaxPdfExtractor_small.bmp
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\{#AppExeName}
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "korean"; MessagesFile: "compiler:Languages\Korean.isl"

[CustomMessages]
korean.WelcomeLabel1=세금계산서 PDF 추출기 설치 마법사
korean.WelcomeLabel2=PDF 형식의 세금계산서를 엑셀(xlsx)로 자동 변환하는 프로그램입니다.%n%n별도 설치 필요 없이 바로 사용 가능합니다.%n%n계속하려면 [다음]을 클릭하세요.
korean.FinishedLabel=세금계산서 PDF 추출기 설치가 완료되었습니다.%n%n PDF 파일을 프로그램에 드래그하거나 [파일 열기]로 변환을 시작하세요.

[Tasks]
Name: "desktopicon"; Description: "바탕 화면에 아이콘 만들기"; GroupDescription: "추가 옵션:"; Flags: unchecked

[Files]
Source: "{#SourceDir}\{#AppExeName}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}";          Filename: "{app}\{#AppExeName}"; IconFilename: "{app}\{#AppExeName}"
Name: "{group}\{#AppName} 제거";    Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}";   Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "세금계산서 PDF 추출기 실행"; Flags: nowait postinstall skipifsilent
