using System.Security.Cryptography;

namespace PassphraseCore
{
    public class Passphrase
    {
        public enum Length
        {
            Short = 6,
            Medium = 8,
            Long = 12
        }

        public enum JoinCharacter
        {
            None,
            Dash,
            Underscore
        }

        public static string Generate(Length length, JoinCharacter joinCharacter = JoinCharacter.Dash)
        {
            int numberOfWordsToGenerate = (int)length;
            int numberOfWordsInDatabase = DBContext.GetWordCount();

            List<int> wordIDList = [];

            for (int i = 0; i < numberOfWordsToGenerate; i++)
            {
                wordIDList.Add(RandomNumberGenerator.GetInt32(1, numberOfWordsInDatabase + 1));
            }

            List<string> wordList = DBContext.GetWords(wordIDList);

            string joinChar = "";
            switch (joinCharacter)
            {
                case JoinCharacter.Dash:
                    joinChar = "-";
                    break;
                case JoinCharacter.Underscore:
                    joinChar = "_";
                    break;
            }

            return string.Join(joinChar, wordList);
        }
    }
}
