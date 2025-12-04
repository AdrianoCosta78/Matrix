# Efeito Matrix em C#

Uma aplicação Windows Forms que recria o famoso efeito de letras caindo do filme Matrix.

## Características

- Colunas de caracteres caindo verticalmente
- Caracteres Katakana japoneses e símbolos (como no filme original)
- Efeito de brilho gradiente (mais brilhante no topo, mais escuro embaixo)
- Velocidade e comprimento variáveis para cada coluna
- Animação suave com double buffering

## Requisitos

- .NET 8.0 SDK ou superior
- Windows (Windows Forms)

## Como executar

1. Certifique-se de ter o .NET SDK instalado
2. Abra um terminal na pasta do projeto
3. Execute:

```bash
dotnet run
```

Ou para compilar e executar:

```bash
dotnet build
dotnet run
```

## Controles

- **ESC** ou **F11**: Sair da aplicação
- A janela abre em modo tela cheia automaticamente

## Personalização

Você pode personalizar o efeito editando `Form1.cs`:

- `chars`: String com os caracteres a serem exibidos
- `timer.Interval`: Velocidade da animação (menor = mais rápido)
- `charWidth/charHeight`: Tamanho da fonte
- Valores de `Speed` e `Length` para ajustar a velocidade e comprimento das colunas

## Estrutura do Projeto

```
MatrixEffect/
├── MatrixEffect.csproj  # Arquivo de projeto
├── Program.cs           # Ponto de entrada da aplicação
├── Form1.cs             # Formulário principal com a lógica do efeito
└── README.md            # Este arquivo
```
