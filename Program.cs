using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Lab_22
{
    internal class Email
    {
        private static readonly Regex EmailRegex = new Regex(
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            RegexOptions.Compiled);

        public string Original { get; }
        public string Normalized { get; }
        public string Name { get; }
        public string Domain { get; }
        public bool IsValid { get; }

        public Email(string email)
        {
            Original = email.Trim();
            Normalized = Original.ToLowerInvariant();

            if (EmailRegex.IsMatch(Normalized))
            {
                var parts = Normalized.Split('@');
                Name = parts[0];
                Domain = parts[1];
                IsValid = true;
            }
            else
            {
                Name = null;
                Domain = null;
                IsValid = false;
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter comma-separated emails:");
            var input = Console.ReadLine();

            var emails = (input ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(e => new Email(e))
                .ToList();

            var validGroups = emails
                .Where(e => e.IsValid)
                .GroupBy(e => e.Domain)
                .OrderBy(g => g.Key)
                .ToList();

            var invalidEmails = emails
                .Where(e => !e.IsValid)
                .Select(e => e.Original)
                .OrderBy(e => e)
                .ToList();

            Console.WriteLine("\nGrouped valid emails by domain:");
            foreach (var group in validGroups)
            {
                Console.WriteLine($"{group.Key}:");
                foreach (var email in group.OrderBy(e => e.Name))
                {
                    Console.WriteLine($"  {email.Normalized}");
                }
            }

            Console.WriteLine("\nInvalid emails:");
            foreach (var invalid in invalidEmails)
            {
                Console.WriteLine($"  {invalid}");
            }
        }
    }
}