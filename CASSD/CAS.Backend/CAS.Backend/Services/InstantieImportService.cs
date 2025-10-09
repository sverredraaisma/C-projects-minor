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
    
    public ImportResult ImportFile(Stream file, DateOnly startDatum, DateOnly eindDatum)
    {
        using var streamReader = new StreamReader(file);
        var instanties = new List<CursusInstantie>();
        var cursussenToAdd = new List<Cursus>();
        var createdInstanties = 0;
        var createdCursussen = 0;
        var duplicates = 0;

        var i = 0;
        while (streamReader.Peek() >= 0)
        {
            i++;
            var titelMatch = Regex.Match((streamReader.ReadLine() ?? "").Trim(), TitelRegex);
            if (!titelMatch.Success) throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i}.");

            var titel = titelMatch.Groups[1].Value;

            i++;
            var codeMatch = Regex.Match((streamReader.ReadLine() ?? "").Trim(), CursuscodeRegex);
            if (!codeMatch.Success) throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i}.");

            var code = codeMatch.Groups[1].Value;

            var existingCursus = cursussenToAdd.FirstOrDefault(c => c.Code == code) ?? cursusRepository.GetCursusByCode(code);
            if (existingCursus != null && titel != existingCursus.Titel) 
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i}.");
            
            i++;
            var duurMatch = Regex.Match((streamReader.ReadLine() ?? "").Trim(), DuurRegex);
            if (!duurMatch.Success)
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i}.");
            
            var duur = int.Parse(duurMatch.Groups[1].Value);
            
            if(existingCursus != null && existingCursus.Duur != duur)
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i}.");


            i++;
            var datumMatch = Regex.Match((streamReader.ReadLine() ?? "").Trim(), StartdatumRegex);
            if (!datumMatch.Success)
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i}.");


            var year = int.Parse(datumMatch.Groups[3].Value);
            var month = int.Parse(datumMatch.Groups[2].Value);
            var day = int.Parse(datumMatch.Groups[1].Value);

            if (year < 1 || year > 9999 || 
                month < 1 || month > 12 || 
                day < 1 || day > 31)
            {
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i}.");
            }

            i++;
            if ((streamReader.ReadLine() ?? "").Trim() != string.Empty ) 
                throw new ImportFailedException($"Bestand is niet in correct formaat op regel {i}.");
            
            var datum = new DateOnly(year, month, day);
            if (datum.AddDays(duur) <= startDatum || datum > eindDatum)
            {
                continue;
            }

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