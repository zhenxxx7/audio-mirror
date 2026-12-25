@echo off
taskkill /IM AudioMirror.exe /F >nul 2>&1
if %ERRORLEVEL%==0 (
    echo AudioMirror stopped.
) else (
    echo AudioMirror was not running.
)
