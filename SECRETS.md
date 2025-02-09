
# Инструкция по использованию Secrets

## Replit Secrets

1. В Replit откройте вкладку "Tools" слева и выберите "Secrets"
2. Нажмите "+ New Secret" для добавления нового секрета
3. Введите:
   - Key: название секрета (например, GOOGLE_CREDENTIALS)
   - Value: значение секрета 
4. Нажмите "Add Secret"

Доступ к секретам в коде C#:
```csharp
string secret = Environment.GetEnvironmentVariable("GOOGLE_CREDENTIALS");
```

## GitHub Secrets

1. В репозитории GitHub перейдите в Settings -> Secrets and variables -> Actions
2. Нажмите "New repository secret"
3. Введите:
   - Name: название секрета
   - Value: значение секрета
4. Нажмите "Add secret"

Использование в GitHub Actions:
```yaml
steps:
  - name: Use Secret
    env:
      MY_SECRET: ${{ secrets.MY_SECRET }}
```

## Важные правила безопасности

- Никогда не храните секреты в коде
- Не коммитьте файлы с секретами в репозиторий
- Используйте разные секреты для разработки и продакшена
- Регулярно обновляйте секреты
- Ограничивайте доступ к секретам
