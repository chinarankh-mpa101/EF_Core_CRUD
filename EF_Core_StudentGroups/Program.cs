using EF_Core_StudentGroups.Context;
using EF_Core_StudentGroups.Models;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Threading.Channels;

namespace EF_Core_StudentGroups
{
	internal class Program
	{
		static void Main(string[] args)
		{

			//1.Group yarat
			//2.Grouplari goster
			//3.Group sil
			//4.Student yarat
			//5.Studentleri goster
			//6.Student sil

			using AppDbContext context = new AppDbContext();
		start:
			Console.WriteLine("1. Group yarat");
			Console.WriteLine("2. Grouplari goster");
			Console.WriteLine("3. Group sil");
			Console.WriteLine("4. Student yarat");
			Console.WriteLine("5. Studentleri goster");
			Console.WriteLine("6. Student sil");
			Console.Write("Seciminizi daxil edin: ");
			string input = Console.ReadLine();
			Console.Clear();
			switch (input)
			{
				case "1":
					{
					inputName:
						Console.Write("Group adini daxil edin: ");
						string groupName = Console.ReadLine();
						if (groupName == null || groupName.Length < 3)
						{
							Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin");
							goto inputName;
						}
						Group group = new Group { Name = groupName };
						context.Groups.Add(group);
						var result = context.SaveChanges();
						if (result > 0)
						{
							Console.WriteLine("Group ugurla elave olundu");

						}
						break;
					}
				case "2":
					PrintAllGroups(context);
					break;
				case "3":
					PrintAllGroups(context);
				groupIdInput:
					Console.Write("Silmek istediyiniz Group-un idsini daxil edin: ");
					string groupIdInput = Console.ReadLine();
					bool isParsedGroupId = int.TryParse(groupIdInput, out int groupId);
					if (!isParsedGroupId)
					{
						Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin");
						goto groupIdInput;
					}
					Group? deletedGroup = context.Groups.FirstOrDefault(g => g.Id == groupId);
					if (deletedGroup == null)
					{
						Console.WriteLine("Bele bir Group tapilmadi");
						break;
					}
					context.Groups.Remove(deletedGroup);
					context.SaveChanges();
					Console.WriteLine("Group Ugurla silindii");
					break;
				case "4":
				nameInput:
					Console.Write("Studentin adini daxil edin: ");
					string studentName = Console.ReadLine();
					if (studentName == null || studentName.Length < 3)
					{
						Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin");
						goto nameInput;
					}
				studentAgeInput:
					Console.Write("Studentin yasini daxil edin: ");
					string studentAgeInput = Console.ReadLine();
					var isParsedStudentAge = int.TryParse(studentAgeInput, out int studentAge);
					if (!isParsedStudentAge || studentAge < 0)
					{
						Console.WriteLine("Zehmet olmasa duzgun yas daxil edin");
						goto studentAgeInput;
					}
				studentGradeInput:
					Console.Write("Studentin grade-ni daxil edin: ");
					string studentGradeInput = Console.ReadLine();
					var isParsedStudentGrade = decimal.TryParse(studentGradeInput, out decimal studentGrade);
					if (!isParsedStudentGrade || studentGrade < 0 || studentGrade > 100)
					{
						Console.WriteLine("Zehmet olmasa duzgun grade daxil edin");
						goto studentGradeInput;
					}
					PrintAllGroups(context);
				inputStudentGroupId:
					Console.Write("Studentin Group id-sini daxil edin: ");
					string studentGroupIdInput = Console.ReadLine();
					var isParsedStudentGroupId = int.TryParse(studentGroupIdInput, out int studentGroupId);
					if (!isParsedStudentGroupId)
					{
						Console.WriteLine("Bele bir group id movcud deyil");
						goto inputStudentGroupId;
					}
					Group? studentGroup = context.Groups.FirstOrDefault(g => g.Id == studentGroupId);
					if (studentGroup == null)
					{
						Console.WriteLine("Bele bir group movcud deyil");
						goto inputStudentGroupId;
					}
					Student student = new Student
					{
						Fullname = studentName,
						Age = studentAge,
						Grade = studentGrade,
						GroupId = studentGroupId
					};
					context.Students.Add(student);
					context.SaveChanges();
					Console.WriteLine("Student ugurla elave olundu");
					break;
				case "5":
					PrintAllStudents(context);
					break;
				case "6":
					PrintAllStudents(context);
				deletedStudentIdInput:
					Console.Write("Silmek istediyiniz studentin id-sini secin: ");
					string deletedStudentIdInput = Console.ReadLine();
					var isParsedDeletedStudentId = int.TryParse(deletedStudentIdInput, out int deletedStudentId);
					if (!isParsedDeletedStudentId)
					{
						Console.WriteLine("Zehmet olmasa duzgun id daxil edin:");
						goto deletedStudentIdInput;
					}
					Student? deletedStudent=context.Students.FirstOrDefault(s=>s.Id == deletedStudentId);
					if (deletedStudent == null)
					{
						Console.WriteLine("Bele bir student tapilmadi");
						break;
					}
					context.Students.Remove(deletedStudent);
					context.SaveChanges();
                    Console.WriteLine("Student ugurla silindi");
                    break;

				default:
					break;
			}
			goto start;
		}

		private static void PrintAllStudents(AppDbContext context)
		{
			var students = context.Students.ToList();
			students.ForEach(s => Console.WriteLine(s));
		}

		private static void PrintAllGroups(AppDbContext context)
		{
			var groups = context.Groups.ToList();
			groups.ForEach(g => Console.WriteLine(g));
		}
	}
}
