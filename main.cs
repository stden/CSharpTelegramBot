using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using System.Linq;
using System.Collections.Generic;

class Program {
  private static string WrapButtonText(string text) {
    // Wrap text at approximately 30 characters, at word boundaries
    const int maxLineLength = 30;

    if (text.Length <= maxLineLength)
      return text;

    var words = text.Split(' ');
    var lines = new List<string>();
    var currentLine = new List<string>();
    var currentLength = 0;

    foreach (var word in words) {
      if (currentLength + word.Length + 1 <= maxLineLength) {
        currentLine.Add(word);
        currentLength += word.Length + 1;
      } else {
        if (currentLine.Any())
          lines.Add(string.Join(" ", currentLine));
        currentLine.Clear();
        currentLine.Add(word);
        currentLength = word.Length;
      }
    }

    if (currentLine.Any())
      lines.Add(string.Join(" ", currentLine));

    return string.Join("\n", lines);
  }

  private static QuizService? quizService;

  static async Task Main(string[] args) {
    var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

    var token = configuration.GetSection("BotConfiguration:Token").Value ??
                Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN") ??
                throw new InvalidOperationException("Bot token not found");

    var credentials = configuration.GetSection("GoogleSheets:Credentials").Get<Dictionary<string, object>>();
    var credentialsJson = System.Text.Json.JsonSerializer.Serialize(credentials, new JsonSerializerOptions { 
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
    }) ?? throw new InvalidOperationException("Google credentials not found");
    var spreadsheetId = configuration.GetSection("GoogleSheets:SpreadsheetId").Value ??
                        throw new InvalidOperationException("Spreadsheet ID not found");
    var progressSpreadsheetId = configuration.GetSection("GoogleSheets:ProgressSpreadsheetId").Value ??
                                throw new InvalidOperationException("Progress Spreadsheet ID not found");
    quizService = new QuizService(credentials, spreadsheetId, progressSpreadsheetId);

    var botClient = new TelegramBotClient(token);

    using CancellationTokenSource cts = new ();

    ReceiverOptions receiverOptions = new () {
      AllowedUpdates = Array.Empty<UpdateType>()
    };

    botClient.StartReceiving(
      updateHandler: HandleUpdateAsync,
      pollingErrorHandler: HandlePollingErrorAsync,
      receiverOptions: receiverOptions,
      cancellationToken: cts.Token
    );

    var me = await botClient.GetMeAsync();
    Console.WriteLine($"Бот @{me.Username} запущен и готов к работе");
    Console.ReadLine();

    cts.Cancel();
  }

  static async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken) {
    long chatId;

    if (update.CallbackQuery?.Message?.Chat != null && update.CallbackQuery.Data != null) {
      chatId = update.CallbackQuery.Message.Chat.Id;
      var answer = update.CallbackQuery.Data;
      if (quizService == null) {
        await botClient.SendTextMessageAsync(
          chatId: chatId,
          text: "⚠️ Извините, сервис временно недоступен. Пожалуйста, попробуйте позже.",
          cancellationToken: cancellationToken);
        return;
      }

      var (isCorrect, feedback, isFinished) = quizService.CheckAnswer(chatId, answer);

      await botClient.AnswerCallbackQueryAsync(
        callbackQueryId: update.CallbackQuery.Id,
        cancellationToken: cancellationToken);

      await botClient.SendTextMessageAsync(
        chatId: chatId,
        text: feedback,
        cancellationToken: cancellationToken);

      if (!isFinished) {
        await SendNextQuestion(botClient, chatId, cancellationToken);
      }
      return;
    }

    if (update.Message is not { } message)
      return;
    if (message.Text is not { } messageText)
      return;

    chatId = message.Chat.Id;

    if (messageText == "/start") {
      await botClient.SendTextMessageAsync(
        chatId: chatId,
        text: "👋 Добро пожаловать в тест по ООП в C++! ✨\n🎓 Давайте проверим ваши знания! \n📝 Пожалуйста, напишите своё имя для начала. 🌟",
        cancellationToken: cancellationToken);
      return;
    }

    if (!(quizService?.GetNextQuestion(chatId)?.Text.Contains("Что такое класс") ?? true)) { //Added null check
      await botClient.SendTextMessageAsync(
        chatId: chatId,
        text: $"✨ Спасибо, {messageText}! 🌈\n🚀 Начинаем увлекательный тест! 💫\n🎯 Удачи! 🍀",
        cancellationToken: cancellationToken);
    }

    await SendNextQuestion(botClient, chatId, cancellationToken);
  }

  private static async Task SendNextQuestion(ITelegramBotClient botClient, long chatId, CancellationToken cancellationToken) {
    var nextQuestion = quizService?.GetNextQuestion(chatId);

    if (nextQuestion != null) {
      var keyboard = new InlineKeyboardMarkup(
        nextQuestion.GetAnswerButtons()
        .Select(x => new[] { InlineKeyboardButton.WithCallbackData(text: WrapButtonText(x.Value), callbackData: x.Key) })
      );

      await botClient.SendTextMessageAsync(
        chatId: chatId,
        text: nextQuestion.FormatQuestion(),
        replyMarkup: keyboard,
        cancellationToken: cancellationToken);
    } else {
      await botClient.SendTextMessageAsync(
        chatId: chatId,
        text: "🎉 Поздравляем! Тест завершен! 🏆\n⭐️ Вы молодец! ⭐️\n🔄 Отправьте /start для начала нового теста! 🌟",
        cancellationToken: cancellationToken);
    }
  }

  static Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken) {
    Console.WriteLine($"Ошибка при получении обновлений: {exception.Message}");
    return Task.CompletedTask;
  }
}