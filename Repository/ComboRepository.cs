
using Microsoft.Data.SqlClient;

namespace RestauranteAPI.Repositories
{
    public class ComboRepository : IComboRepository
    {
        private readonly string _connectionString;

        private readonly IPostreRepository _postreRepository;
        private readonly IBebidaRepository _bebidaRepository;

        private readonly IPlatoPrincipalRepository _platoprincipalRepository;

        public ComboRepository(IConfiguration configuration, IPostreRepository postreRepository, IBebidaRepository bebidaRepository, IPlatoPrincipalRepository platoPrincipalRepository)
        {
            _connectionString = configuration.GetConnectionString("RestauranteDB") ?? " ";
            _postreRepository = postreRepository;
            _bebidaRepository = bebidaRepository;
            _platoprincipalRepository = platoPrincipalRepository;
        }

        public async Task<List<Combo>> GetAllAsync()
        {
            var allPostres = await _postreRepository.GetAllAsync();
            var allBebidas = await _bebidaRepository.GetAllAsync();
            var allPlatosPrincipales = await _platoprincipalRepository.GetAllAsync();

            var Combos = new List<Combo>();

            // Descuento fijo
            const double DescuentoFijo = 0.10;

            //Generar todos los combos posibles 
            foreach (var plato in allPlatosPrincipales)
            {
                foreach (var bebida in allBebidas)
                {
                    foreach (var postre in allPostres)
                    {
                        
                        var nuevoCombo = new Combo(
                            plato,
                            bebida,
                            postre,
                            DescuentoFijo
                        );

                        Combos.Add(nuevoCombo);
                    }
                }
            }
            return Combos;
        }

        


    }

}