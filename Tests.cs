
using Xunit;
using System.Collections.Generic;

public class QuizServiceTests {
  private readonly QuizService _quizService;
  private const string TEST_API_KEY = "test_api_key";
  private const string TEST_SPREADSHEET_ID = "test_spreadsheet_id";

  public QuizServiceTests() {
    // Создаем тестовый сервис с предопределенными вопросами
    _quizService = new QuizService(TEST_API_KEY, TEST_SPREADSHEET_ID, new List<Question> {
      new Question(
        "What is OOP?",
      new[] { "A) Programming", "B) Object Oriented Programming", "C) Online Programming" },
      "B"
      )
    });
  }

  [Fact]
  public void GetNextQuestion_FirstQuestion_ReturnsFirstQuestion() {
    // Подготовка
    long userId = 1;

    // Действие
    var question = _quizService.GetNextQuestion(userId);

    // Проверка
    Assert.NotNull(question);
    Assert.Equal("What is OOP?", question.Text);
  }

  [Fact]
  public void CheckAnswer_CorrectAnswer_ReturnsTrue() {
    // Подготовка
    long userId = 1;
    _quizService.GetNextQuestion(userId); // Загружаем первый вопрос

    // Действие
    var result = _quizService.CheckAnswer(userId, "B");

    // Проверка
    Assert.True(result.isCorrect);
  }

  [Fact]
  public void CheckAnswer_IncorrectAnswer_ReturnsFalse() {
    // Подготовка
    long userId = 1;
    _quizService.GetNextQuestion(userId); // Загружаем первый вопрос

    // Действие
    var result = _quizService.CheckAnswer(userId, "A");

    // Проверка
    Assert.False(result.isCorrect);
  }
}
