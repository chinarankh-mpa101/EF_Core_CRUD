using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_StudentGroups.Models
{
	public class Student
	{
		public int Id { get; set; }
		public string Fullname { get; set; }
		public int Age { get; set; }

		public decimal Grade { get; set; }
		public int GroupId { get; set; }
		public Group Group { get; set; }

		override public string ToString()
		{
			return $"Student Id: {Id}, Fullname: {Fullname}, Age: {Age}, Grade: {Grade}, GroupId: {GroupId}";
		}
	}
}
