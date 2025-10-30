namespace DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PasswordHistory")]
    public partial class PasswordHistory
    {
        public int Id { get; set; }

        public int AccountId { get; set; }

        [Required]
        [StringLength(1024)]
        public string OldPassword { get; set; }

        public DateTime ChangedDate { get; set; }

        public virtual Accounts Accounts { get; set; }
    }
}
