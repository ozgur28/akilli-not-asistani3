using System;

namespace Backend.Models
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        
        // Yanlarına koyduğumuz '?' işareti bu alanların ilk başta 
        // boş (null) gelebileceğini söyler. Böylece .NET hata vermez.
        public string? Summary { get; set; } 
        public string? Quiz { get; set; } 
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}