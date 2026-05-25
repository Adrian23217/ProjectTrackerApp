# Как залить проект на GitHub (Adrian23217)

## Шаг 1 — Создать репозиторий на сайте

1. Откройте https://github.com/new
2. **Repository name:** `ProjectTrackerApp` (или `treker-uchebnyh-proektov`)
3. **Public**
4. **НЕ** ставьте галочки "Add README" / "Add .gitignore"
5. Нажмите **Create repository**

## Шаг 2 — В PowerShell выполните (после создания репозитория)

Замените `ИМЯ_РЕПО` на имя, которое выбрали в шаге 1:

```powershell
cd C:\Users\724\ProjectTrackerApp
git init
git add .
git commit -m "Трекер учебных проектов - учебная практика, вариант 14"
git branch -M main
git remote add origin https://github.com/Adrian23217/ИМЯ_РЕПО.git
git push -u origin main
```

## Шаг 3 — Вход в GitHub

При `git push` откроется окно входа или запрос логина:
- логин: **Adrian23217**
- пароль: **Personal Access Token** (не пароль от аккаунта!)

Токен: GitHub → Settings → Developer settings → Personal access tokens → Generate new token (classic) → права **repo** → скопировать токен и вставить как пароль.

## Ссылка для отчёта

https://github.com/Adrian23217/ИМЯ_РЕПО
