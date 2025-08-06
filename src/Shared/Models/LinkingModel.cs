namespace ckEditor2.Shared.Models
{
    public record LinkingModel
    {
        public List<Link> links { get; set; }
    }

    public record Link
    {
        public string matrixIdSettings { get; set; }
        public int matrixIdHardware { get; set; }
    }

    //public static class HidModelExtensions
    //{
    //    public static string Find(
    //        this HidModel val,
    //        string hidPageNumber,
    //        string hidId)
    //    {
    //        var t =
    //            val.
    //            page.
    //            Where(z => string.Equals(z.hidPageNumber, hidPageNumber, StringComparison.CurrentCultureIgnoreCase)).
    //            SingleOrDefault().
    //            buttons.
    //            Where(z => string.Equals(z.hidId, hidId, StringComparison.CurrentCultureIgnoreCase)).
    //            SingleOrDefault().
    //            titleShort;

    //        return t;
    //    }
    //}
}