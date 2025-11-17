using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Nepiyko.TaskPlanner.Domain.Models;
using Nepiyko.TaskPlanner.DataAccess.Abstractions;

namespace Nepiyko.TaskPlanner.DataAccess
{
	public class FileWorkItemsRepository : IWorkItemsRepository
	{
		private const string FileName = "work-items.json";

		private readonly Dictionary<Guid, WorkItem> _items;

		public FileWorkItemsRepository()
		{
			if (File.Exists(FileName) && new FileInfo(FileName).Length > 0)
			{
				string json = File.ReadAllText(FileName);

				try
				{
					var array = JsonConvert.DeserializeObject<WorkItem[]>(json);

					if (array != null)
					{
						_items = new Dictionary<Guid, WorkItem>();
						foreach (var item in array)
						{
							_items[item.Id] = item;
						}
					}
					else
					{
						_items = new Dictionary<Guid, WorkItem>();
					}
				}
				catch
				{
					_items = new Dictionary<Guid, WorkItem>();
				}
			}
			else
			{
				_items = new Dictionary<Guid, WorkItem>();
			}
		}

		// -----------------------------
		// Add
		// -----------------------------
		public Guid Add(WorkItem workItem)
		{
			var copy = workItem.Clone();
			copy.Id = Guid.NewGuid();

			_items[copy.Id] = copy;

			return copy.Id;
		}

		// -----------------------------
		// Get
		// -----------------------------
		public WorkItem Get(Guid id)
		{
			return _items.ContainsKey(id) ? _items[id] : null;
		}

		// -----------------------------
		// GetAll
		// -----------------------------
		public WorkItem[] GetAll()
		{
			WorkItem[] arr = new WorkItem[_items.Count];
			_items.Values.CopyTo(arr, 0);
			return arr;
		}

		// -----------------------------
		// Update
		// -----------------------------
		public bool Update(WorkItem workItem)
		{
			if (!_items.ContainsKey(workItem.Id))
				return false;

			_items[workItem.Id] = workItem.Clone();
			return true;
		}

		// -----------------------------
		// Remove
		// -----------------------------
		public bool Remove(Guid id)
		{
			return _items.Remove(id);
		}

		// -----------------------------
		// SaveChanges
		// -----------------------------
		public void SaveChanges()
		{
			var array = new List<WorkItem>(_items.Values);
			string json = JsonConvert.SerializeObject(array, Formatting.Indented);

			File.WriteAllText(FileName, json);
		}
	}
}
