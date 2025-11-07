

using LibrarySystem.Domain.Common;

namespace LibrarySystem.Domain.Entities
{
    public class Library : BaseEntity
    {
        public string Name { get; set; }
        public int SeatCount { get; set; }
    }
}
