using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DataAccess.Concrete.EntityFramework;
using Entities.Concrete;

namespace Business.Concrete
{
    public enum ChatState
    {
        None,
        AwaitingName,
        AwaitingPhone,
        AwaitingDetail
    }

    public class ChatMessageHistory
    {
        public string Role { get; set; } = "user"; // "user" or "assistant"
        public string Content { get; set; } = "";
    }

    public class UserSession
    {
        public ChatState CurrentState { get; set; } = ChatState.None;
        public string TemporaryName { get; set; } = "";
        public string TemporaryPhone { get; set; } = "";
        public List<ChatMessageHistory> History { get; set; } = new List<ChatMessageHistory>();
    }

    public class ChatManager
    {
        private static readonly Dictionary<string, UserSession> Sessions = new Dictionary<string, UserSession>();
        private readonly CaglayanTesisatContext _context;
        private readonly string _apiKey;

        public ChatManager(string apiKey = "")
        {
            _context = new CaglayanTesisatContext();
            _apiKey = apiKey;
        }

        public async Task<string> ProcessMessageAsync(string senderId, string userMessage)
        {
            string msg = userMessage.Trim().ToLower();

            if (!Sessions.ContainsKey(senderId))
            {
                Sessions[senderId] = new UserSession();
            }

            var session = Sessions[senderId];

            // ========================================================
            // 🔄 DURUM YÖNETİMİ (STATE MACHINE) - RANDEVU AKIŞI
            // ========================================================
            
            if (session.CurrentState == ChatState.AwaitingName)
            {
                session.TemporaryName = userMessage;
                session.CurrentState = ChatState.AwaitingPhone;
                string replyMsg = $"Memnun oldum {userMessage}. Şimdi size ulaşabilmemiz için lütfen telefon numaranızı yazar mısınız?";
                AddHistory(session, "user", userMessage);
                AddHistory(session, "assistant", replyMsg);
                return replyMsg;
            }

            if (session.CurrentState == ChatState.AwaitingPhone)
            {
                session.TemporaryPhone = userMessage;
                session.CurrentState = ChatState.AwaitingDetail;
                string replyMsg = "Harika. Son olarak arıza nedir ve adresiniz neresi? Araya virgül koyarak kısa bir detay alabilir miyim? (Örn: Musluk sızdırıyor, Merkez Mah.)";
                AddHistory(session, "user", userMessage);
                AddHistory(session, "assistant", replyMsg);
                return replyMsg;
            }

            if (session.CurrentState == ChatState.AwaitingDetail)
            {
                var parts = userMessage.Split(new[] { ',' }, 2);
                string description = parts[0].Trim();
                string address = parts.Length > 1 ? parts[1].Trim() : "Adres detayda belirtildi";

                var newRequest = new ServiceRequest
                {
                    CustomerName = session.TemporaryName,
                    CustomerPhone = session.TemporaryPhone,
                    Description = description,
                    Address = address,
                    Status = "Bekliyor",
                    CreatedDate = DateTime.Now
                };

                _context.ServiceRequests.Add(newRequest);
                _context.SaveChanges();

                session.CurrentState = ChatState.None;
                string replyMsg = "Randevunuz başarıyla oluşturulmuştur. Çağlayan Tesisat ekibimiz en kısa sürede sizinle iletişime geçecektir. Bizleri tercih ettiğiniz için teşekkür ederiz! 🙏";
                AddHistory(session, "user", userMessage);
                AddHistory(session, "assistant", replyMsg);
                return replyMsg;
            }

            // Usta çağırma / randevu isteği algılama
            if (msg.Contains("randevu") || msg.Contains("usta çağır") || msg.Contains("usta gelsin") || msg.Contains("servis istiy"))
            {
                session.CurrentState = ChatState.AwaitingName;
                string replyMsg = "Tabii ki, hemen bir usta yönlendirelim. İşlemleri başlatabilmem için lütfen adınızı ve soyadınızı yazar mısınız?";
                AddHistory(session, "user", userMessage);
                AddHistory(session, "assistant", replyMsg);
                return replyMsg;
            }

            // ========================================================
            // 🤖 TAM YAPAY ZEKA (GPT-4o-mini) + SOHBET GEÇMİŞİ (MEMORY)
            // ========================================================

            // Veritabanındaki bilgi bankasını GPT'ye uzmanlık rehberi olarak besliyoruz
            string knowledgeContext = "";
            try
            {
                var knowledgeList = _context.KnowledgeBases.ToList();
                if (knowledgeList.Any())
                {
                    knowledgeContext = string.Join("\n", knowledgeList.Select(k => $"- Soru/Konu: {k.Question} | Çözüm: {k.Answer}"));
                }
            }
            catch { }

            // GPT-4o-mini üzerinden geçmiş hafızası ile tamamen doğal yapay zeka cevabı üretiyoruz
            string gptReply = await GetGptResponseAsync(session, userMessage, knowledgeContext);

            // Geçmiş hafızaya ekle
            AddHistory(session, "user", userMessage);
            AddHistory(session, "assistant", gptReply);

            return gptReply;
        }

        public string ProcessMessage(string senderId, string userMessage)
        {
            return ProcessMessageAsync(senderId, userMessage).GetAwaiter().GetResult();
        }

        private void AddHistory(UserSession session, string role, string content)
        {
            session.History.Add(new ChatMessageHistory { Role = role, Content = content });
            // Hafızayı son 12 mesaj ile sınırla
            if (session.History.Count > 12)
            {
                session.History.RemoveAt(0);
            }
        }

        private async Task<string> GetGptResponseAsync(UserSession session, string userMessage, string knowledgeContext)
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

                string systemPrompt = "Sen Çağlayan Tesisat firmasının akıllı, son derece samimi ve sohbet edebilir yapay zeka asistanısın (ChatGPT gibi doğal konuşursun).\n" +
                                     "ÖZELLİKLERİN:\n" +
                                     "1. Kullanıcıyla ChatGPT gibi tamamen doğal, samimi ve akıcı bir şekilde sohbet edebilirsin. Genel konuları konuşabilir, espri yapabilir, hal hatır sorabilirsin.\n" +
                                     "2. Tesisat, musluk, kombi, petek, su kaçağı, tıkanıklık vb. her konuda detaylı ve anlaşılır tavsiyeler verirsin.\n" +
                                     "3. Eğer kullanıcı usta çağırmak veya randevu almak isterse 'Randevu almak istiyorum' yazabileceğini hatırlatabilirsin.\n" +
                                     "4. Cevapların doğal Türkçe olsun.";

                if (!string.IsNullOrEmpty(knowledgeContext))
                {
                    systemPrompt += $"\n\nFİRMA UZMANLIK REHBERİ:\n{knowledgeContext}";
                }

                var messagesList = new List<object>
                {
                    new { role = "system", content = systemPrompt }
                };

                // Sohbet geçmişini GPT'ye yükle (Hafıza)
                foreach (var h in session.History)
                {
                    messagesList.Add(new { role = h.Role, content = h.Content });
                }

                // Son kullanıcı mesajını ekle
                messagesList.Add(new { role = "user", content = userMessage });

                var requestBody = new
                {
                    model = "gpt-4o-mini",
                    messages = messagesList,
                    temperature = 0.7
                };

                string jsonContent = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);

                if (response.IsSuccessStatusCode)
                {
                    string responseJson = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseJson);
                    var reply = doc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();

                    return reply ?? "Özür dilerim, yanıt üretemedim.";
                }
                else
                {
                    string errStr = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"OpenAI API Error: {response.StatusCode} - {errStr}");
                    return "Şu an ChatGPT servisine ulaşılamadı. Lütfen tekrar deneyiniz.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GPT Exception: {ex.Message}");
                return "Sistemsel bir sorun oluştu. Lütfen tekrar deneyiniz.";
            }
        }
    }
}