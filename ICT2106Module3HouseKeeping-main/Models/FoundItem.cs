using System;
using System.Collections.Generic;

namespace ICT2106Module3.Models
{
    public class FoundItem
    {
        private int foundItemId;
        private DateTime foundDate;
        private string foundLocation;
        private string foundItemState;
        private string foundItemDetails;
        private DateTime foundResolvedDate;

        /// <summary>
        /// to allow instantiation of FoundItem object
        /// </summary>
        public FoundItem()
        {  
            // empty
        }

        /// <summary>
        /// FoundItem constructor
        /// </summary>
        private FoundItem(int foundItemId, DateTime foundDate, string foundLocation, 
            string foundItemState, string foundItemDetails, DateTime foundResolvedDate)
            {
                this.foundItemId = foundItemId;
                this.foundDate = foundDate;
                this.foundLocation = foundLocation;
                this.foundItemState = foundItemState;
                this.foundItemDetails = foundItemDetails;
                this.foundResolvedDate = foundResolvedDate;
            }

        private int getFoundItemId()
        {
            return this.foundItemId;
        }

        private DateTime getFoundDate()
        {
            return foundDate;
        }

        private string getFoundLocation()
        {
            return this.foundLocation;
        }

        private string getFoundItemState()
        {
            return this.foundItemState;
        }

        private string getFoundItemDetails()
        {
            return this.foundItemDetails;
        }

        private DateTime getFoundResolvedDate()
        {
            return this.foundResolvedDate;
        }

        private void setFoundItemId(int foundItemId)
        {
            this.foundItemId = foundItemId;
        }

        private void setFoundDate(DateTime foundDate)
        {
            this.foundDate = foundDate;
        }

        private void setFoundLocation(string foundLocation)
        {
            this.foundLocation = foundLocation;
        }

        private void setFoundItemState(string foundItemState)
        {
            this.foundItemState = foundItemState;
        }

        private void setFoundItemDetails(string foundItemDetails)
        {
            this.foundItemDetails = foundItemDetails;
        }

        private void setFoundResolvedDate(DateTime foundResolvedDate)
        {
            this.foundResolvedDate = foundResolvedDate;
        }

        /// <summary>
        /// <para>creates new FoundItem</para>
        /// <para>updates FoundItem if foundItemId is provided</para>
        /// <para>updates and closed FoundItem if foundItemId is provided and 
        /// foundItemState is "closed"</para>
        /// </summary>
        /// <returns>list of FoundItem</returns>
        public FoundItem editFoundItem(int foundItemId, string foundLocation, 
            string foundItemState, string foundItemDetails)
            {
                if(foundItemId != default && foundItemState != "closed")
                {
                    //updateLostItem(int foundItemId, string foundItemState, string foundItemDetails)
                    FoundItem updateFound = new FoundItem(foundItemId, getFoundDate(),
                        getFoundLocation(), foundItemState, foundItemDetails, getFoundResolvedDate());
                    
                    return updateFound;
                }
                else if(foundItemId != default && foundItemState == "closed")
                {
                    //updates and closed FoundItem
                    FoundItem closedFound = new FoundItem(foundItemId, getFoundDate(),
                        getFoundLocation(), foundItemState, foundItemDetails, DateTime.Now);
                    
                    return closedFound;
                }
                else
                {
                    //createLostItem(string foundLocation, string foundItemDetails)
                    FoundItem newFoundItem = new FoundItem(default, DateTime.Now, 
                        foundLocation, "open", foundItemDetails, default);

                    return newFoundItem;
                }
            }

        /// <summary>
        /// <para>get all FoundItem</para>
        /// <para>get a list of FoundItem if faultId is provided</para>
        /// <para>get a list of FoundItem by room number if roomNo is provided</para>
        /// <para>get a list of FoundItem by date if foundDate is provided</para>
        /// </summary>
        /// <returns>list of FoundItem</returns>        
        public List<FoundItem> getFoundItem(int foundItemId = default, 
            int roomNo = default, DateTime foundDate = default)
            {
                if(foundItemId == default && roomNo == default && foundDate == default)
                {
                    // + getAllLostItem()
                    List<FoundItem> allFoundItem = new List<FoundItem>();
                    allFoundItem.Add(new FoundItem(getFoundItemId(), getFoundDate(), 
                        getFoundLocation(), getFoundItemState(), getFoundItemDetails(), 
                        getFoundResolvedDate()));

                    return allFoundItem;
                }
                else if(foundItemId != default && roomNo == default && foundDate == default)
                {
                    // + getLostItem(int foundItemId)
                    List<FoundItem> listFoundItem = new List<FoundItem>();
                    listFoundItem.Add(new FoundItem(foundItemId, getFoundDate(), 
                        getFoundLocation(), getFoundItemState(), getFoundItemDetails(), 
                        getFoundResolvedDate()));

                    return listFoundItem;
                }
                else if(foundItemId == default && roomNo != default && foundDate == default)
                {
                    // + getAllLostAndFoundByRoom(int roomNo)
                    List<FoundItem> roomFoundItem = new List<FoundItem>();
                    roomFoundItem.Add(new FoundItem(getFoundItemId(), getFoundDate(), 
                        roomNo.ToString(), getFoundItemState(), getFoundItemDetails(), 
                        getFoundResolvedDate()));

                    // foreach (var item in roomFoundItem)
                    // {
                    //     if(!item.getFoundLocation().Equals(roomNo.ToString()))
                    //     {
                    //         roomFoundItem.Remove(item);
                    //     }
                    // }
                    return roomFoundItem;
                }
                else if(foundItemId == default && roomNo == default && foundDate != default)
                {
                    // + getLostAndFoundByDate(DateTime foundDate)
                    List<FoundItem> dateFoundItem = new List<FoundItem>();
                    dateFoundItem.Add(new FoundItem(getFoundItemId(), foundDate, 
                        getFoundLocation(), getFoundItemState(), getFoundItemDetails(), 
                        getFoundResolvedDate()));

                    // foreach (var item in dateFoundItem)
                    // {
                    //     if(!item.getFoundDate().Equals(foundDate))
                    //     {
                    //         dateFoundItem.Remove(item);
                    //     }
                    // }
                    return dateFoundItem;
                }
                else
                {
                    return default;
                }
            }       
    }
}