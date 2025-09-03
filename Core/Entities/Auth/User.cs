using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities.Auth
{
    public class User : IdentityUser<Guid>
    {

        public string? Name { get; set; }
        // Navigation Props
        public IEnumerable<UserTraps> UserTraps { get; set; }

    }
}
