@echo off
chcp 65001 >nul
echo.
echo =================================================
echo Настройка Unity-проекта для GitHub
echo Репозиторий: https://github.com/NikAlexx/unity_steal_sneakers
echo =================================================
echo.
echo [1/6] Скачиваем стандартный .gitignore для Unity...
powershell -Command "try { Invoke-WebRequest -Uri 'https://raw.githubusercontent.com/github/gitignore/main/Unity.gitignore' -OutFile '.gitignore' -ErrorAction Stop } catch { exit 1 }" 2>nul
if exist .gitignore (
    echo     .gitignore успешно скачан.
) else (
    echo.
    echo     ОШИБКА: Не удалось скачать .gitignore автоматически.
    echo     Возможные причины:
    echo     - Нет интернета
    echo     - PowerShell заблокирован (ExecutionPolicy)
    echo     - Антивирус/файрвол блокирует
    echo.
    echo     Ручное решение:
    echo     1. Перейди по ссылке: https://github.com/github/gitignore/blob/main/Unity.gitignore
    echo     2. Нажми Raw ^> Сохрани как .gitignore в папку проекта
    echo     3. Запусти этот батник заново (или продолжи вручную ниже)
    echo.
    pause
    goto manual_continue
)

echo.
echo [2/6] Добавляем свои игноры (ZIP-билды и архивы)...
echo. >> .gitignore
echo # Custom ignores for your builds >> .gitignore
echo build_*.zip >> .gitignore
echo *.7z >> .gitignore
echo *.log >> .gitignore

:manual_continue
echo.
echo [3/6] Инициализируем git (если ещё не сделано)...
git init

echo.
echo [4/6] Добавляем файлы в git...
git add .

echo.
echo [5/6] Делаем первый коммит...
git commit -m "Initial commit: Unity project with proper .gitignore"

echo.
echo [6/6] Настраиваем remote и пушим...
git remote add origin https://github.com/NikAlexx/unity_steal_sneakers.git 2>nul
git branch -M main
echo.
echo ВНИМАНИЕ: Сейчас будет запрос логина и пароля GitHub.
echo Логин: твой ник (NikAlexx)
echo Пароль: ВМЕСТО пароля введи СВОЙ НОВЫЙ Personal Access Token (не старый!)
echo.
git push -u origin main

echo.
echo =================================================
echo Готово! (если пуш прошёл успешно)
echo Проверь репозиторий: https://github.com/NikAlexx/unity_steal_sneakers
echo =================================================
pause