using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ICT2106Module3.Models
{
    public class Request
    {
        public int requestId { get; set; }

        private int roomNo { get; set; }

        private int guestNo { get; set; }

        private DateTime requestDate { get; set; }

        private string requestState { get; set; }

        private DateTime requestResolvedDate { get; set; }

        private string requestDescription { get; set; }

        public Request() {}

        protected Request(int roomNo, int guestNo)
        {
            this.requestId = default;
            this.roomNo = roomNo;
            this.guestNo = guestNo;
            this.requestDate = DateTime.Now;   
            this.requestState = "open";
            this.requestResolvedDate = default;
          
            
        }

        public Request(int roomNo, int guestNo, DateTime requestDate, string requestState, DateTime requestResolvedDate)
        {
            this.roomNo = roomNo;
            this.guestNo = guestNo;
            this.requestDate = requestDate;
            this.requestState = requestState;
            this.requestResolvedDate = requestResolvedDate;
        }
        public Request(int requestId, int roomNo, int guestNo, DateTime requestDate, string requestState, DateTime requestResolvedDate)
        {
            this.requestId = requestId;
            this.roomNo = roomNo;
            this.guestNo = guestNo;
            this.requestDate = requestDate;
            this.requestState = requestState;
            this.requestResolvedDate = requestResolvedDate;
        }

        protected int getRoomId()
        {
            return roomNo;
        }

        protected int getRequestId()
        {
            return requestId;
        }

        protected int getGuestId()
        {
            return guestNo;
        }

        protected DateTime getRequestDate()
        {
            return requestDate;
        }

        protected string getRequestState()
        {
            return requestState;
        }

        protected DateTime getRequestResolvedDate()
        {
            return requestResolvedDate;
        }

        protected void setRoomId(int roomId)
        {
            this.roomNo = roomId;
        }

        protected void setRequestId(int requestId)
        {
            this.requestId = requestId;
        }

        protected void setGuestId(int guestId)
        {
            this.guestNo = guestId;
        }

        protected void setRequestDate(DateTime requestDate)
        {
            this.requestDate = requestDate;
        }

        protected void setRequestState(string requestState)
        {
            this.requestState = requestState;
        }

        protected void setRequestResolvedDate(DateTime requestResolvedDate)
        {
            this.requestResolvedDate = requestResolvedDate;
        }
    }
}
