 
using System.Text.RegularExpressions;
using Lucene.Net.Analysis;
using Lucene.Net.Analysis.Standard;
using Lucene.Net.Analysis.Es;                 
using Lucene.Net.Analysis.TokenAttributes;    
using Lucene.Net.Analysis.Util;               
using Lucene.Net.Util;                        

namespace Domain
{
    public class DeteccionDuplicado
    {
        
        private static readonly CharArraySet StopWordsES = SpanishAnalyzer.DefaultStopSet;
        private static readonly SpanishLightStemmer Stemmer = new SpanishLightStemmer();

        public DeteccionDuplicado() { }

        double T_alert = 0.60; 
        double T_dup   = 0.75; 

        public string NormaliceText(string text)
        {
            text = text?.ToLower() ?? string.Empty;
            text = RemoveAccents(text);
            text = SplitAlphaNumericBoundaries(text);                 
            text = Regex.Replace(text, @"[^a-zA-Z0-9]", " ");         
            text = Regex.Replace(text, @"\s+", " ").Trim();           
            return text;
        }
        
        public string RemoveAccents(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return text
                .Replace("á","a").Replace("é","e").Replace("í","i")
                .Replace("ó","o").Replace("ú","u").Replace("ñ","n")
                .Replace("Á","A").Replace("É","E").Replace("Í","I")
                .Replace("Ó","O").Replace("Ú","U").Replace("Ñ","N");
        }

        private string SplitAlphaNumericBoundaries(string text)
        {
          
            return Regex.Replace(text, @"(?<=\d)(?=[A-Za-z])|(?<=[A-Za-z])(?=\d)", " ");
        }
        
        public List<string> TokenizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            List<string> tokens = new();

            using var reader = new StringReader(text);
            using var tokenizer = new StandardTokenizer(LuceneVersion.LUCENE_48, reader);
            TokenStream tokenStream = tokenizer;

            var termAttr = tokenStream.AddAttribute<ICharTermAttribute>();

            tokenStream.Reset();

            while (tokenStream.IncrementToken())
            {
                string word = termAttr.ToString().ToLowerInvariant();

             
                if (!Regex.IsMatch(word, @"[a-z0-9]")) continue;

           
                if (StopWordsES.Contains(word)) continue;

            
                string stemmed = word;
                if (!char.IsDigit(word[0]))
                {
                    var chars = word.ToCharArray();
                    int newLen = Stemmer.Stem(chars, chars.Length);
                    stemmed = new string(chars, 0, newLen);
                }

                if (char.IsDigit(stemmed[0]) || stemmed.Length > 1)
                    tokens.Add(stemmed);
            }

            tokenStream.End();
            return tokens;
        }

        
        public double JaccardSimilarity(List<string> tokensA , List<string> tokensB)
        {
            if (tokensA.Count == 0 && tokensB.Count == 0) return 0;
            int inter = tokensA.Intersect(tokensB).Count();
            int union = tokensA.Union(tokensB).Count();
            return union == 0 ? 0 : (double)inter / union;
        }

        public int BrandSimilarity(string brandA, string brandB)
        {
            if (string.IsNullOrWhiteSpace(brandA) || string.IsNullOrWhiteSpace(brandB)) return 0;

            var a = NormaliceText(brandA);
            var b = NormaliceText(brandB);

            if (a == b || a.Contains(b) || b.Contains(a)) return 1;

            var aAcr = Acronym(a); 
            var bAcr = Acronym(b); 
            if (a == bAcr || b == aAcr || aAcr == bAcr) return 1;

            return 0;
        }

        private static string Acronym(string s)
        {
            var parts = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return string.Concat(parts.Select(p => p[0]));
        }

        public int ModelSimilarity(string ModelA, string ModelB)
        {
            if (string.IsNullOrWhiteSpace(ModelA) || string.IsNullOrWhiteSpace(ModelB)) return 0;

            var a = NormaliceText(ModelA);
            var b = NormaliceText(ModelB);

            return a == b ? 1 : 0;
        }

        public double ScoreItems(double jaccardTitle, double jaccardDesc, int EqBrand, int EqModel)
            => 0.45 * jaccardTitle + 0.35 * jaccardDesc + 0.10 * EqBrand + 0.10 * EqModel;

        public string Umbrales(double score)
            => score >= T_dup ? "Duplicado sugerido"
             : score >= T_alert ? "Posible duplicado"
             : null;
        
        public (Item, Item, string , double , double, int, int, double ) DeteccionDuplicados(Item item1, Item item2)
        {
            var tokensTitle1 = TokenizeText(NormaliceText(item1.Title));
            var tokensDesc1  = TokenizeText(NormaliceText(item1.Description));
            var tokensTitle2 = TokenizeText(NormaliceText(item2.Title));
            var tokensDesc2  = TokenizeText(NormaliceText(item2.Description));

           
            double jaccardTitle = JaccardSimilarity(tokensTitle1, tokensTitle2);
            double jaccardDesc  = JaccardSimilarity(tokensDesc1,  tokensDesc2);
            int eqBrand = BrandSimilarity(item1.Brand, item2.Brand);
            int eqModel = ModelSimilarity(item1.Model, item2.Model);

            double score = ScoreItems(jaccardTitle, jaccardDesc, eqBrand, eqModel);
            string resultado = Umbrales(score);

            return (item1, item2, resultado, jaccardTitle, jaccardDesc, eqBrand, eqModel, score);
        }
    }
    
}
