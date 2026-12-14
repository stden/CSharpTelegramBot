using Xunit;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration; // Add this using statement
using main;

public class QuizServiceTests
{
    private readonly QuizService _quizService;

    public QuizServiceTests()
    {
        var testQuestions = new List<Question> {
            new Question(
                "What is OOP?",
                new[] { "A) Wrong answer", "B) Correct answer", "C) Wrong answer", "D) Wrong answer" },
                "B"
            )
        };
        _quizService = new QuizService("test_credentials", "test_spreadsheet_id", testQuestions);
    }

    [Fact]
    public void GetNextQuestion_FirstQuestion_ReturnsFirstQuestion()
    {
        // Подготовка
        long userId = 1;

        // Действие
        var question = _quizService.GetNextQuestion(userId);

        // Проверка
        Assert.NotNull(question);
        Assert.Equal("What is OOP?", question.Text);
    }

    [Fact]
    public void CheckAnswer_CorrectAnswer_ReturnsTrue()
    {
        // Подготовка
        long userId = 1;
        _quizService.GetNextQuestion(userId); // Загружаем первый вопрос

        // Действие
        var result = _quizService.CheckAnswer(userId, "B");

        // Проверка
        Assert.True(result.isCorrect);
    }

    [Fact]
    public void CheckAnswer_IncorrectAnswer_ReturnsFalse()
    {
        // Подготовка
        long userId = 1;
        _quizService.GetNextQuestion(userId); // Загружаем первый вопрос

        // Действие
        var result = _quizService.CheckAnswer(userId, "A");

        // Проверка
        Assert.False(result.isCorrect);
    }
}
