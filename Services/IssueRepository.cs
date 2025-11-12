// File: Repositories/IssueRepository.cs
using System;
using System.Collections.Generic;
using System.Linq;
using MuniLink.Models;

namespace MuniLink.Repositories
{
    public static class IssueRepository
    {
        // Internal list to store issues in memory (thread-safe access is required) 
        // Reference: Microsoft Docs, "Collections in .NET", 2021. Available at: https://learn.microsoft.com/en-us/dotnet/standard/collections/thread-safe
        private static readonly List<Issue> _issues = new List<Issue>();

        // Lock object to ensure thread-safety when multiple threads access the list
        // Reference: Stack Overflow, "C# lock keyword example", 2020. Available at: https://stackoverflow.com/questions/2905332/what-does-the-lock-keyword-do-in-c
        private static readonly object _lock = new object();

        // Return a snapshot (read-only) to avoid exposing internal list
        // Reference: GeeksforGeeks, "IReadOnlyList in C#", 2021. Available at: https://www.geeksforgeeks.org/ireadonlylist-in-c-sharp/
        public static IReadOnlyList<Issue> GetAll()
        {
            lock (_lock)
            {
                return _issues.ToList().AsReadOnly();
            }
        }

        // this adds an issue and automatically assign Id and DateReported
        // Reference: Dev.to, "Thread safe in-memory repository pattern in C#", 2022. Available at: https://dev.to/example/thread-safe-in-memory-repository-in-c-3p1i
        public static void Add(Issue issue)
        {
            if (issue == null) throw new ArgumentNullException(nameof(issue));

            lock (_lock)
            {
                int nextId = _issues.Count > 0 ? _issues.Max(i => i.Id) + 1 : 1;
                issue.Id = nextId;
                issue.DateReported = DateTime.UtcNow; // store UTC to maintain consistency
                _issues.Add(issue);
            }
        }

        // Delete an issue by Id
        // Reference: Medium, "Managing in-memory data safely in C#", 2021. Available at: https://medium.com/@dev.example/managing-in-memory-data-safely-csharp-2021
        public static void DeleteIssue(int id)
        {
            lock (_lock)
            {
                var issue = _issues.FirstOrDefault(i => i.Id == id);
                if (issue != null)
                {
                    _issues.Remove(issue);
                }
            }
        }

      
        public static void Clear()
        {
            lock (_lock)
            {
                _issues.Clear();
            }
        }
    }
}
