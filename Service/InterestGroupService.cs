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
    public class InterestGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<InterestGroup> InterestGroups { get; set; } = new();

        public InterestGroupService()
        {
            GetAll();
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
        public void Add(InterestGroup group)
        {
            if (_db.InterestGroups.Any(g => g.Title == group.Title))
            {
                MessageBox.Show("Группа с таким названием уже существует");
                return;
            }

            _db.InterestGroups.Add(group);
            _db.SaveChanges();
            InterestGroups.Add(group);
        }
        public void Update(InterestGroup group)
        {
            if (_db.InterestGroups.Any(g => g.Title == group.Title && g.Id != group.Id))
            {
                MessageBox.Show("Группа с таким названием уже существует");
                return;
            }

            _db.Entry(group).State = EntityState.Modified;
            _db.SaveChanges();

            var existing = InterestGroups.FirstOrDefault(g => g.Id == group.Id);
            if (existing != null)
            {
                existing.Title = group.Title;
                existing.Description = group.Description;
            }
        }

        public void Remove(InterestGroup group)
        {
            _db.InterestGroups.Remove(group);
            _db.SaveChanges();
            InterestGroups.Remove(group);
        }
        public void LoadMembers(InterestGroup group)
        {
            _db.Entry(group)
                .Collection(g => g.UserInterestGroups)
                .Query()
                .Include(uig => uig.User)
                .ThenInclude(s => s.UserProfile)
                .Load();
        }
    }
}
