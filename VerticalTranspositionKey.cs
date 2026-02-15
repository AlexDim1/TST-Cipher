namespace TSTCipher
{
    public class VerticalTranspositionKey
    {
        public string Key { get; set; }
        public int BlockSize
        {
            get => Key.Length;
        }

        public List<int> KeyNumbers { get; set; }

        public VerticalTranspositionKey(string key)
        {
            Key = key;
            KeyNumbers = GetKeyNumbers(key);
        }

        private List<int> GetKeyNumbers(string key)
        {
            List<int> keyNumbers = new List<int>();
            Dictionary<char, int> charIndex = new Dictionary<char, int>();

            List<char> orderedKey = key.OrderBy(x => x).ToList();
            //Console.WriteLine(orderedKey);

            int ctr = 1;
            foreach (char c in orderedKey)
                charIndex.Add(c, ctr++);

            //foreach(var pair in charIndex)
            //    Console.WriteLine($"{pair.Key}: {pair.Value}");

            foreach (char c in key)
                keyNumbers.Add(charIndex[c]);

            //Console.WriteLine(keyNumbers);

            return keyNumbers;
        }
    }
}
