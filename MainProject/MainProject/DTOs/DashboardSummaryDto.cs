namespace MainProject.DTOs
{
    public class DashboardSummaryDto
    {
        public int OpenTickets { get; set; }         
        public int InReviewTickets { get; set; }     
        public int ApprovedTickets { get; set; }    
        public int RejectedTickets { get; set; }     
        public int CompletedTickets { get; set; }   
    }
}