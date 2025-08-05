namespace Crud
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using MySql.Data.MySqlClient;

    namespace Atividade_Segunda
    {
        using System;
        using MySql.Data.MySqlClient;

        class Program
        {
            static string conexao = "Server=127.0.0.1;Port=3306;Database=Gerenciamento_Estoque;Uid=root;Pwd=;";

            static void Main()
            {
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== Menu Principal ===");
                    Console.WriteLine("1. Registrar vendas");
                    Console.WriteLine("2. Mostrar totais de venda");
                    Console.WriteLine("3. Adicionar produto");
                    Console.WriteLine("4. Atualizar produto");
                    Console.WriteLine("5. Remover produto");
                    Console.WriteLine("6. Buscar produto (nome ou categoria)");
                    Console.WriteLine("0. Sair");
                    Console.Write("Escolha uma opção: ");
                    string opcao = Console.ReadLine();

                    switch (opcao)
                    {
                        case "1":
                            RegistrarVendas();
                            break;
                        case "2":
                            MostrarTotais();
                            break;
                        case "3":
                            AdicionarProduto();
                            break;
                        case "4":
                            AtualizarProduto();
                            break;
                        case "5":
                            RemoverProduto();
                            break;
                        case "6":
                            BuscarProduto();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Opção inválida.");
                            break;
                    }

                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }
            }

            static void RegistrarVendas()
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"\nVendedor {i + 1}:");

                    Console.Write("Digite o ID do produto vendido: ");
                    int produtoId = int.Parse(Console.ReadLine());

                    Console.Write("Digite a quantidade de peças vendidas: ");
                    int quantidade = int.Parse(Console.ReadLine());

                    Console.Write("Digite o preço da peça: ");
                    double preco = double.Parse(Console.ReadLine());

                    InserirVenda(i + 1, produtoId, quantidade, preco);
                    Console.WriteLine("Venda registrada com sucesso!");
                }
            }

            static void InserirVenda(int vendedor, int produtoId, int quantidade, double preco)
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();
                    string query = "INSERT INTO VENDAS (vendedor, produto_id, quantidade, preco) VALUES (@vendedor, @produtoId, @quantidade, @preco)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@vendedor", vendedor);
                        cmd.Parameters.AddWithValue("@produtoId", produtoId);
                        cmd.Parameters.AddWithValue("@quantidade", quantidade);
                        cmd.Parameters.AddWithValue("@preco", preco);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            static void MostrarTotais()
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();

                    string totalQuery = "SELECT SUM(quantidade) FROM VENDAS";
                    MySqlCommand totalCmd = new MySqlCommand(totalQuery, conn);
                    object totalResult = totalCmd.ExecuteScalar();
                    int totalPecasVendidas = Convert.ToInt32(totalResult);

                    Console.WriteLine("Total de peças vendidas: " + totalPecasVendidas);
                    Console.WriteLine("\nResumo por Vendedor e Produto:");

                    string query = @"
                SELECT 
                    VENDEDOR.nome AS vendedor,
                    PRODUTO.nome AS produto,
                    SUM(VENDAS.quantidade) AS total_pecas,
                    SUM(VENDAS.quantidade * VENDAS.preco) AS total_venda
                FROM VENDAS
                INNER JOIN VENDEDOR ON VENDAS.vendedor = VENDEDOR.id
                INNER JOIN PRODUTO ON VENDAS.produto_id = PRODUTO.id
                GROUP BY VENDEDOR.nome, PRODUTO.nome";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string vendedor = reader.GetString("vendedor");
                            string produto = reader.GetString("produto");
                            int totalPecas = reader.GetInt32("total_pecas");
                            double totalVenda = reader.GetDouble("total_venda");

                            Console.WriteLine($"Vendedor: {vendedor} | Produto: {produto} | Peças: {totalPecas} | Total R$: {totalVenda:F2}");
                        }
                    }
                }
            }

            static void AdicionarProduto()
            {
                Console.Write("Nome do produto: ");
                string nome = Console.ReadLine();

                Console.Write("Quantidade: ");
                int quantidade = int.Parse(Console.ReadLine());

                Console.Write("Preço: ");
                double preco = double.Parse(Console.ReadLine());

                Console.Write("Categoria: ");
                string categoria = Console.ReadLine();

                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();
                    string query = "INSERT INTO PRODUTO (nome, quantidade, preco, categoria) VALUES (@nome, @quantidade, @preco, @categoria)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", nome);
                        cmd.Parameters.AddWithValue("@quantidade", quantidade);
                        cmd.Parameters.AddWithValue("@preco", preco);
                        cmd.Parameters.AddWithValue("@categoria", categoria);
                        cmd.ExecuteNonQuery();
                    }
                }

                Console.WriteLine("Produto adicionado com sucesso!");
            }

            static void AtualizarProduto()
            {
                Console.Write("ID do produto a atualizar: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Novo nome: ");
                string nome = Console.ReadLine();

                Console.Write("Nova quantidade: ");
                int quantidade = int.Parse(Console.ReadLine());

                Console.Write("Novo preço: ");
                double preco = double.Parse(Console.ReadLine());

                Console.Write("Nova categoria: ");
                string categoria = Console.ReadLine();

                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();
                    string query = "UPDATE PRODUTO SET nome=@nome, quantidade=@quantidade, preco=@preco, categoria=@categoria WHERE id=@id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@nome", nome);
                        cmd.Parameters.AddWithValue("@quantidade", quantidade);
                        cmd.Parameters.AddWithValue("@preco", preco);
                        cmd.Parameters.AddWithValue("@categoria", categoria);
                        cmd.ExecuteNonQuery();
                    }
                }

                Console.WriteLine("Produto atualizado com sucesso!");
            }

            static void RemoverProduto()
            {
                Console.Write("ID do produto a remover: ");
                int id = int.Parse(Console.ReadLine());

                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();
                    string query = "DELETE FROM PRODUTO WHERE id=@id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                Console.WriteLine("Produto removido com sucesso!");
            }

            static void BuscarProduto()
            {
                Console.Write("Digite o nome do produto para buscar: ");
                string valor = Console.ReadLine();

                string query = "SELECT * FROM PRODUTO WHERE nome LIKE @valor";

                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@valor", "%" + valor + "%");
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            Console.WriteLine("\nProdutos encontrados:");
                            while (reader.Read())
                            {
                                Console.WriteLine("ID: " + reader["id"] +
                                                  ", Nome: " + reader["nome"] +
                                                  ", Quantidade: " + reader["quantidade"] +
                                                  ", Preço: R$" + reader["preco"] +
                                                  ", Categoria: " + reader["categoria"]);
                            }
                        }
                    }
                }
            }
        }
    }
}
