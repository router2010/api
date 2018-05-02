using System;
using System.Text.RegularExpressions;

namespace CommonType
{
    public static class Randomize
    {
        private static readonly Random R = new Random();
        private const string BigCharacters = "ABCDEFGHIJKLMNOLPQRSTUVWXYZ";
        private const string SmallCharacters = "abcdefghijklmnopqrstuvwyz";
        private const string SpecialCharacters = "!'^+%&/()=?_/*-<>|#${[]}\\~,.:;@";
        private const string Rakams = "0123456789";
        private static MatchEvaluator _rand;

        public static string GetRandomNumber()
        {
            const string rakamAndBigCharacters = Rakams + BigCharacters;
            _rand = m => rakamAndBigCharacters[R.Next(rakamAndBigCharacters.Length)].ToString();
            return Regex.Replace("XXXXXX-XXX", "X", _rand);
        }
        public static string GetMerchantRandomNumber()
        {
            _rand = m => Rakams[R.Next(Rakams.Length)].ToString();
            return Regex.Replace("XXXXXXXXXXXXX", "X", _rand);
        }
        public static string GetCustomerNo()
        {
            _rand = m => Rakams[R.Next(Rakams.Length)].ToString();
            return Regex.Replace("XXXXXXXX", "X", _rand);
        }
        public static string GetReportNo()
        {
            _rand = m => Rakams[R.Next(Rakams.Length)].ToString();
            return Regex.Replace("XXXXXXXXXX", "X", _rand);
        }
        public static string GetTerminalNo()
        {
            _rand = m => Rakams[R.Next(Rakams.Length)].ToString();
            return Regex.Replace("XXXXXXXX", "X", _rand);
        }
        public static string GetMerchantNo()
        {
            _rand = m => Rakams[R.Next(Rakams.Length)].ToString();
            return Regex.Replace("XXXXXXXXXXXXXXX", "X", _rand);
        }
        public static string GetRandomPageSessionID()
        {
            const string rakamAndBigCharacters = Rakams + BigCharacters;
            _rand = m => rakamAndBigCharacters[R.Next(rakamAndBigCharacters.Length)].ToString();
            return Regex.Replace("XXXXX-XXXX-XXXX-RS", "X", _rand);
        }
    }

}
