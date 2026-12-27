namespace GestionEtudiants.Services
{
    public class MessageService : IMessageService
    {
        private readonly Guid _instanceId = Guid.NewGuid();

        public string GetMessageBienvenue()
        {
            return $"Bienvenue dans GestionEtudiants (.NET 8) — Instance Scoped : {_instanceId.ToString()[..8]}";
        }
    }
}
