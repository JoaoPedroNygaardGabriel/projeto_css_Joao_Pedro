using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using projeto_css_Joao_Pedro.Models;
using MySql.Data.MySqlClient;
using System.Security.Cryptography.X509Certificates;

namespace projeto_css_Joao_Pedro.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Cadastrar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Cadastrar(string Modelo, int Ano, string Preco, string Marca)
        {
            if (string.IsNullOrEmpty(Modelo) || (string.IsNullOrEmpty(Marca)))
            {
                ViewData["Message"] = "O nome do usuário e a senha não podem estar vazios";
                return View();
            }
            string connectionString = "Server=localhost;Database=Veiculo;Uid=root;Pwd=123456";
            string query = "INSERT INTO carro (Modelo, Marca, Preco, Ano) VALUES (@Modelo, @Marca, @Preco, @Ano);";
            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Modelo", Modelo);
                command.Parameters.AddWithValue("@Ano", Ano);
                command.Parameters.AddWithValue("@Preco", Preco);
                command.Parameters.AddWithValue("@Marca", Marca);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();
                ViewData["Message"] = linhasAfetadas > 0
                    ? "Carro cadastrado com sucesso!"
                    : "Ocorreu um erro e o carro não foi criado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"Erro de banco de dados: {ex.Message}";
            }
            return View();          
        }
        public IActionResult Editar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Editar(string Modelo, int Ano, string Preco, string Marca, int Id)
        {
            if (string.IsNullOrEmpty(Modelo) || (string.IsNullOrEmpty(Preco)))
            {
                ViewData["Message"] = "O nome de usuário e a senha não podem estar vazios";
                return View();
            }
            string connectionString = "Server=localhost;Database=Veiculo;Uid=root;Pwd=123456;";
            string query = "UPDATE carro SET modelo = @Modelo, ano = @Ano, preco = @Preco, marco = @Marco WHERE id = @Id";
            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Modelo", Modelo);
                command.Parameters.AddWithValue("@Ano", Ano);
                command.Parameters.AddWithValue("@Preco", Preco);
                command.Parameters.AddWithValue("@Marca", Marca);
                command.Parameters.AddWithValue("@Id", Id);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();
                ViewData["Message"] = linhasAfetadas > 0
                    ? "Carro cadastrado com sucesso!"
                    : "Ocorreu um erro e o carro não foi criado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"Erro de banco de dados: {ex.Message}";
            }
            return View();
        }
        public IActionResult Excluir()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Excluir(int Id, string Modelo, string Marca, int Ano, string Preco)
        {
            if (string.IsNullOrEmpty(Modelo) || string.IsNullOrEmpty(Marca))
            {
                ViewData["Message"] = "O nome de usuário e a senha não podem estar vazios";
                return View();
            }
            string connectionString = "Server=localhost;Database=cad_login;Uid=root;Pwd=123456";
            string query = "DELETE FROM login WHERE Id = @Id AND Modelo = @Modelo AND Marca = @Marca AND Preco = @Preco AND Ano = @Ano;";
            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", Id);
                command.Parameters.AddWithValue("@Modelo", Modelo);
                command.Parameters.AddWithValue("@Marca", Marca);
                command.Parameters.AddWithValue("@Preco", Preco);
                command.Parameters.AddWithValue("@Ano", Ano);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();
                ViewData["Message"] = linhasAfetadas > 0
                    ? "Usuário deletado com sucesso!"
                    : "Ocorreu um erro e o usuário não foi deletado🩻.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"Erro de banco de dados: {ex.Message}";
            }
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
