using System;
using System.Collections.Generic;
using ICT2106Module3.Models;
using ICT2106Module3.DataSource.RequestMapper;

namespace ICT2106Module3.Components.Requests
{
    public class GeneralRequestManagement:IGeneralRequest


    {
        private readonly IGeneralRequestMapper _generalMapper;

        public GeneralRequestManagement(IGeneralRequestMapper generalMapper)
        {
            _generalMapper = generalMapper;
        }
        public Dictionary<string, Dictionary<string, string>> getAllGuestRequest()
        {
            List<GeneralRequest> allGeneralRequestObject = _generalMapper.readAll();

            Dictionary<string, Dictionary<string, string>> allGeneral = new Dictionary<string, Dictionary<string, string>>();

            foreach (var generalRequestObject in allGeneralRequestObject)
            {
                Dictionary<string, string> generalRequestKeyVal = generalRequestObject.getGeneralRequest();

                allGeneral.Add(generalRequestKeyVal["requestId"], generalRequestKeyVal);
            }

            return allGeneral;
        }

        public Dictionary<string, string> getGuestRequest(int requestId)
        {
            GeneralRequest generalRequestObject = _generalMapper.find(requestId);
            Dictionary<string, string> generalItem = generalRequestObject.getGeneralRequest();

            return generalItem;
        }

        public void createGuestRequest(int roomId, int guestId, string requestDetails)
        {
            GeneralRequest newGeneral = (GeneralRequest)RequestFactory.createNewRequest("general");
            _generalMapper.create(newGeneral.editGuestRequest(default, roomId, guestId, requestDetails, "open", default, default));

        }

        public void updateGuestRequest(int requestId, string requestDetails, string requestState)
        {
            var editGeneral = _generalMapper.find(requestId);
            if (editGeneral != null)
            {

                _generalMapper.update(editGeneral.editGuestRequest(requestId, default, default, requestDetails,requestState ,default, default));

            }


        }

        public void cancelGeneralRequest(int requestId)
        {
            _generalMapper.remove(requestId);
        }
    }
}