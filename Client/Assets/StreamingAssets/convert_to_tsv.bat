@echo off
chcp 65001 >nul
echo 正在将 boostrapi18n.csv 转换为 boostrapi18n.tsv...
echo.

python csv_to_tsv.py

if %errorlevel% equ 0 (
    echo.
    echo 转换完成！
) else (
    echo.
    echo 转换失败，请检查错误信息。
    pause
)
