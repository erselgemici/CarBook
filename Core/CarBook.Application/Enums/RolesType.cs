using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Enums
{
    // Değerler AppRoles tablosundaki AppRoleId'lerle birebir aynı olmak zorunda;
    // kayıt sırasında (int)RolesType.Member doğrudan AppRoleId'ye yazılıyor.
    public enum RolesType
    {
        Admin = 1,
        Member = 2,
        Visitor = 3,
        Manager = 4
    }
}
