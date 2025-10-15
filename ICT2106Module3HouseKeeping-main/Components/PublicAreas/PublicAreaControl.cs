using System;
using System.Collections.Generic;
using ICT2106Module3.Components.CleaningStatus;
using ICT2106Module3.Components.GuestRooms;
using ICT2106Module3.DataSource;
using ICT2106Module3.DataSource.GuestRoomGateway;
using ICT2106Module3.DataSource.PublicAreaGateway;
using ICT2106Module3.Models;
using ICT2106Module3.Components.Parser;
using ICT2106Module3.Components.Count;
using ICT2106Module3.Components.Scheduler;

namespace ICT2106Module3.Components.PublicAreas
{
    public class PublicAreaControl: IPublicArea, ICount
    {
        private readonly IGateway _gateway;
        private readonly IParser _parser;
        private readonly IFacility _facility;
        private readonly IScheduler _scheduler;

        public PublicAreaControl(IHouseKeepingDB context, IScheduler scheduler) {
            _scheduler = scheduler;
            _gateway = GatewayFactory.GatewayCreator("Public Area", context);
            _parser = ParserFactory.ParserCreator("Public Area", _gateway.getAllResults());
            _facility = (IFacility)_parser;
        }
        public Dictionary<string, string> searchPublicArea(string public_area_name)
        {
            PublicArea publicArea = (PublicArea)_parser.search(public_area_name);
            return publicArea.getPublicAreaDetail();
        }
        public Dictionary<string, Dictionary<string, string>> getAllPublicAreaDetail()
        {
            return _parser.getAllDetails();
        }
        public Dictionary<string, Dictionary<string, string>> getAllFacilityResults()
        {
            return _facility.getAllFacilityResults();
        }

        public bool doAction(string public_area_name, string projected_status) {
            PublicArea publicArea = (PublicArea)_parser.search(public_area_name);
            if (publicArea != null) {
                /*update status in public areas and run doAction*/
                Dictionary<string, string> publicAreaDetail = publicArea.getPublicAreaDetail();
                ICleaningStatus cleaningStatus = CleaningStatusFactory.CleaningStateCreator(projected_status, _scheduler);
                bool stateAcceptable = cleaningStatus.doAction(public_area_name, publicAreaDetail["public_area_status"]);
                if (stateAcceptable) {
                    _parser.updateCleaningStatus(public_area_name, projected_status);
                    _gateway.updateCleaningStatus(public_area_name, projected_status);
                    return true;
                } else {
                    return false;
                }
            }
            return false;
        }

        public int retrieveTotalRoomCount() {
            return _parser.getAllDetails().Values.Count;
        }

         public int countCleaningStatus(string cleaningStatus) {
            return _parser.countStatus(cleaningStatus);
        }
    }
}
