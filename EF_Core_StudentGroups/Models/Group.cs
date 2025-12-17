using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_StudentGroups.Models
{
	public class Group
	{
		public int Id { get; set; }
		public string Name { get; set; }
		override public string ToString()
		{
			return $"Group Id: {Id}, Name: {Name}";
		}
	}
}
