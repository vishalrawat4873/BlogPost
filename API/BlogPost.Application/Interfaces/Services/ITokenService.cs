using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogPost.Application.Interfaces.Services
{
    public interface ITokenService
    {
        string CreateJwtToken(string email, IEnumerable<string> roles);
    }
}
