@echo off
chcp 65001 >nul
echo.
echo =================================================
echo Настройка Unity-проекта для GitHub
echo Репозиторий: https://github.com/NikAlexx/unity_steal_sneakers
echo =================================================
echo.
echo [1/6] Скачиваем стандартный .gitignore для Unity...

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