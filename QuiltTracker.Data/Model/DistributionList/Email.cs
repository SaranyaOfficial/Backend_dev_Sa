using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model
{
    public class Email
    {
        public int Id { get; set; }
        public string Receiver { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime MailSentDate { get; set; }
        public bool IsMailSent { get; set; }
        public int? EmailScenarioId { get; set; }
        [ForeignKey("EmailScenarioId")]
        public virtual EmailScenario? EmailScenario { get; set; }
    }
}
