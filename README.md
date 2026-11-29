# Algoritmos em Grafos - Atividade Prática 03

Este repositório contém o desenvolvimento da **Atividade Prática 03** da disciplina de **Algoritmos em Grafos** (Sistemas de Informação - PUC Minas). O projeto consiste em uma aplicação em C# voltada para a resolução do problema de **Alocação de Horários de Avaliações** utilizando **Coloração de Grafos**.

---

## 1. Introdução e Modelagem do Problema *(Parte 1 - Ana Luiza)*


A organização dos horários de avaliações em uma instituição de ensino exige planejamento para evitar que disciplinas com alunos em comum tenham provas marcadas no mesmo horário. Além de evitar esses conflitos, busca-se distribuir as avaliações utilizando a menor quantidade possível de horários.

Para representar esse problema, foi utilizada a teoria dos grafos, por meio de um **grafo não direcionado**, em que:

* **Vértices:** representam as disciplinas cadastradas no sistema.
* **Arestas:** representam os conflitos entre disciplinas que possuem alunos em comum.
* **Cores:** representam os horários disponíveis para a realização das avaliações.

O grafo é não direcionado porque os conflitos entre disciplinas são relações mútuas. Se uma disciplina A possui conflito com uma disciplina B, a disciplina B também possui conflito com a disciplina A.

O objetivo da aplicação é distribuir as avaliações de forma que disciplinas adjacentes recebam cores diferentes, evitando conflitos de horários e buscando reduzir a quantidade de horários utilizados.




---

## 2. Recursos Implementados

### Representação do Grafo *(Parte 1 - Ana Luiza)*

* **Matriz de Adjacência (Implementado):** O grafo é representado por uma matriz bidimensional de inteiros (`int[,]`), em que as linhas e colunas correspondem às disciplinas cadastradas. O valor `1` indica a existência de um conflito entre duas disciplinas, enquanto o valor `0` indica a ausência de conflito. Como o grafo é não direcionado, a matriz é simétrica.

* **Cadastro de Disciplinas (Implementado):** Permite ao usuário definir a quantidade de disciplinas, respeitando o mínimo de oito vértices exigido pela atividade. Os nomes são armazenados em um vetor de strings (`string[]`), com validações para impedir nomes vazios ou duplicados.

* **Cadastro de Conflitos (Implementado):** Permite informar quais pares de disciplinas possuem alunos em comum. Cada conflito é registrado nas duas posições correspondentes da matriz de adjacência, garantindo a representação correta do grafo não direcionado.

* **Exibição do Grafo (Implementado):** Apresenta as disciplinas cadastradas, a matriz de adjacência, os conflitos de cada disciplina e a quantidade total de vértices e arestas.

* **Menu Interativo (Implementado):** Permite cadastrar e visualizar o grafo pelo console, disponibilizando os dados necessários para a execução do algoritmo de coloração gulosa.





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