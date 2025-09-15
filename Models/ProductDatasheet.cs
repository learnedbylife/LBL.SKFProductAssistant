namespace SKFProductAssistant.Models
{
    public class ProductDatasheet
    {
        public string Designation { get; set; }
        public List<Dimension> Dimensions { get; set; }
        public List<Property> Properties { get; set; } 

        // going forward we can add other sections like Performance if queries might ask for them
    }
}
