# 📡 Monitoramento de Latência de Servidores

Aplicação desktop desenvolvida em **C# com WPF** para analisar tempos de resposta de um servidor. O usuário informa valores de latência em milissegundos, um por linha, e o sistema calcula automaticamente estatísticas importantes sobre os dados.

O projeto foi desenvolvido na disciplina de **Programação Visual Básica** e utiliza **.NET 10 para Windows**.

## 🚀 Funcionalidades

- Entrada de múltiplos valores de latência
- Contagem da quantidade de medições
- Identificação do menor tempo de resposta
- Identificação do maior tempo de resposta
- Cálculo da média aritmética
- Cálculo da variância amostral
- Cálculo do desvio padrão amostral
- Exibição dos resultados com duas casas decimais

## 🛠️ Tecnologias

- **C#**
- **WPF (Windows Presentation Foundation)**
- **XAML**
- **.NET 10**
- **Visual Studio**

## ▶️ Como executar

1. Clone o repositório:

```bash
git clone https://github.com/VitorHens/monitoramento-latencia-servidores.git
```

2. Abra [ProjetoPVB02.slnx](ProjetoPVB02.slnx) no Visual Studio com o SDK .NET 10 para Windows.
3. Execute a aplicação.
4. Digite ou cole os valores de latência na caixa de texto, utilizando um valor por linha.
5. Clique no botão de cálculo para visualizar as estatísticas.

## 🧪 Exemplo de entrada

```text
10
20
30
40
50
```

Para essas cinco medições, o mínimo é 10 ms, o máximo é 50 ms e a média é 30 ms. A variância amostral é 250 ms² e o desvio padrão amostral é aproximadamente 15,81 ms.

O [cálculo em C#](ProjetoPVB02/MainWindow.xaml.cs) atualiza a média e a soma dos desvios em uma passagem pelos dados. A variância usa o divisor `n − 1`, por isso são necessárias pelo menos duas medições. Linhas vazias são ignoradas.

## 🧠 Conceitos praticados

- Estruturas de repetição
- Conversão e manipulação de valores numéricos
- Cálculos estatísticos
- Manipulação de componentes WPF
- Eventos de interface gráfica
- Formatação de valores numéricos

## 📐 Fluxograma

<img width="569" height="3042" alt="Fluxograma do projeto" src="https://github.com/user-attachments/assets/58719b23-3156-4d72-bd7c-886b494a5269" />

---

Desenvolvido por **Vitor Hens**.
