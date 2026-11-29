# Algoritmos em Grafos - Atividade Prática 03

Este repositório contém o desenvolvimento da **Atividade Prática 03** da disciplina de **Algoritmos em Grafos** (Sistemas de Informação - PUC Minas). O projeto consiste em uma aplicação em C# voltada para a resolução do problema de **Alocação de Horários de Avaliações** utilizando **Coloração de Grafos**.

---

## 1. Introdução e Modelagem do Problema *(Parte 1 - Ana Luiza)*

<!-- ANA: Adicionar aqui a introdução do problema e a modelagem utilizando grafos (vértices = disciplinas, arestas = conflitos, cores = horários) -->




---

## 2. Recursos Implementados

### Representação do Grafo *(Parte 1 - Ana Luiza)*
<!-- ANA: Descrever aqui a estrutura utilizada (Matriz ou Lista de Adjacência) e o cadastro das disciplinas e conflitos -->




### Coloração e Alocação de Horários *(Parte 2 - Pedro Martins)*
* **Algoritmo Guloso de Coloração Sequencial (Implementado):** Percorre as disciplinas cadastradas de forma sequencial. Para cada disciplina analisada, consulta os vértices adjacentes (disciplinas que possuem alunos em comum) e atribui a menor cor (`0, 1, 2...`) que ainda não esteja sendo utilizada por nenhum vizinho, garantindo ausência de conflitos diretos.
* **Contabilização e Tabela de Horários (Implementado):** Contabiliza a quantidade total de cores distintas utilizadas na solução e realiza o mapeamento direto de cada cor para um dia e horário disponível, exibindo uma tabela consolidada com a grade de provas no console.

### Testes e Verificação de Conflitos *(Parte 3 - Geovanna Miranda)*
<!-- GEOVANNA: Descrever aqui os cenários de teste criados e a lógica de validação dos conflitos na alocação -->




---

## 3. Execução do Projeto

### Pré-requisitos
* SDK do **.NET** (versão 6.0 ou superior) instalado no sistema operacional.

### Passo a Passo
1. Abra o terminal na pasta raiz onde o projeto está localizado.
2. Execute o comando de compilação e inicialização:
   ```bash
   dotnet run
   ```

---

## 4. Resultados dos Testes *(Parte 3 - Geovanna Miranda)*

<!-- GEOVANNA: Adicionar aqui os dois cenários testados, quantidade de vértices/arestas, horários utilizados e prints da execução -->




---

## 5. Análise dos Resultados e Limitações *(Parte 3 - Geovanna Miranda)*

<!-- GEOVANNA: Adicionar aqui a análise das soluções encontradas e a discussão sobre o algoritmo guloso não garantir o número cromático mínimo -->




---

## 6. Conclusão *(Parte 3 - Geovanna Miranda)*

<!-- GEOVANNA: Adicionar aqui a conclusão final do trabalho -->