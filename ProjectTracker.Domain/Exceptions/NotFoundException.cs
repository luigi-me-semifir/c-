using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTracker.Domain.Exceptions
{
    public class NotFoundException : DomainException
    {
        public NotFoundException()
            : base("Entity not found.", "NOT_FOUND")
        {
        }

        public NotFoundException(string entityName, int id)
            : base($"{entityName} avec l'ID {id} n'a pas été trouvé.", "NOT_FOUND")
        {
        }

        public NotFoundException(string message)
            : base(message, "NOT_FOUND")
        {
        }

        public NotFoundException(string message, Exception innerException)
            : base(message, "NOT_FOUND")
        {
            // Envoie de l'innerException au constructeur de la classe de base
        }
    }
}