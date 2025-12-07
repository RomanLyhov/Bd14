using BDLyh.Data;
using BDLyh.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDLyh.Service
{
    public class StudentService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<Student> Students { get; set; } = new();
        public StudentService()
        {
            GetAll();
        }
        public void Add(Student student)
        {
            var _student = new Student
            {
                Id = student.Id,
                Password = student.Password,
                Email = student.Email,
                Login = student.Login,
                Name = student.Name,
                Birthday = student.Birthday,
                Role = student.Role,
                RoleId = student.RoleId,
                User =student.User != null ? new UserProfile
               {
                   AvatarUrl=student.User?.AvatarUrl??"",
                   Phone = student.User?.Phone ?? "",
                   Bio = student.User?.Bio ?? "",
                   Birthday= student.User?.Birthday??DateTime.Now
               }: new UserProfile()
            };
            _db.Add(_student);
            Commit();
            GetAll();
            Students.Add(_student);
        }
        public int Commit() => _db.SaveChanges();
        public void GetAll()
        {
            var students = _db.Students
                .Include(s=>s.User)
                 .ThenInclude(u => u.UserInterestGroups) 
                        .ThenInclude(uig => uig.InterestGroup)
                .Include(s => s.Role)
                .ToList();
            Students.Clear();
            foreach (var student in students)
            {
                Students.Add(student);
            }
        }
        public void Remove(Student student)
        {
            _db.Remove(student);
            if (Commit() > 0)
                if (Students.Contains(student))
                    Students.Remove(student);
        }
    }
}
