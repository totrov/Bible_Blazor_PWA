namespace Bible_Blazer_PWA.BibleReferenceParse
{
    public class LessonElementToken
    {
        public string Text { get; set; }
        public TokenType Type { get; set; }

        /// <summary>
        /// The source text has no space before many references (such as "text;2Пет.1:20"), and the line would look glued.
        /// </summary>
        public static string GapAfter(LessonElementToken previous)
        {
            string text = previous?.Text;
            return string.IsNullOrEmpty(text) || char.IsWhiteSpace(text[^1]) || "([{«\">".Contains(text[^1]) ? "" : " ";
        }
    }

    public class ListItemToken : LessonElementToken
    {
        public ListItemToken()
        {
            Text = "<br /><span>• </span>";
            Type = TokenType.ListItem;
        }
    }
}
