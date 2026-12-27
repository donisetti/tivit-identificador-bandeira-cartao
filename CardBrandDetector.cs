namespace CardBrandDetectorApp;

public enum CardBrand
{
    Unknown,
    Visa,
    MasterCard,
    AmericanExpress,
    DinersClub,
    Discover,
    JCB,
    Hipercard,
    Elo
}

public static class CardBrandDetector
{
    private static readonly string[] EloPrefixes =
    [
        "401178", "401179", "431274", "438935", "451416", "457393", "457631",
        "457632", "504175", "627780", "636297", "636368"
    ];

    private static readonly (int Min, int Max)[] EloRanges =
    [
        (506699, 506778),
        (509000, 509999),
        (650031, 650033),
        (650035, 650051),
        (650405, 650439),
        (650485, 650538),
        (650541, 650598),
        (650700, 650718),
        (650720, 650727),
        (650901, 650978),
        (651652, 651679),
        (655000, 655019)
    ];

    public static CardBrand Detect(string? cardNumber)
    {
        if (!TryNormalize(cardNumber, out var digits))
        {
            return CardBrand.Unknown;
        }

        if (IsElo(digits))
        {
            return CardBrand.Elo;
        }

        if (digits.StartsWith("606282", StringComparison.Ordinal))
        {
            return CardBrand.Hipercard;
        }

        if (digits.StartsWith('4'))
        {
            return CardBrand.Visa;
        }

        if (MatchesRange(digits, 2, 51, 55) ||
            MatchesRange(digits, 4, 2221, 2720))
        {
            return CardBrand.MasterCard;
        }

        if (digits.StartsWith("34", StringComparison.Ordinal) ||
            digits.StartsWith("37", StringComparison.Ordinal))
        {
            return CardBrand.AmericanExpress;
        }

        if (MatchesRange(digits, 3, 300, 305) ||
            digits.StartsWith("3095", StringComparison.Ordinal) ||
            digits.StartsWith("36", StringComparison.Ordinal) ||
            MatchesRange(digits, 2, 38, 39))
        {
            return CardBrand.DinersClub;
        }

        if (digits.StartsWith("6011", StringComparison.Ordinal) ||
            MatchesRange(digits, 6, 622126, 622925) ||
            MatchesRange(digits, 3, 644, 649) ||
            digits.StartsWith("65", StringComparison.Ordinal))
        {
            return CardBrand.Discover;
        }

        if (MatchesRange(digits, 4, 3528, 3589))
        {
            return CardBrand.JCB;
        }

        return CardBrand.Unknown;
    }

    private static bool IsElo(string digits)
    {
        if (EloPrefixes.Any(digits.StartsWith))
        {
            return true;
        }

        return MatchesAnyRange(digits, 6, EloRanges);
    }

    private static bool MatchesAnyRange(
        string digits,
        int prefixLength,
        IEnumerable<(int Min, int Max)> ranges)
    {
        return int.TryParse(digits.AsSpan(0, prefixLength), out var prefix) &&
               ranges.Any(range => prefix >= range.Min && prefix <= range.Max);
    }

    private static bool MatchesRange(string digits, int prefixLength, int min, int max)
    {
        return digits.Length >= prefixLength &&
               int.TryParse(digits.AsSpan(0, prefixLength), out var prefix) &&
               prefix >= min &&
               prefix <= max;
    }

    private static bool TryNormalize(string? cardNumber, out string digits)
    {
        digits = string.Empty;
        if (cardNumber is null)
        {
            return false;
        }

        var normalized = new System.Text.StringBuilder(cardNumber.Length);
        foreach (var character in cardNumber)
        {
            if (character is >= '0' and <= '9')
            {
                normalized.Append(character);
            }
            else if (!char.IsWhiteSpace(character) && character != '-')
            {
                return false;
            }
        }

        if (normalized.Length is < 12 or > 19)
        {
            return false;
        }

        digits = normalized.ToString();
        return true;
    }
}
