using Microsoft.EntityFrameworkCore;
using Pract12.data;
using Pract12.Models;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Pract12.Service
{
    public class UserInterestGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;

        public void Add(UserInterestGroup membership)
        {
            // Проверка, не состоит ли уже пользователь в этой группе
            if (_db.UserInterestGroups.Any(uig =>
                uig.UserId == membership.UserId &&
                uig.InterestGroupId == membership.InterestGroupId))
            {
                MessageBox.Show("Пользователь уже состоит в этой группе");
                return;
            }

            _db.UserInterestGroups.Add(membership);
            _db.SaveChanges();
        }

        public void Update(UserInterestGroup membership)
        {
            _db.Entry(membership).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void Remove(int userId, int groupId)
        {
            var membership = _db.UserInterestGroups
                .FirstOrDefault(uig => uig.UserId == userId && uig.InterestGroupId == groupId);

            if (membership != null)
            {
                _db.UserInterestGroups.Remove(membership);
                _db.SaveChanges();
            }
        }

        public UserInterestGroup GetMembership(int userId, int groupId)
        {
            return _db.UserInterestGroups
                .Include(uig => uig.User)
                .ThenInclude(s => s.UserProfile)
                .FirstOrDefault(uig => uig.UserId == userId && uig.InterestGroupId == groupId);
        }
        public ObservableCollection<UserInterestGroup> GetUserGroups(int userId)
        {
            var memberships = _db.UserInterestGroups
                .Where(uig => uig.UserId == userId)
                .Include(uig => uig.InterestGroup)
                .ToList();

            return new ObservableCollection<UserInterestGroup>(memberships);
        }

        public ObservableCollection<UserInterestGroup> GetGroupMembers(int groupId)
        {
            var memberships = _db.UserInterestGroups
                .Where(uig => uig.InterestGroupId == groupId)
                .Include(uig => uig.User)
                .ThenInclude(s => s.UserProfile)
                .ToList();

            return new ObservableCollection<UserInterestGroup>(memberships);
        }
    }
}
