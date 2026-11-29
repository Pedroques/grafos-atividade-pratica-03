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

            // [PEDRO] Opção da Parte 2
            Console.WriteLine("1. Executar Coloração Gulosa e Gerar Tabela de Horários");

            // [GEOVANNA] Adicionar opções da Parte 3 aqui (ex: Cenários de Teste e Verificação)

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

                // [PEDRO] Case da Parte 2
                case 1:
                    ExecutarColoracaoGulosa();
                    break;

                // [GEOVANNA] Adicionar cases da Parte 3 aqui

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