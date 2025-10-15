using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ICT2106Module3.DataSource.RequestGateWay
{
    public abstract class RequestDTO
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key, Column(Order = 1)]
        public int requestId { get; set; }

        [Column(Order = 2)]
        public int roomNo { get; set; }

        [Column(Order = 3)]
        public int guestNo { get; set; }

        [Column(Order = 4)]
        public DateTime requestDate { get; set; }

        [Column(Order = 5)]
        public string requestState { get; set; }

        [Column(Order = 6)]
        public DateTime requestResolvedDate { get; set; }

        [Column(Order = 7)]
        public string Discriminator { get;set; }

        public RequestDTO() { }

        public RequestDTO(int roomNo, int guestNo, DateTime requestDate, string requestState, DateTime requestResolvedDate)
        {
            this.roomNo = roomNo;
            this.guestNo = guestNo;
            this.requestDate = requestDate;
            this.requestState = requestState;
            this.requestResolvedDate = requestResolvedDate;
        }
        public RequestDTO(int requestId, int roomNo, int guestNo, DateTime requestDate, string requestState, DateTime requestResolvedDate)
        {
            this.requestId = requestId;
            this.roomNo = roomNo;
            this.guestNo = guestNo;
            this.requestDate = requestDate;
            this.requestState = requestState;
            this.requestResolvedDate = requestResolvedDate;
        }

        public RequestDTO(int roomNo, int guestNo, DateTime requestDate, string requestState, DateTime requestResolvedDate,string requestType)
        {
            this.roomNo = roomNo;
            this.guestNo = guestNo;
            this.requestDate = requestDate;
            this.requestState = requestState;
            this.requestResolvedDate = requestResolvedDate;
            this.Discriminator = requestType;
        }
    }
}
