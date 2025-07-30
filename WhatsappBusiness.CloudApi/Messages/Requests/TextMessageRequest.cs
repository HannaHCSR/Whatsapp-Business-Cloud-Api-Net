using System.Linq;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace WhatsappBusiness.CloudApi.Messages.Requests
{
    public class TextMessageRequest
    {
        [JsonPropertyName("messaging_product")]
        [JsonInclude]
		public string MessagingProduct { get; private set; } = "whatsapp";

        [JsonPropertyName("recipient_type")]
		[JsonInclude]
		public string RecipientType { get; private set; } = "individual";

        [JsonPropertyName("to")]
        public string To
        {
            get => NormalizePhoneNumber(_to);
            set => _to = value;
        }

        private string _to;

        [JsonPropertyName("type")]
		[JsonInclude]
		public string Type { get; private set; } = "text";

        [JsonPropertyName("text")]
        public WhatsAppText Text { get; set; }

        [JsonPropertyName("biz_opaque_callback_data")]
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public string BizOpaqueCallbackData { get; set; }

        public string NormalizePhoneNumber(string rawNumber)
        {
            if (string.IsNullOrWhiteSpace(rawNumber))
                return rawNumber;

            // Quitar todos los caracteres no numéricos (espacios, guiones, paréntesis)
            string digits = new string(rawNumber.Where(char.IsDigit).ToArray());

            // Si el número ya está en formato correcto (empieza con 5411 y tiene 13 dígitos)
            if (digits.StartsWith("5411") && digits.Length == 13)
                return digits;  // No hacer nada si ya está correcto

            // Si empieza con 54911, convertir a "5411" y agregar "15"
            if (digits.StartsWith("54911"))
                return "541115" + digits.Substring(5);  // Eliminar el "9" y agregar el "15" después de "5411"

            // Si empieza con 011 (marcación local Buenos Aires), convertir a "5411" y agregar "15"
            if (digits.StartsWith("011"))
                return "541115" + digits.Substring(3);  // Cambiar "011" por "5411" y agregar el "15"

            // Si empieza con "15" (número celular de Argentina), agregar "5411" al inicio
            if (digits.StartsWith("15") && digits.Length == 10)
                return "5411" + digits.Substring(2);  // Cambiar "15" por "5411" y agregar el número

            // Si empieza con "11" pero le falta el prefijo "54", convertirlo a "5411" y agregar "15"
            if (digits.StartsWith("11") && digits.Length == 10)
                return "541115" + digits.Substring(2);  // Cambiar "11" por "5411" y agregar el "15"

            // Si no encaja en ningún caso, devolverlo tal cual
            return digits;
        }


    }

    public class WhatsAppText
    {
        [JsonPropertyName("preview_url")]
        public bool PreviewUrl { get; set; }

        [JsonPropertyName("body")]
        public string Body { get; set; }
    }
}
