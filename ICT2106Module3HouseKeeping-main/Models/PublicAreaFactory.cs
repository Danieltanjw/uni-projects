namespace ICT2106Module3.Models
{
    public class PublicAreaFactory
    {
        public static PublicArea PublicAreaCreator(bool is_facility, int public_area_id, string public_area_name, string public_area_status, int public_area_floor, int max_pax)
        {
            PublicArea publicArea = null;
            if (is_facility)
            {
                publicArea = new GeneralPublicArea(public_area_id, public_area_name, public_area_status, public_area_floor, max_pax);
            }
            else
            {
                publicArea = new FacilityPublicArea(public_area_id, public_area_name, public_area_status, public_area_floor, max_pax);
            }
            return publicArea;
        }
    }
}
