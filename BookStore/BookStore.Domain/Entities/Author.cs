using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Domain.Entities
{
    public class Author
    {
        public Guid AuthorId { get; private set; }
        public string LastName { get; private set; }
        public string FirstName { get; private set; }
        private Author()
        {

        }
        public static Author Create(string firstName, string lastName)
        {
            return new Author
            {
                AuthorId = Guid.NewGuid(),
                FirstName = firstName,
                LastName = lastName
            };

        }
    }
}
