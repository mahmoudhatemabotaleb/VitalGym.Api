using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VitalGym.Application.Common;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Reception = "Reception";
    public const string Accountant = "Accountant";

    public const string AdminOrReception = Admin + "," + Reception;
    public const string AdminOrAccountant = Admin + "," + Accountant;
    public const string AllStaff = Admin + "," + Reception + "," + Accountant;
}