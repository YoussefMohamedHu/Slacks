using System;

namespace Slacks.Domain.Common
{
    public abstract class BaseEntity
    {
        public int Id { get; protected set; }
        public DateTime CreatedAt { get; protected set; }
        public string? CreatedBy { get; protected set; }
        public DateTime? UpdatedAt { get; protected set; }
        public string? UpdatedBy { get; protected set; }
        public bool IsDeleted { get; protected set; }
        public DateTime? DeletedAt { get; protected set; }
        public int Version { get; protected set; }

        protected BaseEntity()
        {
            CreatedAt = DateTime.UtcNow;
            Version = 1;
        }

        public void MarkUpdated(string? userId)
        {
            UpdatedAt = DateTime.UtcNow;
            UpdatedBy = userId;
            Version++;
        }

        public void SoftDelete(string? userId)
        {
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
            UpdatedBy = userId;
            Version++;
        }
    }
}
