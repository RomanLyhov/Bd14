using BDLyh.Data;
using BDLyh.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;

namespace BDLyh.Service
{
    public class InterestGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;

        public ObservableCollection<InterestGroup> InterestGroups { get; set; } = new();

        public int Commit() => _db.SaveChanges();

        public void Add(InterestGroup group)
        {
            var _group = new InterestGroup
            {
                Title = group.Title,
                Description = group.Description
            };
            _db.Add<InterestGroup>(_group);
            Commit();
            InterestGroups.Add(_group);
        }

        public void Update(InterestGroup group)
        {
            var existing = _db.InterestGroups.Find(group.Id);
            if (existing != null)
            {
                existing.Title = group.Title;
                existing.Description = group.Description;
                Commit();
            }
        }

        public void GetAll()
        {
            var groups = _db.InterestGroups.ToList();

            InterestGroups.Clear();
            foreach (var group in groups)
            {
                InterestGroups.Add(group);
            }
        }

        public InterestGroupService()
        {
            GetAll();
        }

        public void Remove(InterestGroup group)
        {
            _db.Remove<InterestGroup>(group);
            if (Commit() > 0)
                InterestGroups.Remove(group);
        }

        // Для загрузки с участниками (если нужно)
        public void GetAllWithUsers()
        {
            var groups = _db.InterestGroups
                .Include(g => g.UserInterestGroups)
                .ThenInclude(uig => uig.User)
                .ToList();

            InterestGroups.Clear();
            foreach (var group in groups)
            {
                InterestGroups.Add(group);
            }
        }
    }
}