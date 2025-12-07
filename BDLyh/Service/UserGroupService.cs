using BDLyh.Data;
using BDLyh.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;

namespace BDLyh.Service
{
    public class UserGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<UserInterestGroup> UserGroups { get; set; } = new();
        public void Add(UserInterestGroup userInterestGroup)
        {
            var _userInterestGroup = new UserInterestGroup
            {
                UserId = userInterestGroup.UserId,
                InterestGroupId = userInterestGroup.InterestGroupId,
                JoinedAt = userInterestGroup.JoinedAt,
                IsModerator = userInterestGroup.IsModerator
            };

            _db.Add<UserInterestGroup>(_userInterestGroup);
            _db.SaveChanges();
            UserGroups.Add(_userInterestGroup);
        }

        public void GetAll()
        {
            var memberships = _db.UserInterestGroups
        .Include(uig => uig.User)
            .ThenInclude(u => u.Student) 
        .Include(uig => uig.InterestGroup)
        .ToList();

            UserGroups.Clear();
            foreach (var membership in memberships)
            {
                UserGroups.Add(membership);
            }
        }

        public UserGroupService()
        {
            GetAll();
        }

        public void Remove(UserInterestGroup membership)
        {
            _db.Remove<UserInterestGroup>(membership);
            _db.SaveChanges();
            if (UserGroups.Contains(membership))
                UserGroups.Remove(membership);
        }

        public ObservableCollection<UserInterestGroup> GetGroupMembers(int groupId)
        {
            var members = _db.UserInterestGroups
                .Include(uig => uig.User)
                .Where(uig => uig.InterestGroupId == groupId)
                .ToList();

            var collection = new ObservableCollection<UserInterestGroup>();
            foreach (var member in members)
            {
                collection.Add(member);
            }
            return collection;
        }

        public ObservableCollection<UserInterestGroup> GetUserGroups(int userId)
        {
            var groups = _db.UserInterestGroups
                .Include(uig => uig.InterestGroup)
                .Include(uig => uig.User)
                .Where(uig => uig.UserId == userId)
                .ToList();

            var collection = new ObservableCollection<UserInterestGroup>();
            foreach (var group in groups)
            {
                collection.Add(group);
            }
            return collection;
        }

        public UserInterestGroup? GetMembership(int userId, int groupId)
        {
            return _db.UserInterestGroups
                .FirstOrDefault(uig => uig.UserId == userId && uig.InterestGroupId == groupId);
        }
    }
}