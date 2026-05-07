namespace PustokClassTask.Models
{
    public abstract class Base
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime DateTime { get; set; }
    }
}
