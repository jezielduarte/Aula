using Newtonsoft.Json;

namespace Aula.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public void Save()
        {
            //Cria lista de usuario vazia
            List<User> users = new List<User>();

            //Lê o arquivo JSON e desserializa para uma lista de usuários
            string file = File.ReadAllText("C:\\Teste\\BancodeDados.json");

            // Desserializa o arquivo JSON para uma lista de usuários
            users = JsonConvert.DeserializeObject<List<User>>(file);

            // Pega o maior id cadastrado e soma + 1
            this.Id = users.Max(x => x.Id) + 1;

            //Adiciona o usuário atual à lista
            users.Add(this);

            //Serializa a lista para JSON
            string jsonData = JsonConvert.SerializeObject(users, Formatting.Indented);

            //Salva a lista
            File.WriteAllText("C:\\Teste\\BancodeDados.json", jsonData);
        }
    }
}
