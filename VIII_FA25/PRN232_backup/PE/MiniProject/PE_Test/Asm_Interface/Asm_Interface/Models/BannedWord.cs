namespace Asm_Interface.Models
{
    public class BannedWord
    {
        public string Word { get; set; } = string.Empty;

        public BannedWord() { }

        public BannedWord(string word)
        {
            Word = word;
        }
    }
}
