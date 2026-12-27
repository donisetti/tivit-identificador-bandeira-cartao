# Identificador de bandeira de cartão

Aplicação de console simples em C#/.NET que identifica a bandeira pelo prefixo (IIN/BIN) do número informado. A regra fica isolada na classe `CardBrandDetector`, que pode ser chamada sem executar o console.

As bandeiras reconhecidas são Visa, MasterCard, American Express, Diners Club, Discover, JCB, Hipercard e Elo.

## Requisitos

- .NET 8 SDK ou superior

## Executar

Na pasta do projeto:

```sh
dotnet run
```

Digite um número quando solicitado. O programa informa a bandeira e não exibe novamente o número digitado.

Também é possível passar o número como argumento:

```sh
dotnet run -- 4111111111111111
```

## Exemplos fictícios

Os números abaixo são exemplos sintéticos/de teste exclusivamente para demonstrar a identificação. Não os use para realizar pagamentos:

| Bandeira | Número de teste fictício | Resultado |
| --- | --- | --- |
| Visa | `4111111111111111` | Visa |
| MasterCard | `5555555555554444` | MasterCard |
| American Express | `378282246310005` | American Express |
| Diners Club | `30569309025904` | Diners Club |
| Discover | `6011111111111117` | Discover |
| JCB | `3530111333300000` | JCB |
| Hipercard | `6062820000000000` | Hipercard |
| Elo | `5066990000000000` | Elo |

Por exemplo, para testar a bandeira Visa:

```sh
dotnet run -- 4111111111111111
```

Saída esperada:

```text
Identificador de bandeira de cartão
Bandeira: Visa
```

A classe também aceita espaços ou hífens como separadores, por exemplo `4111 1111 1111 1111`. Caracteres diferentes de dígitos, espaços ou hífens, e entradas com menos de 12 ou mais de 19 dígitos são consideradas não identificadas.

## Uso da classe

`CardBrandDetector.Detect` recebe uma string e retorna um valor `CardBrand`. O resultado é `CardBrand.Unknown` se a entrada for inválida ou se o prefixo não corresponder a uma das bandeiras suportadas.

```csharp
using CardBrandDetectorApp;

var brand = CardBrandDetector.Detect("4111111111111111");
Console.WriteLine(brand); // Visa
```

## Escopo e limitações

- A identificação é feita pelos prefixos conhecidos, incluindo as faixas de prefixos Elo implementadas no detector. Tabelas IIN/BIN podem mudar; portanto, este exemplo não substitui uma fonte atualizada de faixas oficiais.
- O programa **não** valida o dígito de verificação Luhn, a validade, a titularidade ou se a conta existe. Um resultado de bandeira não significa que o cartão seja válido.
- É um exemplo educativo de identificação local, não um sistema de pagamento. Não use números reais e não envie dados de cartão para logs, serviços ou terceiros.
