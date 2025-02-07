
# 🤖 Telegram бот для тестирования по ООП

## 🔧 Настройка Telegram бота

1. 📱 Откройте Telegram и найдите @BotFather
2. ⌨️ Отправьте команду `/newbot`
3. ✏️ Введите имя для вашего бота (например "OOP Quiz Bot")
4. 🏷️ Введите username для бота (должен заканчиваться на 'bot', например "oopquiz_bot")
5. 🔑 BotFather выдаст токен - скопируйте его
6. 📝 Откройте файл `appsettings.json` и вставьте токен в поле "Token":
```json
{
  "BotConfiguration": {
    "Token": "ВАШ_ТОКЕН_БОТА"
  }
}
```

## 📊 Настройка Google Sheets

1. 🌐 Перейдите на [Google Cloud Console](https://console.cloud.google.com)
2. 📁 Создайте новый проект
3. ✅ Включите Google Sheets API:
   - 📚 В меню слева выберите "APIs & Services" > "Library"
   - 🔍 Найдите "Google Sheets API"
   - ▶️ Нажмите "Enable"
4. 🔐 Создайте OAuth 2.0 Client ID:
   - 🛠️ В меню слева выберите "APIs & Services" > "Credentials"
   - ➕ Нажмите "Create Credentials" > "OAuth client ID"
   - 📋 Выберите тип приложения "Desktop app"
   - 💾 Скопируйте Client ID и Client Secret
   - 📝 Вставьте их в `appsettings.json`:
```json
{
  "GoogleSheets": {
    "ClientId": "ВАШ_CLIENT_ID",
    "ClientSecret": "ВАШ_CLIENT_SECRET"
  }
}
```

## 📝 Создание таблицы с вопросами

1. 📊 Откройте [Google Sheets](https://sheets.google.com)
2. ➕ Создайте новую таблицу
3. 📋 Структура таблицы:
   - 📝 Колонка A: Текст вопроса
   - 🔤 Колонки B-E: Варианты ответов
   - ✅ Правильный ответ выделите жирным шрифтом
4. 🔒 Настройте доступ:
   - 🔗 Нажмите кнопку "Share" (Поделиться)
   - 👥 Выберите "Anyone with the link" (Доступ по ссылке)
   - 👁️ Установите права "Viewer" (Просмотр)
5. 📋 Скопируйте ID таблицы из URL:
   - 🔗 URL имеет вид: `https://docs.google.com/spreadsheets/d/SPREADSHEET_ID/edit`
   - 📝 Скопируйте SPREADSHEET_ID
6. 💾 Вставьте ID в `appsettings.json`:
```json
{
  "GoogleSheets": {
    "SpreadsheetId": "ВАШ_SPREADSHEET_ID"
  }
}
```

## 🚀 Запуск бота

1. ✔️ Убедитесь, что все токены и ключи правильно вставлены в `appsettings.json`
2. ▶️ Запустите проект
3. ✨ При успешном запуске увидите сообщение "Бот @your_bot_name запущен и готов к работе"

## 📋 Формат вопросов в таблице

| Вопрос ❓ | Вариант A | Вариант B | Вариант C | Вариант D |
|-----------|-----------|-----------|-----------|-----------|
| Что такое ООП? | Ответ 1 | **Правильный ответ** | Ответ 3 | Ответ 4 |

✏️ Правильный ответ должен быть выделен жирным шрифтом в Google Sheets.
