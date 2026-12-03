using System;
using System.Collections.Generic;

class Program
{
    // =========================================================================
    // VARIÁVEIS E ESTRUTURAS GLOBAIS COMPARTILHADAS PELO GRUPO
    // =========================================================================
    static string[] nomesDisciplinas;
    static int[,] matrizAdjacencia;
    static int[] coresAtribuidas;

    // Horários disponíveis associados a cada "cor" (índice 0, 1, 2...)
    static readonly string[] horariosDisponiveis = new string[]
    {
        "Segunda-feira - 19:00",
        "Segunda-feira - 20:50",
        "Terça-feira   - 19:00",
        "Terça-feira   - 20:50",
        "Quarta-feira  - 19:00",
        "Quarta-feira  - 20:50",
        "Quinta-feira  - 19:00",
        "Quinta-feira  - 20:50"
    };


    // =========================================================================
    // PARTE 1 - REPRESENTAÇÃO E MODELAGEM DO GRAFO (ANA LUIZA)
    // =========================================================================


    static void CadastrarGrafo()
    {
        Console.Clear();

        Console.WriteLine("           CADASTRO DE DISCIPLINAS               ");

        int quantidade;

        // O grafo deve possuir pelo menos 8 disciplinas
        do
        {
            Console.Write("Quantidade de disciplinas (mínimo 8): ");

            if (!int.TryParse(Console.ReadLine(), out quantidade) || quantidade < 8)
            {
                Console.WriteLine("Informe uma quantidade válida!");
                quantidade = 0;
            }

        } while (quantidade < 8);

        nomesDisciplinas = new string[quantidade];
        matrizAdjacencia = new int[quantidade, quantidade];

        // Invalida uma possível coloração anterior
        coresAtribuidas = null;

        // Cadastro dos vértices
        for (int i = 0; i < quantidade; i++)
        {
            string nome;
            bool nomeValido;

            do
            {
                Console.Write($"Nome da disciplina V{i}: ");
                nome = (Console.ReadLine() ?? "").Trim();

                nomeValido = !string.IsNullOrWhiteSpace(nome);

                // Verifica se a disciplina já foi cadastrada
                for (int j = 0; j < i; j++)
                {
                    if (string.Equals(nomesDisciplinas[j], nome,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        nomeValido = false;
                    }
                }

                if (!nomeValido)
                {
                    Console.WriteLine("Nome inválido ou disciplina já cadastrada!");
                }

            } while (!nomeValido);

            nomesDisciplinas[i] = nome;
        }

        // Cadastro das arestas
        Console.WriteLine("\n=================================================");
        Console.WriteLine("             CADASTRO DE CONFLITOS               ");
        Console.WriteLine("=================================================");
        Console.WriteLine("Informe se as disciplinas possuem alunos em comum.");
        Console.WriteLine("1 - Sim | 0 - Não\n");

        for (int i = 0; i < quantidade; i++)
        {
            for (int j = i + 1; j < quantidade; j++)
            {
                int conflito;

                do
                {
                    Console.Write($"Existe conflito entre {nomesDisciplinas[i]} e {nomesDisciplinas[j]}? ");

                    if (!int.TryParse(Console.ReadLine(), out conflito))
                    {
                        conflito = -1;
                    }

                    if (conflito != 0 && conflito != 1)
                    {
                        Console.WriteLine("Digite apenas 0 ou 1.");
                    }

                } while (conflito != 0 && conflito != 1);

                // Grafo não direcionado: matriz simétrica
                matrizAdjacencia[i, j] = conflito;
                matrizAdjacencia[j, i] = conflito;
            }
        }

        Console.WriteLine("\nGrafo cadastrado com sucesso!");
        Console.WriteLine("Pressione ENTER para retornar ao menu...");
        Console.ReadLine();
        Console.Clear();
    }

    static void ExibirGrafo()
    {
        Console.Clear();

        // Verifica se existe um grafo cadastrado
        if (nomesDisciplinas == null || matrizAdjacencia == null)
        {
            Console.WriteLine("Nenhum grafo foi cadastrado!");
            Console.WriteLine("Pressione ENTER para retornar ao menu...");
            Console.ReadLine();
            Console.Clear();
            return;
        }

        int quantidade = nomesDisciplinas.Length;
        int totalArestas = 0;

        Console.WriteLine("=================================================");
        Console.WriteLine("             DISCIPLINAS CADASTRADAS             ");
        Console.WriteLine("=================================================");

        for (int i = 0; i < quantidade; i++)
        {
            Console.WriteLine($"[V{i}] - {nomesDisciplinas[i]}");
        }

        // Exibição da matriz de adjacência
        Console.WriteLine("\n=================================================");
        Console.WriteLine("               MATRIZ DE ADJACÊNCIA              ");
        Console.WriteLine("=================================================");

        Console.Write("     ");

        for (int i = 0; i < quantidade; i++)
        {
            Console.Write($"V{i,-3}");
        }

        Console.WriteLine();

        for (int i = 0; i < quantidade; i++)
        {
            Console.Write($"V{i,-4}");

            for (int j = 0; j < quantidade; j++)
            {
                Console.Write($"{matrizAdjacencia[i, j],-4}");

                // Conta cada aresta apenas uma vez
                if (i < j && matrizAdjacencia[i, j] == 1)
                {
                    totalArestas++;
                }
            }

            Console.WriteLine();
        }

        // Exibição dos conflitos de cada disciplina
        Console.WriteLine("\n=================================================");
        Console.WriteLine("             CONFLITOS POR DISCIPLINA            ");
        Console.WriteLine("=================================================");

        for (int i = 0; i < quantidade; i++)
        {
            List<string> conflitos = new List<string>();

            for (int j = 0; j < quantidade; j++)
            {
                if (matrizAdjacencia[i, j] == 1)
                {
                    conflitos.Add(nomesDisciplinas[j]);
                }
            }

            if (conflitos.Count == 0)
            {
                Console.WriteLine($"{nomesDisciplinas[i]} -> Sem conflitos");
            }
            else
            {
                Console.WriteLine($"{nomesDisciplinas[i]} -> {string.Join(", ", conflitos)}");
            }
        }

        Console.WriteLine("\n-------------------------------------------------");
        Console.WriteLine($"Quantidade de vértices: {quantidade}");
        Console.WriteLine($"Quantidade de arestas: {totalArestas}");
        Console.WriteLine("-------------------------------------------------");

        Console.WriteLine("\nPressione ENTER para retornar ao menu...");
        Console.ReadLine();
        Console.Clear();
    }



    // =========================================================================
    // PARTE 2 - COLORAÇÃO GULOSA E ALOCAÇÃO DE HORÁRIOS (PEDRO MARTINS)
    // =========================================================================

    static void ExecutarColoracaoGulosa()
    {
        Console.Clear();

        if (nomesDisciplinas == null || matrizAdjacencia == null)
        {
            Console.WriteLine("O grafo ainda não foi configurado! Cadastre ou carregue um cenário primeiro.");
            Console.WriteLine("Pressione ENTER para voltar...");
            Console.ReadKey();
            Console.Clear();
            return;
        }

        int totalDisciplinas = nomesDisciplinas.Length;
        coresAtribuidas = new int[totalDisciplinas];
        bool[] coresIndisponiveis = new bool[totalDisciplinas];

        for (int i = 0; i < totalDisciplinas; i++)
        {
            coresAtribuidas[i] = -1;
        }

        // Atribui a primeira cor para o vértice inicial
        coresAtribuidas[0] = 0;

        // Percorre as demais disciplinas aplicando a escolha gulosa
        for (int u = 1; u < totalDisciplinas; u++)
        {
            Array.Clear(coresIndisponiveis, 0, coresIndisponiveis.Length);

            for (int v = 0; v < totalDisciplinas; v++)
            {
                if (matrizAdjacencia[u, v] == 1 && coresAtribuidas[v] != -1)
                {
                    coresIndisponiveis[coresAtribuidas[v]] = true;
                }
            }

            // Busca a menor cor livre que não está nos vizinhos
            int corEscolhida = 0;
            while (corEscolhida < totalDisciplinas && coresIndisponiveis[corEscolhida])
            {
                corEscolhida++;
            }

            coresAtribuidas[u] = corEscolhida;
        }

        ExibirResultadoColoracaoEHorarios();

        Console.WriteLine("\nPressione ENTER para retornar ao menu...");
        Console.ReadKey();
        Console.Clear();
    }

    static void ExibirResultadoColoracaoEHorarios()
    {
        int totalDisciplinas = nomesDisciplinas.Length;
        int maiorCor = 0;

        Console.WriteLine("=====================================================================");
        Console.WriteLine("          RESULTADO DA COLORAÇÃO GULOSA (DISCIPLINA -> COR)          ");
        Console.WriteLine("=====================================================================");

        for (int i = 0; i < totalDisciplinas; i++)
        {
            Console.WriteLine($"  [V{i}] {nomesDisciplinas[i],-30} -> Cor {coresAtribuidas[i]}");
            if (coresAtribuidas[i] > maiorCor)
            {
                maiorCor = coresAtribuidas[i];
            }
        }

        int totalCoresUtilizadas = maiorCor + 1;

        Console.WriteLine("---------------------------------------------------------------------");
        Console.WriteLine($"[+] QUANTIDADE TOTAL DE CORES (HORÁRIOS) UTILIZADAS: {totalCoresUtilizadas}");
        Console.WriteLine("=====================================================================\n");

        Console.WriteLine("=====================================================================");
        Console.WriteLine("               TABELA FINAL DE ALOCAÇÃO DE HORÁRIOS                  ");
        Console.WriteLine("=====================================================================");
        Console.WriteLine($"{"Cor",-6} | {"Horário da Avaliação",-24} | {"Disciplinas Alocadas"}");
        Console.WriteLine("---------------------------------------------------------------------");

        for (int cor = 0; cor < totalCoresUtilizadas; cor++)
        {
            string horario = cor < horariosDisponiveis.Length
                ? horariosDisponiveis[cor]
                : $"Horário Extra {cor + 1}";

            List<string> disciplinasNoHorario = new List<string>();

            for (int i = 0; i < totalDisciplinas; i++)
            {
                if (coresAtribuidas[i] == cor)
                {
                    disciplinasNoHorario.Add(nomesDisciplinas[i]);
                }
            }

            Console.WriteLine($"Cor {cor,-2} | {horario,-24} | {string.Join(", ", disciplinasNoHorario)}");
        }

        Console.WriteLine("=====================================================================");
    }


    // =========================================================================
    // PARTE 3 - TESTES E ANÁLISE DOS RESULTADOS (GEOVANNA MIRANDA)
    // =========================================================================

    // Registra um conflito nas duas posições da matriz (grafo não direcionado)
    static void AdicionarConflito(int a, int b)
    {
        matrizAdjacencia[a, b] = 1;
        matrizAdjacencia[b, a] = 1;
    }

    // Cenário 1: 8 disciplinas com conflitos variados
    static void CarregarCenario1()
    {
        Console.Clear();

        nomesDisciplinas = new string[]
        {
            "Algoritmos",        // V0
            "Banco de Dados",    // V1
            "Eng. de Software",  // V2
            "Redes",             // V3
            "Sist. Operacionais",// V4
            "Grafos",            // V5
            "Calculo",           // V6
            "Ingles"             // V7
        };

        matrizAdjacencia = new int[nomesDisciplinas.Length, nomesDisciplinas.Length];
        coresAtribuidas = null;

        AdicionarConflito(0, 1);
        AdicionarConflito(0, 2);
        AdicionarConflito(1, 2);
        AdicionarConflito(1, 3);
        AdicionarConflito(2, 4);
        AdicionarConflito(3, 4);
        AdicionarConflito(3, 5);
        AdicionarConflito(4, 6);
        AdicionarConflito(5, 6);
        AdicionarConflito(5, 7);
        AdicionarConflito(6, 7);
        AdicionarConflito(0, 5);

        Console.WriteLine("Cenário de Teste 1 carregado (8 disciplinas e 12 conflitos).");
        Console.WriteLine("Use a opção 2 para ver o grafo e a opção 3 para executar a coloração.");
        Console.WriteLine("Pressione ENTER para retornar ao menu...");
        Console.ReadLine();
        Console.Clear();
    }

    // Cenário 2: 10 disciplinas divididas em dois grupos (A e B).
    // Cada disciplina do grupo A tem conflito com todas do grupo B,
    // exceto com a sua "par" (A1 não conflita com B1, A2 com B2...).
    // A ordem de cadastro intercala os grupos, o que prejudica o guloso.
    static void CarregarCenario2()
    {
        Console.Clear();

        nomesDisciplinas = new string[]
        {
            "Fisica A1",     // V0
            "Quimica B1",    // V1
            "Fisica A2",     // V2
            "Quimica B2",    // V3
            "Fisica A3",     // V4
            "Quimica B3",    // V5
            "Fisica A4",     // V6
            "Quimica B4",    // V7
            "Fisica A5",     // V8
            "Quimica B5"     // V9
        };

        matrizAdjacencia = new int[nomesDisciplinas.Length, nomesDisciplinas.Length];
        coresAtribuidas = null;

        // Grupo A = índices pares, Grupo B = índices ímpares
        for (int a = 0; a < nomesDisciplinas.Length; a += 2)
        {
            for (int b = 1; b < nomesDisciplinas.Length; b += 2)
            {
                if (b != a + 1)
                {
                    AdicionarConflito(a, b);
                }
            }
        }

        Console.WriteLine("Cenário de Teste 2 carregado (10 disciplinas e 20 conflitos).");
        Console.WriteLine("Use a opção 2 para ver o grafo e a opção 3 para executar a coloração.");
        Console.WriteLine("Pressione ENTER para retornar ao menu...");
        Console.ReadLine();
        Console.Clear();
    }

    // Confere se alguma aresta liga duas disciplinas com a mesma cor
    static void VerificarConflitos()
    {
        Console.Clear();

        if (nomesDisciplinas == null || matrizAdjacencia == null)
        {
            Console.WriteLine("Nenhum grafo foi cadastrado!");
        }
        else if (coresAtribuidas == null)
        {
            Console.WriteLine("Execute a coloração (opção 3) antes de verificar os conflitos!");
        }
        else
        {
            int quantidade = nomesDisciplinas.Length;
            int arestasVerificadas = 0;
            int conflitosEncontrados = 0;

            Console.WriteLine("=================================================");
            Console.WriteLine("            VERIFICAÇÃO DE CONFLITOS             ");
            Console.WriteLine("=================================================");

            for (int i = 0; i < quantidade; i++)
            {
                // Toda disciplina precisa ter recebido uma cor
                if (coresAtribuidas[i] < 0)
                {
                    Console.WriteLine($"[ERRO] {nomesDisciplinas[i]} ficou sem horário!");
                    conflitosEncontrados++;
                }

                // j começa em i + 1 para olhar cada aresta uma única vez
                for (int j = i + 1; j < quantidade; j++)
                {
                    if (matrizAdjacencia[i, j] == 1)
                    {
                        arestasVerificadas++;

                        if (coresAtribuidas[i] == coresAtribuidas[j])
                        {
                            Console.WriteLine($"[CONFLITO] {nomesDisciplinas[i]} e {nomesDisciplinas[j]} estão no mesmo horário (cor {coresAtribuidas[i]})");
                            conflitosEncontrados++;
                        }
                    }
                }
            }

            Console.WriteLine($"Arestas verificadas: {arestasVerificadas}");

            if (conflitosEncontrados == 0)
            {
                Console.WriteLine("Resultado: nenhum conflito encontrado. A alocação é válida!");
            }
            else
            {
                Console.WriteLine($"Resultado: {conflitosEncontrados} problema(s) encontrado(s). A alocação NÃO é válida!");
            }
        }

        Console.WriteLine("\nPressione ENTER para retornar ao menu...");
        Console.ReadLine();
        Console.Clear();
    }




    // =========================================================================
    // MENU PRINCIPAL (CADA INTEGRANTE ADICIONA SUAS OPÇÕES ABAIXO)
    // =========================================================================
    static void Main()
    {
        int opcaoEscolhida;

        do
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine("   ALOCAÇÃO DE HORÁRIOS DE PROVAS - COLORAÇÃO DE GRAFOS (PUC)    ");
            Console.WriteLine("=================================================================");
            // [ANA] Adicionar opções da Parte 1 aqui (ex: Cadastrar e Exibir Grafo)
            // [ANA] Opções da Parte 1  
            Console.WriteLine("1. Cadastrar Disciplinas e Conflitos");
            Console.WriteLine("2. Exibir Grafo e Matriz de Adjacência");

            // [PEDRO] Opção da Parte 2
            Console.WriteLine("3. Executar Coloração Gulosa e Gerar Tabela de Horários");

            // [GEOVANNA] Opções da Parte 3
            Console.WriteLine("4. Carregar Cenário de Teste 1 (8 disciplinas)");
            Console.WriteLine("5. Carregar Cenário de Teste 2 (10 disciplinas)");
            Console.WriteLine("6. Verificar Conflitos da Coloração");

            Console.WriteLine("0. Sair");
            Console.WriteLine("-----------------------------------------------------------------");
            Console.Write("Digite o número da opção desejada: ");

            if (!int.TryParse(Console.ReadLine(), out opcaoEscolhida))
            {
                opcaoEscolhida = -1;
            }

            switch (opcaoEscolhida)
            {

                // [ANA] Adicionar cases da Parte 1 aqui
                case 1:
                    CadastrarGrafo();
                    break;

                case 2:
                    ExibirGrafo();
                    break;
                // [PEDRO] Case da Parte 2
                case 3:
                    ExecutarColoracaoGulosa();
                    break;
                // [GEOVANNA] Cases da Parte 3
                case 4:
                    CarregarCenario1();
                    break;

                case 5:
                    CarregarCenario2();
                    break;

                case 6:
                    VerificarConflitos();
                    break;

                case 0:
                    Console.WriteLine("\nEncerrando o sistema... Obrigado!");
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Opção inválida! Tente novamente.\n");
                    break;
            }
        } while (opcaoEscolhida != 0);
    }
}
