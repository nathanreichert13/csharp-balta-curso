# Curso C# Balta

Repositório dedicado aos estudos de C# e Programação Orientada a Objetos, contendo projetos desenvolvidos durante o curso do Balta e exercícios criados para reforçar o aprendizado através da prática.

## Objetivo

O objetivo deste repositório é consolidar conhecimentos em C# e .NET, aplicando conceitos fundamentais de Programação Orientada a Objetos através da implementação de projetos e exercícios práticos.

## Tecnologias Utilizadas

* C#
* .NET
* Programação Orientada a Objetos (POO)
* LINQ

---

# Projeto 1 - MeuApp

Projeto desenvolvido durante os estudos de Programação Orientada a Objetos, simulando uma plataforma educacional com cursos, carreiras, artigos, alunos e assinaturas.

## Conceitos Aplicados

* Classes e Objetos
* Encapsulamento
* Herança
* Composição
* Agregação
* Polimorfismo
* Listas (`List<T>`)
* Propriedades e Construtores
* Organização de Código por Contextos
* Modelagem de Domínio

## Estrutura do Projeto

```text
MeuApp
│
├── ContentContext
│   ├── Article.cs
│   ├── Course.cs
│   ├── Career.cs
│   ├── CareerItem.cs
│   ├── Lecture.cs
│   └── Module.cs
│
├── SubscriptionContext
│   ├── Student.cs
│   ├── Subscription.cs
│   ├── Plan.cs
│   └── PaypalSubscription.cs
│
├── SharedContext
│   └── BaseEntity.cs
│
└── Program.cs
```

## Funcionalidades

* Cadastro de artigos
* Cadastro de cursos
* Criação de trilhas de carreira
* Associação de cursos a uma carreira
* Gerenciamento de alunos
* Criação de assinaturas
* Simulação de uma plataforma educacional

---

# Projeto 2 - Exercícios

Conjunto de exercícios desenvolvidos de forma independente com o objetivo de praticar os conceitos estudados durante o curso e aprofundar o conhecimento em C#.

## Exercício: Sistema Bancário

Aplicação de console que simula operações básicas de um sistema bancário utilizando conceitos de orientação a objetos.

### Conceitos Aplicados

* Classes e Objetos
* Encapsulamento
* Composição
* Enumerações (`enum`)
* Coleções (`List<T>`)
* Relacionamentos entre entidades
* Manipulação de dados com LINQ
* Organização em Contextos e Namespaces

### Funcionalidades

* Cadastro de clientes
* Cadastro de múltiplas contas por cliente
* Contas Corrente e Poupança
* Depósitos
* Saques
* Histórico de transações
* Consulta de saldo
* Listagem de clientes e contas
* Filtragem de contas por tipo utilizando LINQ

### Objetivo do Exercício

Este projeto foi desenvolvido integralmente por iniciativa própria para reforçar os conceitos estudados, explorando modelagem de domínio, relacionamentos entre objetos e implementação de regras de negócio em C#.

---

## Estrutura do Repositório

```text
Curso CSharp Balta
│
├── MeuApp
│   ├── ContentContext
│   ├── SubscriptionContext
│   ├── SharedContext
│   └── Program.cs
│
├── Exercicios
│   ├── ContextContent
│   ├── Enums
│   └── Program.cs
│
└── README.md
```

## Como Executar

Clone o repositório:

```bash
git clone https://github.com/seu-usuario/curso-csharp-balta.git
```

Acesse a pasta do projeto desejado:

```bash
cd MeuApp
```

ou

```bash
cd Exercicios
```

Execute a aplicação:

```bash
dotnet run
```

## Aprendizados

Durante o desenvolvimento deste repositório foram praticados conceitos importantes de desenvolvimento com C# e .NET, incluindo:

* Programação Orientada a Objetos
* Herança e Polimorfismo
* Encapsulamento
* Composição e Agregação
* Modelagem de Domínio
* Coleções e LINQ
* Organização de Projetos
* Estruturação de Aplicações Console
* Boas práticas de desenvolvimento

Além dos projetos do curso, exercícios adicionais foram criados de forma independente para aprofundar o entendimento dos conceitos e adquirir maior familiaridade com a linguagem.

## Autor

Desenvolvido por Nathan Reichert durante os estudos de C# e .NET.
# csharp-balta-curso
