# Практическая работа № 10. Вариант 6

**Тема:** Обработчик текстовых файлов  
**Паттерны:** Factory Method + Builder  
**Технология:** C#, WPF, .NET 9

Проект: `pract10` (открывается в Visual Studio через `pract10.sln`).

## Что умеет приложение

- открывает текстовый файл и показывает его содержимое;
- позволяет выбрать одно или несколько преобразований:
  - перевод в верхний регистр;
  - перевод в нижний регистр;
  - удаление лишних пробелов;
- позволяет настроить порядок выполнения преобразований кнопками «Вверх» и «Вниз»;
- показывает предпросмотр обработанного текста;
- сохраняет результат в новый текстовый файл.

## Где реализованы паттерны

### Factory Method

- `pract10/Patterns/TextTransformCreator.cs` — абстрактный создатель с фабричным методом `CreateTransform()`.
- `pract10/Patterns/UpperCaseTransformCreator.cs`, `LowerCaseTransformCreator.cs`, `RemoveExtraSpacesTransformCreator.cs` — конкретные создатели.
- `pract10/Patterns/ITextTransform.cs` и классы `UpperCaseTransform`, `LowerCaseTransform`, `RemoveExtraSpacesTransform` — продукты.

В `pract10/MainWindow.xaml.cs` список доступных операций создаётся через вызов `creator.CreateTransform()` у каждого конкретного создателя.

### Builder

- `pract10/Patterns/TextProcessingPipelineBuilder.cs` — строитель последовательности операций.
- `pract10/Patterns/TextProcessingPipeline.cs` — готовый объект, который применяет операции по порядку.

В `pract10/MainWindow.xaml.cs` метод `UpdatePreview()` добавляет выбранные пользователем операции в строитель через `AddOperation(...)`, затем вызывает `Build()` и применяет полученную последовательность к исходному тексту.

## Запуск

Открыть `pract10.sln` в Visual Studio и нажать F5 или выполнить в папке решения:

```bash
dotnet run --project pract10/pract10.csproj
```

Для проверки можно открыть файл `sample.txt` из папки решения.
