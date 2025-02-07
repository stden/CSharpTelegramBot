using System;
using System.Collections.Generic;
using System.Linq;

public class QuizService {
  private readonly GoogleSheetsService _googleSheetsService;
  private readonly List<Question> questions = new ();
  private readonly Dictionary<long, UserProgress> userProgress = new ();
  private string? _currentUserName;

  public QuizService(string credentials, string spreadsheetId, string progressSpreadsheetId) {
    _googleSheetsService = new GoogleSheetsService(credentials, spreadsheetId, progressSpreadsheetId);
    questions = _googleSheetsService.GetQuestions() ?? new List<Question>();
  }

  // Конструктор для тестирования
  public QuizService(string apiKey, string spreadsheetId, List<Question> testQuestions) {
    questions = testQuestions;
    userProgress = new Dictionary<long, UserProgress>();
    _googleSheetsService = new GoogleSheetsService(apiKey, spreadsheetId);
  }

  public Question GetNextQuestion(long userId) {
    if (!userProgress.ContainsKey(userId)) {
      userProgress[userId] = new UserProgress();
    }

    var progress = userProgress[userId];
    if (progress.CurrentQuestionIndex < 0 || progress.CurrentQuestionIndex >= questions.Count) {
      progress.CurrentQuestionIndex = 0;
      return questions[0];
    }

    return questions[progress.CurrentQuestionIndex];
  }

  public void SetUserName(long userId, string name) {
    if (!userProgress.ContainsKey(userId)) {
      userProgress[userId] = new UserProgress();
    }
    _currentUserName = name;
  }

  public (bool isCorrect, string feedback, bool isFinished) CheckAnswer(long userId, string answer) {
    if (!userProgress.ContainsKey(userId)) {
      userProgress[userId] = new UserProgress();
    }
    var progress = userProgress[userId];
    var currentQuestion = questions[progress.CurrentQuestionIndex];

    bool isCorrect = currentQuestion.CorrectAnswer.Equals(answer, StringComparison.OrdinalIgnoreCase);
    if (isCorrect)
      progress.CorrectAnswers++;
    else
      progress.IncorrectAnswers++;

    progress.CurrentQuestionIndex++;
    bool isFinished = progress.CurrentQuestionIndex >= questions.Count;

    var correctAnswerText = currentQuestion.Options.First(o => o.StartsWith($"{currentQuestion.CorrectAnswer})")).Substring(3);
    string feedback = isCorrect ? "✅ Правильно! 🎯" : $"❌ Неправильно. Правильный ответ: {currentQuestion.CorrectAnswer} - {correctAnswerText}";

    if (isFinished) {
      feedback += $"\n\n🎊 Тест завершен! 🎊\n📈 Правильных ответов: {progress.CorrectAnswers}\n📉 Неправильных ответов: {progress.IncorrectAnswers}";
      _googleSheetsService.SaveUserProgress(userId, _currentUserName ?? "Unknown", progress.CorrectAnswers, progress.IncorrectAnswers);
    }

    return (isCorrect, feedback, isFinished);
  }
}

// Класс для представления вопроса
public class Question {
  public string Text {
    get;
  }
  public string[] Options {
    get;
  }
  public string CorrectAnswer {
    get;
  }

  public Question(string text, string[] options, string correctAnswer) {
    Text = text;
    Options = options;
    CorrectAnswer = correctAnswer;
  }

  public string FormatQuestion() {
    return $"{Text}";
  }

  public Dictionary<string, string> GetAnswerButtons() {
    var buttons = new Dictionary<string, string>();
    var random = new Random();
    var indices = Enumerable.Range(0, Options.Length).ToList();

    // Перемешиваем индексы
    for (int i = indices.Count - 1; i > 0; i--) {
      int j = random.Next(i + 1);
      int temp = indices[i];
      indices[i] = indices[j];
      indices[j] = temp;
    }

    // Создаем кнопки в случайном порядке
    for (int i = 0; i < indices.Count; i++) {
      var originalIndex = indices[i];
      var option = Options[originalIndex];
      var key = ((char)('A' + originalIndex)).ToString(); // Сохраняем оригинальную букву для проверки
      buttons[key] = option.Substring(3);
    }
    return buttons;
  }
}

// Класс для отслеживания прогресса пользователя
public class UserProgress {
  public int CurrentQuestionIndex {
    get;
    set;
  } = 0;
  public int CorrectAnswers {
    get;
    set;
  } = 0;
  public int IncorrectAnswers {
    get;
    set;
  } = 0;
}