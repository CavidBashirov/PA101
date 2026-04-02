namespace AspNetProject.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException() { }
       
        public NotFoundException(string msj) : base(msj) { }
    }
}
