using AutoMapper;
using Ludotek.Repositories.Interfaces;
using Ludotek.Repositories.Models;
using Ludotek.Services.Dto;
using Ludotek.Services.Interfaces;
using Microsoft.Extensions.Localization;
using System.Globalization;

namespace Ludotek.Services.Services
{
    public class LudothequeService : BaseService<LudothequeService>, ILudothequeService
    {
        /// <summary>
        /// Data Store
        /// </summary>
        private readonly IDataStore _store;

        /// <summary>
        /// Constructeur avec injection de dépendance
        /// </summary>
        public LudothequeService(
            IStringLocalizer<LudothequeService> localizer,
            IMapper mapper,
            IDataStore store) : base(localizer, mapper)
        {
            _store = store;
        }

        #region Méthodes publiques

        /// <summary>
        /// Retourne les items de la ludothèque du type donné
        /// </summary>
        /// <returns>Les items de la ludothèque du type donnée</returns>
        public IEnumerable<ItemDto> GetByType(string type)
        {
            if (TypeMatches(type, "Jeu video"))
                return _store.Jeux;
            if (TypeMatches(type, "Film/Serie"))
                return _store.FilmsSeries;
            if (TypeMatches(type, "Anime"))
                return _store.Animes;

            return Array.Empty<ItemDto>();
        }

        private static bool TypeMatches(string? actual, string expected)
        {
            return CultureInfo.InvariantCulture.CompareInfo.Compare(
                actual,
                expected,
                CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) == 0;
        }

        #endregion
    }
}
