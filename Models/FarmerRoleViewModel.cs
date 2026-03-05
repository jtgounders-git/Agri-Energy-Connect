using System.ComponentModel.DataAnnotations;

namespace Agri_EnergyConnect.Models
{
    public class FarmerRoleViewModel
    {
        public string FarmerId { get; set; }

        public string Email { get; set; }

        public bool IsEmployee { get; set; }

    }
}
