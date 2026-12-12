using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.CQRS.Commands.CarCommands
{
    public class RemoveCarCommand
    {
        public int Id { get; set; }

        // Silme için tek bilgi id. Controller, route'tan gelen id'yi new RemoveCarCommand(id) ile sarıyor.
        public RemoveCarCommand(int id)
        {
            Id = id;
        }
    }
}
