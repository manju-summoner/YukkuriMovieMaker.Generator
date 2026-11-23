using CsvHelper;
using System.Collections.Generic;
using System.IO;

#pragma warning disable RS1036
namespace YukkuriMovieMaker.Generator
{
    class TranslateRecord
    {
        /// <summary>
        /// 翻訳CSV（1行目はヘッダー）を読む。列が足りない行の残りの言語は null にする。
        /// 引用符の誤りは黙って読み進めず、ビルドエラーにする。
        /// </summary>
        public static List<TranslateRecord> ReadRecords(TextReader textReader)
        {
            var options = new CsvReaderOptions
            {
                Separator = ',',
                HasHeader = true,
                SkipEmptyLines = true,
                TrimWhitespace = true,
                //除くのは半角スペースだけにし、翻訳の前後のタブは残す
                WhitespaceCharacters = " ",
                MalformedData = CsvMalformedDataHandling.Throw,
                DetectSeparatorHint = false,
            };
            using var reader = CsvReader.Create(textReader, options, leaveOpen: true);
            var records = new List<TranslateRecord>();
            while (reader.Read())
            {
                string? field(int index) => index < reader.FieldCount ? reader.GetString(index) : null;
                records.Add(new TranslateRecord
                {
                    Key = field(0),
                    Comment = field(1),
                    Japanese = field(2),
                    English = field(3),
                    SimplifiedChinese = field(4),
                    TraditionalChinese = field(5),
                    Korean = field(6),
                    Spanish = field(7),
                    Arabic = field(8),
                    BahasaIndonesia = field(9),
                    Unknown = field(10),
                });
            }
            return records;
        }

        const string jajp = "ja-jp";
        const string enus = "en-us";
        const string zhcn = "zh-cn";
        const string zhtw = "zh-tw";
        const string kokr = "ko-kr";
        const string eses = "es-es";
        const string arsa = "ar-sa";
        const string idid = "id-id";
        public static string[] LangCodes = [jajp, enus, zhcn, zhtw, kokr, eses, arsa, idid];

        public string? Key { get; set; }

        public string? Comment { get; set; }

        public string? Japanese { get; set; }

        public string? English { get; set; }

        public string? SimplifiedChinese { get; set; }

        public string? TraditionalChinese { get; set; }

        public string? Korean { get; set; }

        public string? Spanish { get; set; }

        public string? Arabic { get; set; }

        public string? BahasaIndonesia { get; set; }

        public string? Unknown { get; set; }

        public string? GetValue(string langCode)
        {
            return langCode switch
            {
                jajp => Japanese,
                enus => English,
                zhcn => SimplifiedChinese,
                zhtw => TraditionalChinese,
                kokr => Korean,
                eses => Spanish,
                arsa => Arabic,
                idid => BahasaIndonesia,
                _ => Unknown
            };
        }
    }
}
