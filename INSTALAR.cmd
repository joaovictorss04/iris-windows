@echo off
chcp 65001 >nul
title Instalar a Iris
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Iris\instalar-tudo.ps1" %*
echo.
pause
