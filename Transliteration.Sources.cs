namespace BigLog.Localization.Translate
{
    public static partial class Transliteration
    {
        // A transliteration list—such as the one for Montenegrin, where the correspondence between the Latin and Cyrillic scripts is unambiguous
        // begins with a pair of language identifiers, followed by pairs of corresponding letters (including both uppercase and lowercase versions for simplicity).
        public static readonly List<List<(string, string)>> Transliterator = [[ ("BS", "CC"),
            ("A","А"), ("a","а"), ("B","Б"), ("b","б"), ("C","Ц"), ("c","ц"), ("Č","Ч"), ("č","ч"), ("Ć","Ћ"), ("ć","ћ"), ("D","Д"), ("d","д"),
            ("Đ","Ђ"), ("đ","ђ"), ("Dž","Џ"), ("dž","џ"), ("E","Е"), ("e","е"), ("F","Ф"), ("f","ф"), ("G","Г"), ("g","г"), ("H","Х"), ("h","х"),
            ("I","И"), ("i","и"), ("J","Ј"), ("j","ј"), ("K","К"), ("k","к"), ("L","Л"), ("l","л"), ("Lj","Љ"), ("lj","љ"), ("M","М"), ("m","м"),
            ("N","Н"), ("n","н"), ("Nj","Њ"), ("nj","њ"), ("O","О"), ("o","о"), ("P","П"), ("p","п"), ("R","Р"), ("r","р"), ("S","С"), ("s","с"),
            ("Š","Ш"), ("š","ш"), ("Ś","С́"), ("ś","с́"), ("T","Т"), ("t","т"), ("U","У"), ("u","у"), ("V","В"), ("v","в"), ("Z","З"), ("z","з"),
            ("Ž","Ж"), ("ž","ж"), ("Ź","З́"), ("ź","з́"), ("W","В"), ("w","в") ]];
    }
}
