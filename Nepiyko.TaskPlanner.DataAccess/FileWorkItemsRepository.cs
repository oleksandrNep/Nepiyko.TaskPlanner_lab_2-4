using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Nepiyko.TaskPlanner.DataAccess.Abstractions;
using Nepiyko.TaskPlanner.Domain.Models;

namespace Nepiyko.TaskPlanner.DataAccess
{
    public class FileWorkItemsRepository : IWorkItemsRepository
    {
        private const string FileName = "work-items.json";

        private readonly Dictionary<Guid, WorkItem> _storage;

        public FileWorkItemsRepository()
        {
            try
            {
                if (File.Exists(FileName) && new FileInfo(FileName).Length > 0)
                {
                    var json = File.ReadAllText(FileName);
                    var items = JsonConvert.DeserializeObject<WorkItem[]>(json) ?? Array.Empty<WorkItem>();
                    _storage = items.ToDictionary(i => i.Id, i => i);
                }
                else
                {
                    _storage = new Dictionary<Guid, WorkItem>();
                }
            }
            catch
            {
                _storage = new Dictionary<Guid, WorkItem>();
            }
        }

        public Guid Add(WorkItem workItem)
        {
            var copy = workItem.Clone();
            copy.Id = Guid.NewGuid();
            _storage[copy.Id] = copy;
            return copy.Id;
        }

        public WorkItem Get(Guid id)
        {
            _storage.TryGetValue(id, out var item);
            return item;
        }

        public WorkItem[] GetAll() => _storage.Values.ToArray();

        public bool Update(WorkItem workItem)
        {
            if (!_storage.ContainsKey(workItem.Id)) return false;
            _storage[workItem.Id] = workItem.Clone();
            return true;
        }

        public bool Remove(Guid id) => _storage.Remove(id);

        public void SaveChanges()
        {
            var arr = _storage.Values.ToArray();
            var json = JsonConvert.SerializeObject(arr, Formatting.Indented);
            File.WriteAllText(FileName, json);
        }
    }
}