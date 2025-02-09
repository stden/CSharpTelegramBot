using Xunit;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration; // Add this using statement

public class QuizServiceTests
{
    private readonly QuizService _quizService;

    public QuizServiceTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json") // Assumes appsettings.json exists with necessary configuration
            .Build();
        var googleSheetsService = new GoogleSheetsService(configuration);
        _quizService = new QuizService(googleSheetsService);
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