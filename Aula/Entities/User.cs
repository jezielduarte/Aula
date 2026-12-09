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
            List<string> users = new List<string>();

            //Pega o arquivo no caminho especificado
            users = File.ReadAllLines("C:\\Teste\\BancodeDados.txt").ToList();

            //Concatena os dados do usuario
            string data = Id + "|" + Name + "|" + Password + "|" + Email + "|";
            
            //Adiciona os dados na lista
            users.Add(data);

            //Salva a lista
            File.WriteAllLines("C:\\Teste\\BancodeDados.txt", users);
        }
    }
}
