# Controle de Gastos Residenciais

Sistema desenvolvido como teste técnico utilizando **.NET (C#)** no back-end e **React + TypeScript** no front-end.

<img width="1536" height="1024" alt="ChatGPT Image 10 de jul  de 2026, 06_54_07" src="https://github.com/user-attachments/assets/138ec7a8-9e82-4d5b-b7f4-bfb6294f0c18" />


## Objetivo

O projeto permite o gerenciamento de gastos residenciais por pessoa, atendendo às regras de negócio propostas no desafio.

## Tecnologias Utilizadas

### Back-end

* .NET
* C#
* Entity Framework Core
* SQLite

### Front-end

* React
* TypeScript
* Vite

## Funcionalidades

### Pessoas

* Cadastro de pessoas
* Listagem de pessoas
* Exclusão de pessoas
* Exclusão automática das transações ao remover uma pessoa

### Transações

* Cadastro de receitas e despesas
* Listagem de transações
* Associação da transação a uma pessoa cadastrada
* Validação para impedir o cadastro de receitas para menores de 18 anos

### Totais

* Total de receitas por pessoa
* Total de despesas por pessoa
* Saldo por pessoa
* Total geral de receitas
* Total geral de despesas
* Saldo geral

## Regras de Negócio

* Cada pessoa possui um identificador único.
* Uma transação só pode ser cadastrada para uma pessoa existente.
* Pessoas menores de 18 anos podem cadastrar apenas despesas.
* Ao excluir uma pessoa, todas as suas transações também são excluídas.
* Os dados permanecem armazenados utilizando SQLite.

## Estrutura do Projeto

```text
Controle-de-Gastos
│
├── ControleGastos        # Back-end (.NET)
└── ControleGastosFront   # Front-end (React)
```

## Como Executar

### Back-end

1. Abra a solução no Visual Studio.
2. Execute o projeto da API.
3. A API será disponibilizada em:

```
https://localhost:5001
```

### Front-end

No terminal, execute:

```bash
cd ControleGastosFront
npm install
npm run dev
```

A aplicação será iniciada em:

```
http://localhost:5173
```

## Observações

* O banco de dados utilizado é SQLite.
* O front-end consome a API desenvolvida em .NET através de requisições HTTP.
* O código foi organizado em páginas separadas para facilitar a leitura e a manutenção.

## Autor

**Victor Andrade**
