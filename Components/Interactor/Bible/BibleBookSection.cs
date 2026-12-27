using Bible_Blazer_PWA.DataBase.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Bible_Blazer_PWA.Components.Interactor.Bible
{
    /// <summary>Books of one part of the Bible with the look of their buttons.</summary>
    public class BibleBookSection
    {
        public string Title { get; private init; }
        public string TextColor { get; private init; }
        public string Background { get; private init; }
        public IReadOnlyList<BibleBookDTO> Books { get; private set; }

        // The color stored with a book is the only mark of its section, and it is the same in all languages.
        private string[] BookColors { get; init; }

        private static BibleBookSection[] CreateSections() => new BibleBookSection[]
        {
            new() { Title = "Пятикнижие", TextColor = "#3C3489", Background = "#EEEDFE", BookColors = new[] { "#ccccff" } },
            new() { Title = "Исторические книги", TextColor = "#712B13", Background = "#FAECE7", BookColors = new[] { "#ffcc99" } },
            new() { Title = "Учительные книги", TextColor = "#085041", Background = "#E1F5EE", BookColors = new[] { "#66ff99" } },
            new() { Title = "Большие пророки", TextColor = "#72243E", Background = "#FBEAF0", BookColors = new[] { "#ff9fb4" } },
            new() { Title = "Малые пророки", TextColor = "#633806", Background = "#FAEEDA", BookColors = new[] { "#ffff99" } },
            new() { Title = "Евангелия и Деяния", TextColor = "#0C447C", Background = "#E6F1FB", BookColors = new[] { "#ff6600", "#00ffff" } },
            new() { Title = "Послания Павла", TextColor = "#0B4A5A", Background = "#E2F3F7", BookColors = new[] { "#ffff00" } },
            new() { Title = "Соборные послания", TextColor = "#27500A", Background = "#EAF3DE", BookColors = new[] { "#00ff00" } },
            new() { Title = "Откровение", TextColor = "#791F1F", Background = "#FCEBEB", BookColors = new[] { "#ff7c80" } },
            // Also takes the books of an unknown color, so that none of them disappears.
            new() { Title = "Другие книги", TextColor = "#444444", Background = "#EFEFEF", BookColors = Array.Empty<string>() }
        };

        public static IReadOnlyList<BibleBookSection> Split(IEnumerable<BibleBookDTO> books)
        {
            var sections = CreateSections();
            var booksBySection = books.ToLookup(book =>
                sections.FirstOrDefault(s => s.BookColors.Contains(book.Color, StringComparer.OrdinalIgnoreCase)) ?? sections[^1]);
            foreach (var section in sections)
                section.Books = booksBySection[section].ToList();
            return sections.Where(s => s.Books.Count > 0).ToList();
        }
    }
}
