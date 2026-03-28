using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfoLoja_Manager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] codigos = new int[3];
            string[] nomes = new string[3];
            string[] categorias = new string[3];
            double[] precos = new double[3];
            double[] margens = new double[3];
            int[] estoques = new int[3];

            int contador = 0;

            bool sair = false;
            while (!sair)
            {
                // Tela Principal
                Console.Clear();
                Console.WriteLine("                                           === INFO STORE MANAGER ===         ");
                Console.WriteLine("________________________________________________________________________________________________________________________");
                Console.WriteLine("");//pula linha
                Console.WriteLine("");//pula linha
                Console.WriteLine("");//pula linha
                Console.WriteLine("1. Cadastrar Produtos");
                Console.WriteLine("2. Consultar Produtos");
                Console.WriteLine("3. Listar Todos os Produtos");
                Console.WriteLine("4. Sair");
                Console.WriteLine("________________________________________________________________________________________________________________________");
                Console.Write("Escolha uma Opção: ");
                int opcaoTelaInicial = short.Parse(Console.ReadLine());
                // 1-tela de cadastro de produtos
                if (opcaoTelaInicial == 1)
                {
                    if (contador >= 3)
                    {
                        Console.WriteLine("Limite de produtos atingido!");
                        Console.Read();
                        continue;
                    }
                      
                    Console.WriteLine("Digite código do produto: ");
                    Console.Clear();
                    Console.WriteLine("Você escolheu a opção de cadastrar produtos");
                    Console.WriteLine("Carregando...");//simula o carregamento da tela
                    System.Threading.Thread.Sleep(1000);//simula o carregamento da tela
                    Console.Clear();
                    
                    Console.WriteLine("                                           === CADASTRO DE PRODUTOS ===         ");
                    Console.WriteLine("________________________________________________________________________________________________________________________");
                    Console.WriteLine("");//pula linha
                    Console.WriteLine("");//pula linha
                    Console.WriteLine("Digite código do produto: ");
                    codigos[contador] = int.Parse(Console.ReadLine());

                    Console.Write("Nome: ");
                    nomes[contador] = Console.ReadLine();

                    Console.Write("Categoria: ");
                    categorias[contador] = Console.ReadLine();

                    Console.Write("Preço: ");
                    precos[contador] = double.Parse(Console.ReadLine());

                    Console.Write("Margem de Lucro (%): ");
                    margens[contador] = double.Parse(Console.ReadLine());

                    Console.Write("Quantidade em Estoque: ");
                    estoques[contador] = int.Parse(Console.ReadLine());

                    double precoFinal = precos[contador] + (precos[contador] * margens[contador] / 100);
                    Console.WriteLine("Preço de venda: " + precoFinal);
                    contador++;
                    Console.WriteLine("Produto cadastrado com sucesso!");
                    Console.WriteLine("Pressione ENTER para voltar...");//fim do code
                    Console.ReadLine();
                   }
                // 2-tela de consulta de produtos
                else if (opcaoTelaInicial == 2)
                {
                    Console.Clear();
                    Console.WriteLine("Você escolheu a opção de consultar produtos");
                    Console.WriteLine("Carregando...");//simula o carregamento da tela
                    System.Threading.Thread.Sleep(1000);//simula o carregamento da tela
                    Console.Clear();
                    Console.WriteLine("                                           === CONSULTA DE PRODUTOS ===         ");
                    Console.WriteLine("");//pula linha
                    Console.WriteLine("");//pula linha
                    Console.Write("Informe o Código do produto: ");
                    int codigoConsulta = int.Parse(Console.ReadLine());
                    Console.WriteLine("");//pula linha
                    bool encontrado = false;
                    for (int i = 0; i < contador; i++)
                    {
                        if (codigos[i] == codigoConsulta)
                        {

                            Console.WriteLine("Produto encontrado!");
                            Console.WriteLine("");//pula linha
                            Console.WriteLine("");//pula linha
                            Console.WriteLine("Nome: " + nomes[i]);
                            Console.WriteLine("Categoria: " + categorias[i]);
                            Console.WriteLine("Preço: " + precos[i]);
                            Console.WriteLine("Margem: " + margens[i]);
                            Console.WriteLine("Estoque: " + estoques[i]);

                            double precoFinal = precos[i] + (precos[i] * margens[i] / 100);
                            Console.WriteLine("Preço de venda: " + precoFinal);
                            encontrado = true;
                            Console.WriteLine("Pressione ENTER para voltar...");
                            Console.ReadLine();
                            if (!encontrado)
                            {
                                Console.WriteLine("Produto não encontrado!");
                                Console.WriteLine("Pressione ENTER para voltar...");
                                Console.ReadLine();
                            }
                        }
                    }
                }
               
                // 3-tela da Listagem dos produtos
                else if (opcaoTelaInicial == 3)
                {
                    Console.Clear();
                    Console.WriteLine("Você escolheu a opção de listar todos os produtos");
                    Console.WriteLine("Carregando...");//simula o carregamento da tela
                    System.Threading.Thread.Sleep(1000);//simula o carregamento da tela
                    Console.Clear();
                    if (contador == 0)//verifica se há produtos cadastrados
                    {
                        Console.WriteLine("Nenhum produto cadastrado!");
                        Console.WriteLine("Pressione ENTER para voltar...");
                        Console.ReadLine();
                        continue;
                    }
                    for (int i = 0; i < contador; i++)
                    {
                        Console.WriteLine("====================================");
                        Console.WriteLine("Produto " + (i + 1));
                        Console.WriteLine("Código: " + codigos[i]);
                        Console.WriteLine("Nome: " + nomes[i]);
                        Console.WriteLine("Categoria: " + categorias[i]);
                        Console.WriteLine("Preço: " + precos[i]);
                        Console.WriteLine("Margem: " + margens[i]);
                        Console.WriteLine("Estoque: " + estoques[i]);
                        double precoFinal = precos[i] + (precos[i] * margens[i] / 100);
                        Console.WriteLine("Preço de venda: " + precoFinal);
                        Console.WriteLine("====================================");
                        Console.WriteLine("Pressione ENTER para Continuar...");
                        Console.ReadLine();
                    }

                    Console.WriteLine("Pressione ENTER para voltar para o Menu...");
                    Console.ReadLine();
                }
                else if (opcaoTelaInicial == 4)//sair do programa
                {
                    Console.WriteLine("Você escolheu a opção de sair do programa");
                    sair = true;
                }
                else
                {
                    Console.WriteLine("Opção inválida, por favor escolha uma opção válida");
                    Console.WriteLine("Pressione ENTER para voltar...");
                    Console.ReadLine();
                }












            }//fim do while
        }
    }
}
