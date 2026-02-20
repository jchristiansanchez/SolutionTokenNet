namespace Company.Auth.Cross.Common
{
    public class PageQueryableFilter
    {
        public int Pagina { get; set; } = 1;

        private int cantidadRegistrosPorPagina = 5;
        private readonly int cantidadMaximaRegistrosPorPagina = 50;

        public int CantidadRegistrosPorPagina
        {
            get => cantidadRegistrosPorPagina;
            set
            {
                cantidadRegistrosPorPagina = (value > cantidadMaximaRegistrosPorPagina) ? cantidadMaximaRegistrosPorPagina : value;
            }
        }
    }
}
