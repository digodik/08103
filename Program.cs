using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace DZ_08_03
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("1.-------------------------------------------");
            string? text1 = "  Duck, sdgeef  CC+ cc+ !\n  QINeW?  ?\tworld!   world";

            var words1 = text1
                .NormalizeSpaces()
                .Words()
                .Distinct()
                .OrderBy(w => w);

            Console.WriteLine("Слова:");
            foreach (var w in words1) Console.WriteLine(" " + w);


            Console.WriteLine("2.-------------------------------------------");
            string? text2 = "  Duck, sdgeef  CC+ cc+ !\n  QINeW?  ?\tworld!   world";
            int max1 = 5;

            var words2 = text2
                .NormalizeSpaces()
                .Words()
                .Distinct()
                .OrderBy(w => w);

            Console.WriteLine($"Слова з великої літери та обмеженням в {max1} символів при виводі:");
            foreach (var w in words2) Console.WriteLine(" " + w.Capitalize().Truncate(max1));


            Console.WriteLine("3.-------------------------------------------");
            string? text3 = "worldest  Duckman, sdgeef  CC+++!\n  QINeW?  ?\tworldest!  cC+++  ";

            var words3 = text3
                .NormalizeSpaces()
                .Words()
                .GroupBy(w => w)
                .ToDictionary(g => g.Key, g => g.Count());

            Console.WriteLine("Частотний словник:");
            foreach (var w in words3)
                Console.WriteLine(" " + $"{w.Key.Capitalize().Truncate(3)}...: {w.Value}");


            Console.WriteLine("4.-------------------------------------------");
            string? text4 = "worldest  Duckman, sdgeef 2414  Css !\n  QINeW?  ?\tworldest!  cSS    ?2414! ";

            var words4 = text4
                .NormalizeSpaces()
                .Words()
                .GroupBy(w => w)
                .ToDictionary(g => g.Key, g => g.Count());

            Console.WriteLine("Перетворення рядка на число:");
            foreach (var w in words4)
                if (w.Key.SafeParseInt() is int)
                    Console.WriteLine(" " + $"{w.Key.SafeParseInt()}: {w.Value}\n");
                else
                    Console.WriteLine(" " + $"{w.Key.Capitalize().Truncate(3)}...: {w.Value}\n");

        }

    }

    static class StringExtensions
    {
        public static string OrEmpty(this string? s) => s ?? string.Empty;

        public static string NormalizeSpaces(this string? s) =>
            string.Join(' ', s.OrEmpty().Split(' ', StringSplitOptions.RemoveEmptyEntries));

        public static IEnumerable<string> Words(this string? s) =>
            s.OrEmpty()
             .Split(new[] { ' ', ',', '!', '?', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries)
             .Select(w => w.ToLowerInvariant());

        public static string Truncate(this string? s, int max)
        {
            s = s.OrEmpty();
            if (s.Length <= max)
            {
                return s;
            }
            else
            {
                return s.Substring(0, max);
            }
        }

        public static string Capitalize(this string? s)
        {
            if (string.IsNullOrEmpty(s))
            {
                s = s.OrEmpty();
                return s;
            }
            else
            {
                return char.ToUpper(s[0]) + s.Substring(1);
            }
            
        }

        public static int? SafeParseInt(this string? s)
        {
            s = s.OrEmpty();

            try
            {
                return int.Parse(s);
            }
            catch (FormatException)
            {
                Console.WriteLine($"Не вдалося перетворити '{s.Capitalize()}' на число");
                return null;
            }
        }



    }

}

