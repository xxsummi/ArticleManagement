using ArticleManagement.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ArticleManagement.DataAccess
{
    public class ArticleDbContext : DbContext
    {
        public ArticleDbContext(DbContextOptions<ArticleDbContext> options) : base(options) { }

        public DbSet<Article> Articles { get; set; }
    }

}
