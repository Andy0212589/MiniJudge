@echo off
cd /d "%~dp0"
powershell.exe -NoProfile -Command "& ($env:WINDIR + '\Microsoft.NET\Framework64\v4.0.30319\csc.exe') /nologo /optimize+ /target:winexe /win32icon:app.ico ('/out:' + ((Get-Content -Encoding UTF8 -TotalCount 1 README.md).Substring(2)) + '.exe') Judge.cs; exit $LASTEXITCODE"
exit /b %errorlevel%
