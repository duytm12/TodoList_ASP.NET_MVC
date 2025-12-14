using Microsoft.AspNetCore.Mvc;
using System.Linq;
using TodoList.Models;

namespace TodoList.Controllers
{
    public class HomeController(TodoListManager listManager) : Controller
    {
        private readonly TodoListManager _listManager = listManager;

        public IActionResult Index(bool showDeleted = false)
        {
            var todoItems = _listManager.GetItems(includeDeleted: true);
            
            // Filter: If showDeleted is true, only show deleted items. Otherwise, only show non-deleted items.
            if (showDeleted)
            {
                todoItems = todoItems.Where(item => item.IsDeleted);
            }
            else
            {
                todoItems = todoItems.Where(item => !item.IsDeleted);
            }
            
            // Sort: Incomplete items by due date (closest first), then completed items by due date
            var sortedItems = todoItems
                .OrderBy(item => item.IsCompleted) // false comes before true
                .ThenBy(item => item.DueDate ?? DateTime.MaxValue) // null dates go to end
                .Select(item => new Item
                {
                    Id = item.Id,
                    Name = item.Name,
                    IsCompleted = item.IsCompleted,
                    DueDate = item.DueDate,
                    IsDeleted = item.IsDeleted
                });
            
            return View(new TodoListViewModel
            {
                Items = sortedItems,
                ShowDeleted = showDeleted
            });
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View("Add");
        }

        [HttpPost]
        public IActionResult Add(Item item, string? DueDate, string? DueTime)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
            {
                ModelState.AddModelError("Name", "Item name cannot be empty.");
                return View("Add");
            }

            // Validate required due date
            if (string.IsNullOrWhiteSpace(DueDate))
            {
                ModelState.AddModelError("DueDate", "Due date is required.");
                return View("Add");
            }

            DateTime? dueDate = null;
            if (DateTime.TryParse(DueDate, out var dateOnly))
            {
                // If time is provided, combine with date; otherwise default to 12:00 AM
                if (!string.IsNullOrWhiteSpace(DueTime) && TimeSpan.TryParse(DueTime, out var time))
                {
                    dueDate = dateOnly.Date.Add(time);
                }
                else
                {
                    // Default to 12:00 AM (midnight)
                    dueDate = dateOnly.Date.Add(new TimeSpan(0, 0, 0));
                }
            }
            else
            {
                ModelState.AddModelError("DueDate", "Invalid date format.");
                return View("Add");
            }

            _listManager.Add(new TodoItem
            {
                Name = item.Name,
                IsCompleted = item.IsCompleted,
                DueDate = dueDate,
                IsDeleted = false
            });
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MarkCompleted(int id)
        {
            _listManager.MarkCompleted(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MarkIncomplete(int id)
        {
            _listManager.MarkIncomplete(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete()
        {
            var todoItems = _listManager.GetItems(includeDeleted: true);
            
            // Only show deleted items
            var deletedItems = todoItems
                .Where(item => item.IsDeleted)
                .OrderBy(item => item.IsCompleted) // false comes before true
                .ThenBy(item => item.DueDate ?? DateTime.MaxValue) // null dates go to end
                .Select(item => new Item
                {
                    Id = item.Id,
                    Name = item.Name,
                    IsCompleted = item.IsCompleted,
                    DueDate = item.DueDate,
                    IsDeleted = item.IsDeleted
                });
            
            return View(new TodoListViewModel
            {
                Items = deletedItems
            });
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _listManager.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
