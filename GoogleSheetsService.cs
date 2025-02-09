using System;
using Microsoft.Extensions.Configuration;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using Google.Apis.Services;
using System.Collections.Generic;
using System.Linq;

public class GoogleSheetsService {
    private readonly SheetsService _sheetsService;
    private readonly string _spreadsheetId;
    private readonly string _progressSpreadsheetId;
    private readonly string _range = "A2:E"; // Начинаем со второй строки, пропуская заголовки

    public GoogleSheetsService(string credentials, string spreadsheetId, string progressSpreadsheetId) {
        var credential = Google.Apis.Auth.OAuth2.GoogleCredential
                         .FromJson(credentials)
                         .CreateScoped(SheetsService.Scope.Spreadsheets);

        _sheetsService = new SheetsService(new BaseClientService.Initializer {
            HttpClientInitializer = credential,
            ApplicationName = "Quiz Bot"
        });
        _spreadsheetId = spreadsheetId;
        _progressSpreadsheetId = progressSpreadsheetId;
    }

    public GoogleSheetsService(string credentials, string spreadsheetId) 
        : this(credentials, spreadsheetId, spreadsheetId) { }


    public GoogleSheetsService(IConfiguration configuration) {
        _spreadsheetId = configuration.GetSection("GoogleSheets:SpreadsheetId").Value ??
            throw new InvalidOperationException("SpreadsheetId not found in configuration");
        _progressSpreadsheetId = configuration.GetSection("GoogleSheets:ProgressSpreadsheetId").Value ??
            throw new InvalidOperationException("ProgressSpreadsheetId not found in configuration");

        var credential = Google.Apis.Auth.OAuth2.GoogleCredential
                         .FromJson(configuration.GetSection("GoogleSheets:Credentials").Value)
                         .CreateScoped(SheetsService.Scope.Spreadsheets);

        _sheetsService = new SheetsService(new BaseClientService.Initializer {
            HttpClientInitializer = credential,
            ApplicationName = "Quiz Bot"
        });
    }

    public void SaveUserProgress(long userId, string name, int correctAnswers, int incorrectAnswers) {
        var range = "A:D";
        var valueRange = new ValueRange();
        var objectList = new List<object>() { userId, name, correctAnswers, incorrectAnswers };
        valueRange.Values = new List<IList<object>> { objectList };

        var appendRequest = _sheetsService.Spreadsheets.Values.Append(valueRange, _progressSpreadsheetId, range);
        appendRequest.ValueInputOption = SpreadsheetsResource.ValuesResource.AppendRequest.ValueInputOptionEnum.USERENTERED;
        appendRequest.Execute();
    }


    public List<Question> GetQuestions() {
        var request = _sheetsService.Spreadsheets.Values.Get(_spreadsheetId, _range);
        var response = request.Execute();
        var values = response.Values;

        if (values == null || !values.Any()) {
            Console.WriteLine("Не удалось загрузить данные из Google Sheets");
            return new List<Question>();
        }

        Console.WriteLine($"Загружено {values.Count} строк из таблицы");
        Console.WriteLine("\nВопросы и ответы:");
        Console.WriteLine("----------------");

        var questions = new List<Question>();
        foreach (var row in values) {
            if (row.Count >= 2) { // Текст вопроса + варианты ответа до самого правого столбца
                // Определяем правильный ответ по форматированию ячейки
                var correctAnswer = "A";
                var formatRequest = _sheetsService.Spreadsheets.Get(_spreadsheetId);
                formatRequest.Ranges = new[] { $"A{values.IndexOf(row) + 2}:E{values.IndexOf(row) + 2}" };
                formatRequest.Fields = "sheets(data(rowData(values(userEnteredFormat(textFormat(bold))))))";

                var formatResponse = formatRequest.Execute();
                var sheet = formatResponse.Sheets[0];

                if (sheet.Data != null && sheet.Data.Count > 0 &&
                    sheet.Data[0].RowData != null && sheet.Data[0].RowData.Count > 0) {
                    var rowData = sheet.Data[0].RowData[0];
                    if (rowData.Values != null) {
                        for (int i = 1; i < rowData.Values.Count; i++) {
                            if (rowData.Values[i]?.UserEnteredFormat?.TextFormat?.Bold == true) {
                                correctAnswer = ((char)('A' + i - 1)).ToString();
                            }
                        }
                    }
                }

                var options = new string[row.Count - 1];
                for (int i = 1; i < row.Count; i++) {
                    options[i - 1] = $"{(char)('A' + i - 1)}) {row[i]}";
                }

                var question = new Question(
                    row[0]?.ToString() ?? "Unknown question",
                    options,
                    correctAnswer
                );

                Console.WriteLine($"\nВопрос: {question.Text}");
                foreach (var option in options) {
                    Console.WriteLine(option);
                }
                Console.WriteLine($"Правильный ответ: {correctAnswer}");
                Console.WriteLine("----------------");

                questions.Add(question);
            }
        }

        return questions;
    }
}