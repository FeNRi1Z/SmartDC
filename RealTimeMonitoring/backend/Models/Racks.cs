using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
   public class Racks
   {
      public Guid id { get; set; } = Guid.NewGuid();

      public string rack_name { get; set; } = string.Empty;
      [ForeignKey("user_")]
      public Guid user_id { get; set; }
      public Users? user_ { get; set; }
      [ForeignKey("room_")]
      public Guid room_id { get; set; }
      public Rooms? room_ { get; set; }

      public DateTime created_at { get; set; } = DateTime.Now;

      public DateTime updated_at { get; set; } = DateTime.Now;

      public DateTime? deleted_at { get; set; }

   }
}