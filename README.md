# Aula12 - Exercícios de Classes Estáticas

Este repositório contém exercícios práticos sobre **Classes Estáticas** em C#.

## 📋 Conteúdo

O projeto demonstra três classes estáticas diferentes:

### 1. **Calculadora**
Classe estática para operações matemáticas básicas:
- Soma
- Subtração
- Multiplicação
- Divisão (com tratamento de erro)
- Potência
- Raiz Quadrada

### 2. **ConversorMoeda**
Classe estática para conversão de moedas:
- Real para Dólar, Euro e Libra
- Dólar, Euro e Libra para Real
- Atualização de cotações

### 3. **ConversorTemperatura**
Classe estática para conversão de temperaturas:
- Celsius ↔ Fahrenheit
- Celsius ↔ Kelvin
- Fahrenheit ↔ Kelvin

## 🚀 Como Executar

```bash
cd ExerciciosClasseEstatica
dotnet run
```

## 🔧 Como Compilar

```bash
cd ExerciciosClasseEstatica
dotnet build
```

## 📚 Conceitos de Classes Estáticas

- **Não podem ser instanciadas**: Não se usa `new` para criar objetos
- **Todos os membros devem ser estáticos**: Métodos e propriedades são `static`
- **Úteis para utilitários**: Funções auxiliares e operações comuns
- **Compartilham estado**: As variáveis estáticas são compartilhadas entre todas as chamadas
- **Carregadas uma única vez**: São carregadas na memória uma única vez durante a execução

## 💡 Exemplo de Uso

```csharp
// Não é necessário criar uma instância
double resultado = Calculadora.Somar(10, 5); // 15

// Os métodos são chamados diretamente na classe
double valorEmDolar = ConversorMoeda.RealParaDolar(100); // ~19.23

// Conversão de temperatura
double fahrenheit = ConversorTemperatura.CelsiusParaFahrenheit(25); // 77°F
```

## 🎯 Objetivos de Aprendizagem

Ao completar estes exercícios, você aprenderá:
- Como criar e usar classes estáticas
- Quando usar classes estáticas ao invés de classes normais
- Tratamento de exceções em métodos estáticos
- Organização de código com classes utilitárias
