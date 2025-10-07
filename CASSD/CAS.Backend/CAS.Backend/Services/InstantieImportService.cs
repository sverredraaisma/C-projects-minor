using System.Text.RegularExpressions;
using CAS.Backend.DTO;
using CAS.Backend.Exceptions;
using CAS.Backend.Models;
using CAS.Backend.Repositories;
using Microsoft.AspNetCore.Components.Web;

namespace CAS.Backend.Services;

public class InstantieImportService(ICursusRepository cursusRepository) : IInstantieImportService
{
    private const string TitelRegex = "^Titel: (.{1,300})$";
    
    private const string CursuscodeRegex = "^Cursuscode: (.{1,10})$";
    
    private const string DuurRegex = "^Duur: ([1-5]) dagen$";
    
    private const string StartdatumRegex = @"^Startdatum: (\d{1,2})/(\d{1,2})/(\d{4})$";
    
    public ImportResult ImportFile(string file, DateOnly startDatum, DateOnly eindDatum)
    {
        var lines = file.Split("\n");
        var instanties = new List<CursusInstantie>();
        var cursussenToAdd = new List<Cursus>();
        var createdInstanties = 0;
        var createdCursussen = 0;
        var duplicates = 0;

        for (int i = 0; i < lines.Length; i += 5)
        {
            var titelMatch = Regex.Match(lines[i].Trim(), TitelRegex);
            if (!titelMatch.Success) throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i + 1}.");

            var titel = titelMatch.Groups[1].Value;
            
            if (lines.Length <= i + 1) throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i + 2}.");
            var codeMatch = Regex.Match(lines[i + 1].Trim(), CursuscodeRegex);
            if (!codeMatch.Success) throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i + 2}.");

            var code = codeMatch.Groups[1].Value;
            
            var existingCursus = cursussenToAdd.FirstOrDefault(c => c.Code == code) ?? cursusRepository.GetCursusByCode(code);
            if (existingCursus != null && titel != existingCursus.Titel) 
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i + 2}.");
            
            if (lines.Length <= i + 2) throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i + 3}.");
            var duurMatch = Regex.Match(lines[i + 2].Trim(), DuurRegex);
            if (!duurMatch.Success)
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i + 3}.");
            if(existingCursus != null && existingCursus.Duur != int.Parse(duurMatch.Groups[1].Value))
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i + 3}.");

            var duur = int.Parse(duurMatch.Groups[1].Value);
            
            if (lines.Length <= i + 3) throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i + 4}.");
            var datumMatch = Regex.Match(lines[i + 3].Trim(), StartdatumRegex);
            if (!datumMatch.Success)
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i + 4}.");


            var year = int.Parse(datumMatch.Groups[3].Value);
            var month = int.Parse(datumMatch.Groups[2].Value);
            var day = int.Parse(datumMatch.Groups[1].Value);

            if (year > 9999 || year < 1 || 
                month > 12 || month < 1 || 
                day < 1 || day > 31)
            {
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i + 4}.");
            }
            
            if (lines.Length > i + 4 && lines[i + 4].Trim() != string.Empty ) 
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i + 5}.");
            
            var datum = new DateOnly(year, month, day);
            if (datum.AddDays(duur) <= startDatum || datum > eindDatum) continue;

            if (existingCursus != null && existingCursus.CursusInstanties.Any(ci => ci.Datum.Equals(datum)))
            {
                duplicates++;
                continue;
            }

            if (existingCursus == null)
            {
                existingCursus = new Cursus
                {
                    Code = code,
                    Titel = titel,
                    Duur = duur
                };
                
                
                createdCursussen++;
            }
            
            cursussenToAdd.Add(existingCursus);

            var newInstantie = new CursusInstantie
            {
                Cursus = existingCursus,
                Datum = datum
            };

            var newInstantiesList = existingCursus.CursusInstanties.ToList();
            newInstantiesList.Add(newInstantie);
            existingCursus.CursusInstanties = newInstantiesList;
            
            instanties.Add(newInstantie);
            createdInstanties++;
        }

        foreach (var cursusInstantie in instanties)
        {
            cursusRepository.PlanCursus(cursusInstantie);
        }

        return new ImportResult(createdCursussen, createdInstanties, duplicates);
    }
}