@echo off
setlocal
set "DIR=%~dp0"
start "" "%DIR%AudioMirror.exe" --log "%DIR%mirror.log"
