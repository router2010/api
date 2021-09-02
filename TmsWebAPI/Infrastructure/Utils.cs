using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Verisoft.CommonModules.CommonTypes;

namespace TmsWebAPI.Infrastructure
{
    public class Utils
    {
        public static string ToHexStr(string Mesaj, byte[] inData, int inLen)
        {
            string output = Mesaj;

            if (inData == null)
                return output;

            if (inData.Length < inLen)
                return output;

            for (int i = 0; i < inLen; ++i)
                output = output + String.Format("{0:X02} ", inData[i]);

            return output;
        }

        public static string ToHexStr(byte[] inData, int ofset, int inLen)
        {
            string output = "";

            if (inData == null)
                return output;

            if (inData.Length < ofset + inLen)
                return output;

            for (int i = 0; i < inLen; ++i)
                output = output + String.Format("{0:X02}", inData[ofset + i]);

            return output;
        }

        public static byte[] HexToByteArray(string hexString)
        {
            hexString = hexString.Replace(" ", "");
            int NumberChars = hexString.Length;
            byte[] bytes = new byte[NumberChars / 2];

            for (int i = 0; i < NumberChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
            }

            return bytes;
        }

        public static string HexStringToString(string hexString)
        {
            if (hexString == null || (hexString.Length & 1) == 1)
            {
                throw new ArgumentException();
            }
            var sb = new StringBuilder();
            for (var i = 0; i < hexString.Length; i += 2)
            {
                var hexChar = hexString.Substring(i, 2);
                sb.Append((char)Convert.ToByte(hexChar, 16));
            }

            return sb.ToString();
        }

        public static byte[] HexStringToByteArray(string input, bool asDecimal)
        {
            if (input.Length % 2 != 0)
                throw new ArgumentException("Input string length cannot be odd.");

            if (input.Contains('\0'))
                input = input.Remove(input.IndexOf('\0'), input.Length - input.IndexOf('\0'));

            var list = new List<byte>();
            byte k = 0;

            for (int i = 0; i < input.Length; i += 2)
            {
                if (asDecimal == true)
                    k = (byte)Int16.Parse(input.Substring(i, (input.Length - i) > 1 ? 2 : 1));
                else
                {
                    string s = input.Substring(i, 2);
                    k = (byte)Int16.Parse(s, NumberStyles.AllowHexSpecifier);
                }
                list.Add(k);
            }
            return list.ToArray();
        }

        public static byte[] BufferConcat(byte[] inData1, byte[] inData2)
        {
            List<byte> tmp = new List<byte>();
            tmp.AddRange(inData1);
            tmp.AddRange(inData2);
            return tmp.ToArray();
        }

        public static byte[] PreparePermissionFromString(string[] permissions)
        {
            byte[] permission = { 0x00 };
            if (permissions != null)
            {
                foreach (var item in permissions)
                {
                    var perm = Encode.HexStringToByteArray(item, false)[0]; // Encode classı incelenecek.
                    permission[0] ^= perm;
                }
            }
            return permission;
        }

        public static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
