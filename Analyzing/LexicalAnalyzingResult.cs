namespace LexicalAnalyzer.Analyzing
{
    public class LexicalAnalyzingResult
    {
        private TokenInfo[] _tokens;

        public LexicalAnalyzingResult(IEnumerable<TokenInfo> tokens)
        {
            _tokens = tokens.ToArray();
            IsSuccessful = true;
        }

        public LexicalAnalyzingResult(IEnumerable<TokenInfo> tokens, int errorPosition)
        {
            _tokens = tokens.ToArray();
            IsSuccessful = false;
            ErrorPosition = errorPosition;
        }

        public IEnumerable<TokenInfo> Tokens => _tokens;

        public bool IsSuccessful { get; private set; }

        public int ErrorPosition { get; private set; }
    }
}
