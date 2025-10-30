namespace DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ActivityLogs
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(255)]
        public string Action { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public DateTime ActionDate { get; set; }

        public virtual Users Users { get; set; }
    }
}
