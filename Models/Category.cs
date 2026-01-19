using System.ComponentModel.DataAnnotations;

namespace FreshChoice.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}

