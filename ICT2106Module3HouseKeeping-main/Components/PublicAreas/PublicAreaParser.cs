
using System;
using System.Collections.Generic;
using ICT2106Module3.Components.GuestRooms;
using ICT2106Module3.DataSource;
using ICT2106Module3.DataSource.PublicAreaGateway;
using ICT2106Module3.Models;
using ICT2106Module3.Components.Parser;
using ICT2106Module3.Components.Count;

namespace ICT2106Module3.Components.PublicAreas
{
    public class PublicAreaParser : IParser, IFacility
    {
        private Dictionary<string, PublicArea> PublicAreaList;
        private static PublicAreaParser pap = null;
        private PublicAreaParser(List<object> publicAreas)
        {
            this.PublicAreaList = new Dictionary<string, PublicArea>();
            PublicAreaDTO tmp;
            foreach (var item in publicAreas)
            {
                tmp = (PublicAreaDTO)item;
                this.PublicAreaList[tmp.public_area_name] = PublicAreaFactory.PublicAreaCreator(tmp.is_facility, tmp.public_area_id, tmp.public_area_name, tmp.public_area_status, tmp.public_area_floor, tmp.max_pax);
            }
        }

        public static PublicAreaParser getInstance(List<object> publicAreas)
        {
            if (pap == null)
            {
                pap = new PublicAreaParser(publicAreas);
            }
            return pap;
        }

        public object search(string public_area_name)
        {
            object publicArea;
            if (PublicAreaList.ContainsKey(public_area_name))
            {
                publicArea = PublicAreaList[public_area_name];
                return publicArea;
            }
            return null;
        }
        public bool updateCleaningStatus(string public_area_name, string status)
        {
            if (PublicAreaList.ContainsKey(public_area_name))
            {
                PublicAreaList[public_area_name].updatePCleaningStatus(status);
                return true;
            }
            return false;
        }
        public Dictionary<string, Dictionary<string, string>> getAllDetails()
        {
            Dictionary<string, Dictionary<string, string>> tmpDic = new Dictionary<string, Dictionary<string, string>>();
            foreach (var item in PublicAreaList)
            {
                tmpDic.Add(item.Key, item.Value.getPublicAreaDetail());
            }
            return tmpDic;
        }
        public Dictionary<string, Dictionary<string, string>> getAllFacilityResults()
        {
            Dictionary<string, Dictionary<string, string>> tmp = new Dictionary<string, Dictionary<string, string>>();
            foreach (var item in PublicAreaList)
            {
                
                if (item.GetType() == typeof(FacilityPublicArea))
                {
                    Dictionary<string, string> publicDetail = item.Value.getPublicAreaDetail();
                    tmp.Add(item.Key,publicDetail);
                }
            }
            return tmp;
        }

        public int countStatus(string cleaningStatus) {
            IStatusCount _statusCount = StatusCountFactory.StatusCreator("Public Area");
            return _statusCount.countStatus(cleaningStatus, this.getAllDetails());
        }
    }
}
