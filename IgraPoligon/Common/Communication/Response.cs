namespace Common.Communication
{
    public class Response {
    public Operation Operation { get; set; }
        public bool Uspeh { get; set; }
        public string Greska { get; set; }    
        public object Rezultat { get; set; }
    }
        
    
}
