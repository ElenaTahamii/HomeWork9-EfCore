using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Domain.Entities
{
    public class Category
    {
        public Guid CategoryId { get; private set; }
        public string Name { get; private set; }
        public List<Book> Books { get; private set; } = new();

        private Category()
        {

        }

        public static Category Create(string name)
        {
            return new Category
            {
                Name = name,
                CategoryId = Guid.NewGuid(),

            };
        }
    }
}
