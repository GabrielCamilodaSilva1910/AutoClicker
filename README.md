# AutoCliquer — Frase Edition

Um auto-clicker simples para Windows, feito em C# com Windows Forms. Ele repete, em intervalos que você define, um clique do mouse, o pressionamento de uma tecla ou a digitação de uma frase.

## Download

Baixe o `AutoClicker.exe` na aba [Releases](https://github.com/GabrielCamilodaSilva1910/AutoClicker/releases/latest). É um arquivo único, sem instalador. Para rodar, basta ter o **.NET 6 Desktop Runtime** instalado (veja abaixo).

## Como usar

1. **Instale o .NET 6 Desktop Runtime (x64)**, se o seu Windows ainda não tiver. Baixe na [página oficial da Microsoft](https://dotnet.microsoft.com/download/dotnet/6.0), na seção *.NET Desktop Runtime*. O .NET 6 já saiu do período de suporte da Microsoft, mas o instalador continua disponível.
2. **Baixe o `AutoClicker.exe`** na aba Releases e abra o arquivo.
3. **Escolha o que repetir:**
   * **Mouse:** clique esquerdo, feito onde o cursor estiver.
   * **Tecla:** escolha a tecla na lista.
   * **Frase:** digite a frase e defina o tempo de cada letra.
4. **Defina o "Tempo de click"** em milissegundos (1000 = 1 segundo).
5. Clique em **Start**. As teclas e a frase são digitadas na janela que estiver ativa, então depois de iniciar clique na janela onde quer que elas apareçam.
6. Clique em **Stop** para parar.

### Aviso do Windows SmartScreen

Ao abrir o programa pela primeira vez, o Windows pode mostrar a tela azul **"O Windows protegeu seu computador"**. Isso acontece porque o executável não tem assinatura digital (o certificado é pago) e ainda é um arquivo pouco conhecido, e não indica que ele seja malicioso.

Para continuar, clique em **Mais informações** e depois em **Executar assim mesmo**.

Se preferir não confiar no executável pronto, todo o código-fonte está neste repositório e você pode compilar o programa você mesmo (veja [Como Compilar](#como-compilar)).

## Funcionalidades

* **Mouse:** clique esquerdo repetido.
* **Tecla:** pressiona repetidamente a tecla escolhida na lista.
* **Frase:** digita uma frase letra por letra e repete.
* **Tempos configuráveis em milissegundos** (1000 = 1 segundo): intervalo entre cada clique/tecla/repetição da frase e intervalo entre cada letra da frase.
* Botões **Start** e **Stop**.

<p align="center">
<img width="458" height="382" alt="image" src="https://github.com/user-attachments/assets/f1c2887f-2afc-4455-a086-440411da6ebd" />
</p>

## Tecnologias Utilizadas

* **Linguagem:** C#
* **Framework:** .NET 6 (`net6.0-windows`) com Windows Forms
* **Dependência:** [InputSimulator](https://www.nuget.org/packages/InputSimulator) 1.0.4 (restaurada automaticamente pelo NuGet)
* **Plataforma:** Windows

## Como Compilar

Você precisa do Visual Studio 2022 ou do SDK do .NET (6 ou superior) instalado.

```bash
dotnet build -c Release
dotnet run -c Release
```

Ou abra o arquivo `AutoClicker.sln` no Visual Studio e execute o projeto.

Para rodar o programa compilado em outro computador, é preciso ter o **.NET 6 Desktop Runtime** instalado.

### Gerar um executável único

```bash
dotnet publish src/AutoClicker.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=none
```

O resultado fica em `src/bin/Release/net6.0-windows/win-x64/publish/`. O `-p:DebugType=none` evita que o caminho da pasta onde você compilou fique gravado no executável.

## Estrutura do Projeto

```text
├── AutoClicker.sln        # Solução do Visual Studio
├── LICENSE                # Licença do projeto
├── README.md              # Documentação do projeto
└── src/
    ├── AutoClicker.csproj     # Projeto (.NET 6, Windows Forms)
    ├── Program.cs             # Ponto de entrada
    ├── Form1.cs               # Lógica da janela (cliques, teclas e frase)
    ├── Form1.Designer.cs      # Layout da janela (gerado pelo designer)
    ├── Form1.resx             # Recursos da janela (inclui o ícone)
    └── Mouse-icone.ico        # Ícone do aplicativo
```

## Aviso

Use com responsabilidade: alguns jogos e sites proíbem automação de cliques e teclas nos termos de uso.

## Licença

Required Notice: Copyright (c) 2026 Gabriel Camilo da Silva (https://github.com/GabrielCamilodaSilva1910/AutoClicker)

Este projeto é distribuído sob a licença **PolyForm Noncommercial 1.0.0** (uso permitido apenas para fins não comerciais). Consulte o arquivo [LICENSE](LICENSE) para os termos completos.
