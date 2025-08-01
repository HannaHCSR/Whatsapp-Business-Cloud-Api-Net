using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace WhatsappBusiness.CloudApi.Database
{
    public class TextMessageRepository : ITextMessageRepository
    {
        private readonly ILogger<TextMessageRepository> _logger;
        private readonly IMongoCollection<TextMessageEntity> _collection;

        public TextMessageRepository(ILogger<TextMessageRepository> logger, IMongoDatabase database)
        {
            _logger = logger;
            _collection = database.GetCollection<TextMessageEntity>("TextMessages");
        }

        public async Task CreateAsync(TextMessageEntity textMessage)
        {
            await _collection.InsertOneAsync(textMessage);
        }

        public async Task<TextMessageEntity> GetByIdAsync(string id)
        {
            return await _collection.Find(msg => msg.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<TextMessageEntity>> GetAllAsync()
        {
            return await _collection.Find(msg => true).ToListAsync();
        }

        public async Task UpdateStatusByMessageIdAsync(string messageId, string status)
        {
            // Filtro para encontrar el mensaje basado en el MessageId
            var filter = Builders<TextMessageEntity>.Filter.Eq(x => x.MessageId, messageId);

            // Crear la actualización para el status
            var update = Builders<TextMessageEntity>.Update.Set(x => x.Status, status);

            // Actualizamos el mensaje en la base de datos
            await _collection.UpdateOneAsync(filter, update);
        }

        public async Task UpdateMessageIdAsync(string wamId, string messageId)
        {
            // Filtro para encontrar el mensaje basado en el WamId
            var filter = Builders<TextMessageEntity>.Filter.Eq(x => x.WamId, wamId);

            // Crear la actualización con el nuevo MessageId
            var update = Builders<TextMessageEntity>.Update
                .Set(x => x.MessageId, messageId);    // Solo actualizamos el MessageId

            // Actualizamos el mensaje en la base de datos
            await _collection.UpdateOneAsync(filter, update);
        }

        // Método ExistsAsync para verificar si un EntryId ya existe
        public async Task<bool> ExistsAsync(Expression<Func<TextMessageEntity, bool>> filter)
        {
            var count = await _collection.CountDocumentsAsync(filter);
            return count > 0;  // Si hay al menos un documento que coincida, retorna true
        }
    }
}