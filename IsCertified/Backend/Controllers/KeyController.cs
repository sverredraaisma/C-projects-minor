using ApiModels.Responses;
using Backend.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class KeyController(
    IKeyPairRepository keyPairRepository) : ControllerBase
{

    public IEnumerable<PublicKey> GetPublicKeys()
    {
        return keyPairRepository.GetPublicKeys();
    }
}