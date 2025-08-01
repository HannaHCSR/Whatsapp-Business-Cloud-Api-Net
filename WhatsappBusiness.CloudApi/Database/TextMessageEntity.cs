using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace WhatsappBusiness.CloudApi.Database
{

    public class TextMessageEntity
    {
        [BsonId]
        public string Id { get; set; } // ID propio (Mongo)

        // === DATOS BÁSICOS ===
        public string EntryId { get; set; } // El entry[*].id del webhook
        public string WaId { get; set; }    // Número de WhatsApp del contacto

        // === INFO DE MENSAJE ===
        public string WamId { get; set; }      // ID del mensaje de WhatsApp (messages[*].id o statuses[*].id)
        public string PhoneNumber { get; set; } // Número de teléfono asociado (para Incoming o Outgoing)
        public string Text { get; set; }       // Texto del mensaje
        public string Type { get; set; }       // Tipo de mensaje (text, image, etc.)
        public Direction Direction { get; set; } // Dirección del mensaje (entrante o saliente)

        public long Timestamp { get; set; }    // Unix timestamp del webhook

        // === INFO DE ESTADO ===
        public string MessageId { get; set; }  // ID que recibimos en la respuesta al enviar (el que usamos para hacer el match luego en statuses)
        public string Status { get; set; }     // Estado (sent, delivered, read)
        public string ConversationId { get; set; } // statuses[*].conversation.id
    }

    public enum Direction
    {
        Incoming,  // Mensaje recibido
        Outgoing  // Mensaje enviado
    }
}

