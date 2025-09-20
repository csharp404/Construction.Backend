using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Application.Dtos.User
{
    public class AuthenticationRequestDto
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
