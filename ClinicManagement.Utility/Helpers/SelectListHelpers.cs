using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Utility.Helpers
{
    public static class SelectListHelpers
    {
        public static SelectListItem ToSelectListItem(int id, string name) =>
            new SelectListItem { Value = id.ToString(), Text = name };

        public static SelectListItem ToSelectListItem(string name) =>
            new SelectListItem { Value = name.ToString(), Text = name };

    }
}
