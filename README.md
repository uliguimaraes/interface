# Interfaces em C#: Voando com Contratos

> Um experimento de Programação Orientada a Objetos que demonstra como interfaces definem comportamentos compartilhados.

## Visão geral

Este repositório explora o conceito de **interface** em C#. A interface `IVoar` define o contrato `Voar()`, enquanto a classe `Morcego` implementa esse comportamento mesmo sendo um mamífero. O projeto mostra que interfaces permitem representar habilidades sem depender diretamente de uma hierarquia única de herança.[1]

| Arquivo | Papel |
|---|---|
| `IVoar.cs` | Define o contrato para qualquer classe capaz de voar. |
| `Morcego.cs` | Herda de `Mamifero` e implementa `IVoar`. |
| `Aves.cs` | Representa uma classe com comportamento de voo. |
| `Mamifero.cs` | Base conceitual para mamíferos. |
| `Pinguim.cs` | Exemplo de ave que pode ser modelada sem voo. |

## Ideia principal

Nem todo animal que voa pertence à mesma família. Um morcego é mamífero e voa; um pinguim é ave e não voa. Interfaces ajudam a modelar esse tipo de comportamento transversal.

```text
IVoar
 └── Voar()

Morcego : Mamifero, IVoar
```

## Como executar

```bash
git clone https://github.com/uliguimaraes/interface.git
cd interface
dotnet run
```

## Sugestão de evolução

Uma melhoria interessante seria atualizar `Program.cs` para instanciar `Morcego` e chamar o método `Voar()`, tornando a demonstração completa no terminal.

## Referências

[1]: https://learn.microsoft.com/dotnet/csharp/fundamentals/types/interfaces "C# interfaces"
