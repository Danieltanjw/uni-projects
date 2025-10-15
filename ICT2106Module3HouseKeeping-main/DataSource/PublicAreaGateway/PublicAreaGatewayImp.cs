using ICT2106Module3.DataSource;
using ICT2106Module3.DataSource.GuestRoomGateway;
using ICT2106Module3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.DataSource.PublicAreaGateway
{
    public class PublicAreaGatewayImp : IGateway
    {
        private readonly IHouseKeepingDB _context;
        List<PublicAreaDTO> publicAreaDTOs;

        public PublicAreaGatewayImp(IHouseKeepingDB context) {
            _context = context;
            publicAreaDTOs = _context.PublicAreas().Where(s => !s.public_area_name.Contains("Dine-In Restaurant")).ToList<PublicAreaDTO>();
        }
        public List<object> search(string public_area_name)
        {
            List<PublicAreaDTO> publicAreaDTOList = _context.PublicAreas().Where(s => s.public_area_name.ToLower().Contains(public_area_name.ToLower())).ToList<PublicAreaDTO>();
            List<object> objectList = new List<object>();
            foreach (var item in publicAreaDTOList)
            {
                objectList.Add((object)item);
            }
            return objectList;
        }
        public List<object> getAllResults()
        {
            List<object> objectList = new List<object>();
            foreach (var item in publicAreaDTOs)
            {
                objectList.Add((object)item);
            }
            return objectList;
        }
        public bool updateCleaningStatus(string public_area_name, string status)
        {
            try
            {
                foreach (var item in publicAreaDTOs)
                {
                    if (item.public_area_name == public_area_name)
                    {
                        item.public_area_status = status;
                        Console.WriteLine("updated");
                        _context.PublicAreas().Update(item);
                    }
                                   
                }
                _context.SaveChanges();
                return true;
            } catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }
    }
}
