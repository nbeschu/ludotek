using CsvHelper;
using CsvHelper.Configuration;
using Ludotek.Services.Dto;
using Ludotek.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace LudotekV2.DataStore
{
    public class CsvDataStore : IDataStore
    {
        public IReadOnlyCollection<ItemDto> Jeux { get; private set; } = Array.Empty<ItemDto>();
        public IReadOnlyCollection<ItemDto> FilmsSeries { get; private set; } = Array.Empty<ItemDto>();
        public IReadOnlyCollection<ItemDto> Animes { get; private set; } = Array.Empty<ItemDto>();

        /// <summary>
        /// Initialise la base de données à partir du fichier init.csv
        /// </summary>
        public void Load()
        {
            List<ItemDto> items = new();

            // Chemin vers le fichier CSV
            string cheminFichierCSV = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Input", "full.csv");

            if (!File.Exists(cheminFichierCSV))
                throw new FileNotFoundException($"Le fichier CSV '{cheminFichierCSV}' est introuvable.");

            try
            {
                CsvConfiguration configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    Delimiter = ";"
                };

                string contenuCsv = ReadCsv(cheminFichierCSV);
                using (StringReader reader = new StringReader(contenuCsv))
                using (CsvReader csvReader = new CsvReader(reader, configuration))
                {
                    csvReader.Context.RegisterClassMap<ItemDtoMap>();
                    items = csvReader.GetRecords<ItemDto>().OrderBy(x => x.Nom).ToList();
                }

                List<ItemDto> jeux = items.FindAll(x => TypeMatches(x.Type, "Jeu video"));
                List<ItemDto> films = items.FindAll(x => TypeMatches(x.Type, "Film"));
                List<ItemDto> series = items.FindAll(x => TypeMatches(x.Type, "Serie"));
                List<ItemDto> animes = items.FindAll(x => TypeMatches(x.Type, "Anime"));

                // Rendre immuables pour lecture concurrente
                Jeux = new ReadOnlyCollection<ItemDto>(jeux);
                FilmsSeries = new ReadOnlyCollection<ItemDto>([.. films, .. series]);
                Animes = new ReadOnlyCollection<ItemDto>(animes);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Erreur de lecture du fichier CSV.", ex);
            }
        }

        private static string ReadCsv(string path)
        {
            try
            {
                using StreamReader reader = new StreamReader(path, new UTF8Encoding(false, true), true);
                return reader.ReadToEnd();
            }
            catch (DecoderFallbackException)
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                using StreamReader reader = new StreamReader(path, Encoding.GetEncoding(1252), true);
                return reader.ReadToEnd();
            }
        }

        private static bool TypeMatches(string? actual, string expected)
        {
            return CultureInfo.InvariantCulture.CompareInfo.Compare(
                actual,
                expected,
                CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) == 0;
        }
    }
}
