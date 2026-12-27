namespace CardBrandDetectorApp;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Identificador de bandeira de cartão");
        Console.Write(args.Length > 0
            ? string.Empty
            : "Informe o número do cartão: ");

        var cardNumber = args.Length > 0
            ? string.Join(' ', args)
            : Console.ReadLine();

        var brand = CardBrandDetector.Detect(cardNumber);
        Console.WriteLine(brand switch
        {
            CardBrand.Visa => "Bandeira: Visa",
            CardBrand.MasterCard => "Bandeira: MasterCard",
            CardBrand.AmericanExpress => "Bandeira: American Express",
            CardBrand.DinersClub => "Bandeira: Diners Club",
            CardBrand.Discover => "Bandeira: Discover",
            CardBrand.JCB => "Bandeira: JCB",
            CardBrand.Hipercard => "Bandeira: Hipercard",
            CardBrand.Elo => "Bandeira: Elo",
            _ => "Bandeira não identificada."
        });
    }
}
