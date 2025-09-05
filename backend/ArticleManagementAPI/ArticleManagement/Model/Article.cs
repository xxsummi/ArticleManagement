using System.ComponentModel.DataAnnotations;

namespace ArticleManagement.Model
{
    public class Article
    {
        public Guid Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Body { get; set; } = string.Empty;
    }

}
