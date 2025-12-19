using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.Models;

namespace TaskManagement.Repository
{
    public class TaskDbContext:DbContext
    {
        //private readonly IConfiguration _config;
        //public TaskDbContext(IConfiguration config) //Depenedency Injection
        //{
        //    _config = config;
        //}

        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }

        public DbSet<TaskItem> TaskItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }
        
    }
}
