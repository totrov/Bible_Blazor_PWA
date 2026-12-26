namespace Bible_Blazer_PWA.DataBase.DTO
{
    public class ReaderFileDto
    {
        // Must stay null for new records, otherwise autoIncrement does not assign a key.
        public int? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int NumberInUnit { get; set; }
        public bool IsManual { get; set; }
    }
}
