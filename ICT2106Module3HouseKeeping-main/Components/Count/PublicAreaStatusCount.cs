using System.Collections.Generic;
using ICT2106Module3.DataSource;
using ICT2106Module3.Models;

namespace ICT2106Module3.Components.Count
{
    public class PublicAreaStatusCount : IStatusCount{

        private int count;
        public PublicAreaStatusCount() {
           count = 0;
        }

        public int countStatus(string cleaningStatus, Dictionary<string, Dictionary<string, string>> allPublicAreas) {
            int count = 0;
            if (cleaningStatus == "Dirty") {
                //DO For loop inside check number of Dirty Public Areas
                foreach(var room in allPublicAreas) {
                    if (room.Value["public_area_status"] == cleaningStatus) {
                        count++;
                    }
                }
                return count;
            } else if (cleaningStatus == "Cleaned") {
                //DO For loop inside to check number of Cleaned Public Areas
                foreach(var room in allPublicAreas) {
                    if (room.Value["public_area_status"] == cleaningStatus) {
                        count++;
                    }
                }
                return count;
            } else if (cleaningStatus == "Cleaning") {
                //DO For loop inside to check number of Cleaning Public Areas
                foreach(var room in allPublicAreas) {
                    if (room.Value["public_area_status"] == cleaningStatus) {
                        count++;
                    }
                }
                return count;
            } else if (cleaningStatus == "Out Of Order") {
                //DO For loop inside to get number of Out Of Order Public Areas
                foreach(var room in allPublicAreas) {
                    if (room.Value["public_area_status"] == cleaningStatus) {
                        count++;
                    }
                }
                return count;
            }
            return 0;
        }
    }
}
