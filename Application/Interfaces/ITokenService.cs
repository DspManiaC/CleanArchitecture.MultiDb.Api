using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
  public interface ITokenService
  {
    string GenerateToken(string username, string role);
  }
}
