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
* **Cenários de Teste Pré-definidos (Implementado):** Foram criados dois cenários que podem ser carregados direto pelo menu (opções 4 e 5), sem precisar digitar todas as disciplinas e conflitos. Cada cenário preenche o vetor `nomesDisciplinas` e a matriz `matrizAdjacencia` usando o método auxiliar `AdicionarConflito(a, b)`, que marca o valor `1` nas posições `[a, b]` e `[b, a]` da matriz, mantendo o grafo não direcionado.
  * **Cenário 1:** 8 disciplinas e 12 conflitos, simulando uma grade comum de um curso.
  * **Cenário 2:** 10 disciplinas divididas em dois grupos (Física e Química). Cada disciplina de Física tem conflito com todas as de Química, menos com a sua "par" (A1 com B1, A2 com B2...). As disciplinas foram cadastradas intercalando os grupos, para mostrar um caso em que o algoritmo guloso não encontra a melhor solução.
* **Verificação de Conflitos (Implementado):** A opção 6 confere se a coloração gerada é válida. O método `VerificarConflitos()` percorre a parte de cima da matriz de adjacência (`j > i`, para olhar cada aresta só uma vez) e, para cada aresta encontrada, compara a cor das duas disciplinas. Se as duas tiverem a mesma cor, mostra um aviso de conflito. Também verifica se alguma disciplina ficou sem cor (`-1`). No final mostra quantas arestas foram verificadas e se a alocação é válida ou não.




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

Para testar, foi usada a sequência de opções do menu: **4 ou 5** (carregar cenário) → **2** (exibir grafo) → **3** (coloração) → **6** (verificar conflitos).

### Cenário 1 – 8 disciplinas

| V | Disciplina | Conflitos |
|---|---|---|
| V0 | Algoritmos | Banco de Dados, Eng. de Software, Grafos |
| V1 | Banco de Dados | Algoritmos, Eng. de Software, Redes |
| V2 | Eng. de Software | Algoritmos, Banco de Dados, Sist. Operacionais |
| V3 | Redes | Banco de Dados, Sist. Operacionais, Grafos |
| V4 | Sist. Operacionais | Eng. de Software, Redes, Calculo |
| V5 | Grafos | Algoritmos, Redes, Calculo, Ingles |
| V6 | Calculo | Sist. Operacionais, Grafos, Ingles |
| V7 | Ingles | Grafos, Calculo |

* **Vértices:** 8
* **Arestas:** 12
* **Horários (cores) utilizados:** 3

```
Cor    | Horário da Avaliação     | Disciplinas Alocadas
---------------------------------------------------------------------
Cor 0  | Segunda-feira - 19:00    | Algoritmos, Redes, Calculo
Cor 1  | Segunda-feira - 20:50    | Banco de Dados, Sist. Operacionais, Grafos
Cor 2  | Terça-feira   - 19:00    | Eng. de Software, Ingles
```

```
=================================================
            VERIFICAÇÃO DE CONFLITOS
=================================================
Arestas verificadas: 12
Resultado: nenhum conflito encontrado. A alocação é válida!
```

### Cenário 2 – 10 disciplinas

| V | Disciplina | Conflitos |
|---|---|---|
| V0 | Fisica A1 | Quimica B2, B3, B4, B5 |
| V1 | Quimica B1 | Fisica A2, A3, A4, A5 |
| V2 | Fisica A2 | Quimica B1, B3, B4, B5 |
| V3 | Quimica B2 | Fisica A1, A3, A4, A5 |
| V4 | Fisica A3 | Quimica B1, B2, B4, B5 |
| V5 | Quimica B3 | Fisica A1, A2, A4, A5 |
| V6 | Fisica A4 | Quimica B1, B2, B3, B5 |
| V7 | Quimica B4 | Fisica A1, A2, A3, A5 |
| V8 | Fisica A5 | Quimica B1, B2, B3, B4 |
| V9 | Quimica B5 | Fisica A1, A2, A3, A4 |

* **Vértices:** 10
* **Arestas:** 20
* **Horários (cores) utilizados:** 5

```
Cor    | Horário da Avaliação     | Disciplinas Alocadas
---------------------------------------------------------------------
Cor 0  | Segunda-feira - 19:00    | Fisica A1, Quimica B1
Cor 1  | Segunda-feira - 20:50    | Fisica A2, Quimica B2
Cor 2  | Terça-feira   - 19:00    | Fisica A3, Quimica B3
Cor 3  | Terça-feira   - 20:50    | Fisica A4, Quimica B4
Cor 4  | Quarta-feira  - 19:00    | Fisica A5, Quimica B5
```

```
=================================================
            VERIFICAÇÃO DE CONFLITOS
=================================================
Arestas verificadas: 20
Resultado: nenhum conflito encontrado. A alocação é válida!
```




---

## 5. Análise dos Resultados e Limitações *(Parte 3 - Geovanna Miranda)*

Nos dois cenários a verificação não encontrou nenhum conflito, ou seja, nenhuma disciplina ficou no mesmo horário que outra com alunos em comum. Isso mostra que o algoritmo guloso **sempre gera uma solução válida**, porque ele nunca escolhe uma cor que já está sendo usada por um vizinho.

**Cenário 1:** foram usados 3 horários. Esse é o menor número possível, porque Algoritmos, Banco de Dados e Eng. de Software têm conflito entre si (formam um triângulo no grafo). Como as três se ligam umas com as outras, elas precisam de 3 horários diferentes. Então, nesse caso, o guloso encontrou a solução ótima (número cromático = 3).

**Cenário 2:** foram usados 5 horários, mas daria para resolver com apenas **2**: colocando todas as provas de Física em um horário e todas as de Química em outro, já que nenhuma Física tem conflito com outra Física e nenhuma Química tem conflito com outra Química (o grafo é bipartido, então o número cromático é 2). O guloso usou mais horários por causa da **ordem** em que as disciplinas foram cadastradas. Como Fisica A1 e Quimica B1 não têm conflito, as duas ficaram com a cor 0. Depois, Fisica A2 tem conflito com Quimica B1 (cor 0) e precisou da cor 1, e assim por diante. Cada novo par acabou "obrigado" a usar uma cor nova.

**Limitações:**
* O algoritmo guloso **não garante o número cromático mínimo**. Ele escolhe a menor cor livre olhando só para o vértice atual, sem pensar nas escolhas seguintes, e o resultado depende muito da ordem dos vértices.
* Se o número de cores passar dos 8 horários cadastrados no vetor `horariosDisponiveis`, o programa mostra "Horário Extra", pois não há mais dias definidos.
* Encontrar o número cromático exato é um problema difícil (NP-difícil), por isso usar o guloso é uma boa opção prática: é simples e rápido, mesmo não sendo sempre o melhor resultado. Uma melhoria possível seria ordenar as disciplinas pelo grau (as com mais conflitos primeiro) antes de colorir.




---

## 6. Conclusão *(Parte 3 - Geovanna Miranda)*

O trabalho mostrou que a coloração de grafos é uma boa forma de resolver o problema de alocação de horários de provas. Representando as disciplinas como vértices e os conflitos como arestas, a matriz de adjacência permitiu cadastrar e consultar os conflitos de forma simples, e o algoritmo guloso de coloração sequencial conseguiu distribuir as avaliações sem nenhum conflito nos testes feitos.

Os testes também mostraram que o guloso nem sempre usa a menor quantidade de horários: no Cenário 1 ele achou a solução ótima, mas no Cenário 2 usou 5 horários quando 2 seriam suficientes. Assim, o algoritmo é eficiente e fácil de implementar, mas a qualidade do resultado depende da ordem das disciplinas. Mesmo assim, para uma instituição de ensino, ele já resolve o principal objetivo, que é evitar que alunos tenham duas provas no mesmo horário.
