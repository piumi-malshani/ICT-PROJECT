namespace PROJECT1
{
    // A very simple way to remember who is logged in.
    // When a resident logs in we store their apartment number here,
    // so the Residential Dashboard and History pages know whose data to show.
    public static class Session
    {
        public static string ApartmentNumber = "";
    }
}
