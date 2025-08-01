using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappBusiness.CloudApi.Database
{
    public interface ITextMessageRepository
    {
        Task CreateAsync(TextMessageEntity textMessage);
        Task<TextMessageEntity> GetByIdAsync(string id);
        Task<List<TextMessageEntity>> GetAllAsync();
        Task UpdateStatusByMessageIdAsync(string messageId, string newStatus);
        Task UpdateMessageIdAsync(string wamId, string messageId);
        Task<bool> ExistsAsync(Expression<Func<TextMessageEntity, bool>> filter);
    }

}
