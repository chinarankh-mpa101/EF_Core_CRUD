using EF_Core_StudentGroups.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_StudentGroups.Context
{
	internal class AppDbContext:DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=StudentGroupsDb;Trusted_Connection=True;");
			base.OnConfiguring(optionsBuilder);
		}

		public DbSet<Student> Students { get; set; }
		public DbSet<Group> Groups { get; set; }


	}
}
