using Data_Hospital_Manager.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Manager_Core.Interfaces
{
    public interface IAdminInterface
    {
        Task<IEnumerable<Doctor>> GetPendingDoctorsAsync();
        Task<Doctor?> AcceptDoctorAsync(int id);
        Task<Doctor?> RejectDoctorAsync(int id);
    }
}
