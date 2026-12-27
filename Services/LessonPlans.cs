using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Bible_Blazer_PWA.Services
{
    /// <summary>
    /// Lesson plans exported by the LessonHistory tool. They are static files of the application, so they work offline
    /// and are updated only together with it.
    /// </summary>
    public class LessonPlans
    {
        private const string Folder = "Assets/plans/";

        private readonly HttpClient http;
        private readonly Dictionary<int, List<Lesson>> lessons = new();
        private PlansIndex index;

        public LessonPlans(HttpClient http)
        {
            this.http = http;
        }

        public async Task<PlansIndex> GetIndexAsync() =>
            index ??= await http.GetFromJsonAsync<PlansIndex>(Folder + "index.json");

        public async Task<List<Lesson>> GetLessonsAsync(int blockId)
        {
            if (!lessons.TryGetValue(blockId, out var result))
            {
                Block block = (await GetIndexAsync()).Blocks.First(b => b.Id == blockId);
                result = await http.GetFromJsonAsync<List<Lesson>>(Folder + block.File);
                lessons[blockId] = result;
            }
            return result;
        }

        public class PlansIndex
        {
            public DateTime Date { get; set; }
            public List<Block> Blocks { get; set; }
        }

        public class Block
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string File { get; set; }
        }

        public class Lesson
        {
            /// <summary>Permanent: stays the same when the lesson is edited or moved.</summary>
            public int Id { get; set; }
            public int Position { get; set; }
            public string Section { get; set; }
            public string Title { get; set; }
            public string Text { get; set; }

            public string DisplaySection => AddSpaces(Section);
            public string DisplayTitle => AddSpaces(Title);
            public string FullTitle => AddSpaces($"{Section} {Title}".Trim());

            // The titles have no spaces after commas and would not wrap on a phone.
            private static string AddSpaces(string title) =>
                title is null ? null : Regex.Replace(title, ",(?=[а-яА-Яa-zA-Z])", ", ");
        }
    }
}
