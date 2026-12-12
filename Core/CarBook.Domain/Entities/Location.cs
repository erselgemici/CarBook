using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Domain.Entities
{
    public class Location
    {
        public int LocationID { get; set; }
        public string Name { get; set; }
        public List<RentACar> RentACars { get; set; }
        // Aynı tabloya (Reservation) iki ayrı ilişki; eşleştirme CarBookContext.OnModelCreating'de yapılıyor.
        public List<Reservation> PickUpReservation { get; set; }
        public List<Reservation> DropOffReservation { get; set; }
    }
}
