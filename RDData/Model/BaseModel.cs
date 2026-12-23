namespace RDData.Model
{
    public class BaseModel
    {
        [Key]
        [Required]
        public long Id { get; set; }              
        public BaseModel()
        {
        }
    }
}
