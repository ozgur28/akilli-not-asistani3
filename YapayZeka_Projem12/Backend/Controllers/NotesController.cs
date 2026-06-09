using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Models;
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotesController : ControllerBase
    {
        private readonly AppDbContext _context;
        
        // Yeni aldığın AIza... veya AQ... ile başlayan anahtarı buraya yapıştır
        private const string GeminiApiKey = "AQ.Ab8RN6K6q2I_bxJltHOAtbmGtf8_lqXcExmL6yoQRlxezq4GyQ";

        public NotesController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetNotes()
        {
            var notes = await _context.Notes.OrderByDescending(n => n.Id).ToListAsync();
            return Ok(notes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNote([FromBody] Note input)
        {
            try
            {
                using var client = new HttpClient();
                // DİKKAT: Modeli 2.0 yerine 1.5-flash yaptık!
                var apiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key=" + GeminiApiKey;

                var prompt = "Aşağıdaki metni analiz et ve şu formatta çıktı ver: ===SUMMARY=== [Buraya Türkçe Özet] ===QUIZ=== [Buraya çoktan seçmeli sorular ve cevap anahtarı]. Metin: " + input.Title + " - " + input.Content;
                var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
                
                var response = await client.PostAsync(apiUrl, new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json"));
                
                string summary = "";
                string quiz = "";

                if (response.IsSuccessStatusCode)
                {
                    // GOOGLE İZİN VERİRSE GERÇEK YAPAY ZEKA ÇALIŞACAK
                    var content = await response.Content.ReadAsStringAsync();
                    var doc = JsonDocument.Parse(content);
                    string aiText = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
                    
                    if (aiText.Contains("===QUIZ===")) {
                        var parts = aiText.Split("===QUIZ===");
                        summary = parts[0].Replace("===SUMMARY===", "").Trim();
                        quiz = parts[1].Trim();
                    } else {
                        summary = aiText;
                        quiz = "Soru formatı algılanamadı.";
                    }
                }
                else
                {
                    // 🚨 B PLANI (MOCK): GOOGLE KOTA VERMEZSE SİSTEM PATLAMASIN DİYE DEVREYE GİREN KORUMA
                    summary = "Yapay Zeka API Kotası şu an dolu olduğu için bu metin simüle edilmiştir: " + input.Title + " konusu, nesne yönelimli programlamanın (OOP) en temel prensiplerinden biridir ve veri güvenliğini sağlar.";
                    
                    quiz = "**Soru 1:** Aşağıdakilerden hangisi " + input.Title + " ile doğrudan ilgilidir?\n" +
                           "A) public ve static metotlar\n" +
                           "B) private alanlar ve get/set blokları\n" +
                           "C) Veritabanı bağlantıları\n" +
                           "D) HTML tasarımları\n\n" +
                           "**Cevap:** B";
                }

                var newNote = new Note { Title = input.Title, Content = input.Content, Summary = summary, Quiz = quiz, CreatedAt = DateTime.Now };
                _context.Notes.Add(newNote);
                await _context.SaveChangesAsync();
                
                return Ok(newNote);
            }
            catch (Exception ex) 
            { 
                return BadRequest(ex.Message); 
            }
        }
    }
}