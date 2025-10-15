using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ICT2106Module3.Models
{
    public class LostAndFound 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int lostAndFoundID { get; set; }

        public DateTime foundDate { get; set; }

        public string foundLocation { get; set; }

        public string foundItemState { get; set; }

        public string foundItemDetails { get; set; }

        public DateTime? foundItemResolvedDate { get; set; }

        public int? guestNo { get; set; }

        public LostAndFound() { }

        public LostAndFound(int id, DateTime foundDate, string foundLocation, string foundItemState, string foundItemDetails)
        {
            this.lostAndFoundID = id;
            this.foundDate = foundDate;
            this.foundLocation = foundLocation;
            this.foundItemState = foundItemState;
            this.foundItemDetails = foundItemDetails;

        }

        public LostAndFound(DateTime foundDate, string foundLocation, string foundItemState, string foundItemDetails,
            DateTime foundItemResolvedDate)
        {
            this.foundDate = foundDate;
            this.foundLocation = foundLocation;
            this.foundItemState = foundItemState;
            this.foundItemDetails = foundItemDetails;
            this.foundItemResolvedDate = foundItemResolvedDate;

        }

        public LostAndFound(int id, DateTime foundDate, string foundLocation, string foundItemState, string foundItemDetails,
            DateTime foundItemResolvedDate, int guestNo)
        {
            this.lostAndFoundID = id;
            this.foundDate = foundDate;
            this.foundLocation = foundLocation;
            this.foundItemState = foundItemState;
            this.foundItemDetails = foundItemDetails;
            this.foundItemResolvedDate = foundItemResolvedDate;
            this.guestNo = guestNo;

        }

        public LostAndFound(DateTime foundDate, string foundLocation, string foundItemState, string foundItemDetails,
            DateTime foundItemResolvedDate, int guestNo)
        {
            this.foundDate = foundDate;
            this.foundLocation = foundLocation;
            this.foundItemState = foundItemState;
            this.foundItemDetails = foundItemDetails;
            this.foundItemResolvedDate = foundItemResolvedDate;
            this.guestNo = guestNo;

        }

        ///// <summary>
        ///// <para>creates new FoundItem</para>
        ///// <para>updates FoundItem if foundItemId is provided</para>
        ///// <para>updates and closed FoundItem if foundItemId is provided and 
        ///// foundItemState is "closed"</para>
        ///// </summary>
        ///// <returns>list of FoundItem</returns>
        //public FoundItem editFoundItem(int foundItemId, string foundLocation,
        //    string foundItemState, string foundItemDetails)
        //{
        //    if (foundItemId != default && foundItemState != "closed")
        //    {
        //        //updateLostItem(int foundItemId, string foundItemState, string foundItemDetails)
        //        FoundItem updateFound = new FoundItem(foundItemId, getFoundDate(),
        //            getFoundLocation(), foundItemState, foundItemDetails, getFoundResolvedDate());

        //        return updateFound;
        //    }
        //    else if (foundItemId != default && foundItemState == "closed")
        //    {
        //        //updates and closed FoundItem
        //        FoundItem closedFound = new FoundItem(foundItemId, getFoundDate(),
        //            getFoundLocation(), foundItemState, foundItemDetails, DateTime.Now);

        //        return closedFound;
        //    }
        //    else
        //    {
        //        //createLostItem(string foundLocation, string foundItemDetails)
        //        FoundItem newFoundItem = new FoundItem(default, DateTime.Now,
        //            foundLocation, "open", foundItemDetails, default);

        //        return newFoundItem;
        //    }
        //}

        ///// <summary>
        ///// <para>get all FoundItem</para>
        ///// <para>get a list of FoundItem if faultId is provided</para>
        ///// <para>get a list of FoundItem by room number if roomNo is provided</para>
        ///// <para>get a list of FoundItem by date if foundDate is provided</para>
        ///// </summary>
        ///// <returns>list of FoundItem</returns>        
        //public List<FoundItem> getFoundItem(int foundItemId = default,
        //    int roomNo = default, DateTime foundDate = default)
        //{
        //    if (foundItemId == default && roomNo == default && foundDate == default)
        //    {
        //        // + getAllLostItem()
        //        List<FoundItem> allFoundItem = new List<FoundItem>();
        //        allFoundItem.Add(new FoundItem(getFoundItemId(), getFoundDate(),
        //            getFoundLocation(), getFoundItemState(), getFoundItemDetails(),
        //            getFoundResolvedDate()));

        //        return allFoundItem;
        //    }
        //    else if (foundItemId != default && roomNo == default && foundDate == default)
        //    {
        //        // + getLostItem(int foundItemId)
        //        List<FoundItem> listFoundItem = new List<FoundItem>();
        //        listFoundItem.Add(new FoundItem(foundItemId, getFoundDate(),
        //            getFoundLocation(), getFoundItemState(), getFoundItemDetails(),
        //            getFoundResolvedDate()));

        //        return listFoundItem;
        //    }
        //    else if (foundItemId == default && roomNo != default && foundDate == default)
        //    {
        //        // + getAllLostAndFoundByRoom(int roomNo)
        //        List<FoundItem> roomFoundItem = new List<FoundItem>();
        //        roomFoundItem.Add(new FoundItem(getFoundItemId(), getFoundDate(),
        //            roomNo.ToString(), getFoundItemState(), getFoundItemDetails(),
        //            getFoundResolvedDate()));

        //        // foreach (var item in roomFoundItem)
        //        // {
        //        //     if(!item.getFoundLocation().Equals(roomNo.ToString()))
        //        //     {
        //        //         roomFoundItem.Remove(item);
        //        //     }
        //        // }
        //        return roomFoundItem;
        //    }
        //    else if (foundItemId == default && roomNo == default && foundDate != default)
        //    {
        //        // + getLostAndFoundByDate(DateTime foundDate)
        //        List<FoundItem> dateFoundItem = new List<FoundItem>();
        //        dateFoundItem.Add(new FoundItem(getFoundItemId(), foundDate,
        //            getFoundLocation(), getFoundItemState(), getFoundItemDetails(),
        //            getFoundResolvedDate()));

        //        // foreach (var item in dateFoundItem)
        //        // {
        //        //     if(!item.getFoundDate().Equals(foundDate))
        //        //     {
        //        //         dateFoundItem.Remove(item);
        //        //     }
        //        // }
        //        return dateFoundItem;
        //    }
        //    else
        //    {
        //        return default;
        //    }
        //}
    }
}
