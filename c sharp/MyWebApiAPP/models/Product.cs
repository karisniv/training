
  namespace MyWebApiAPP.Models{
  public class Product{
        public int Id { get; set; }
        public string Name { get; set; }="";
        public int? Price{ get; set; }
        public string?Img_Url{ get; set; }
    }
  }