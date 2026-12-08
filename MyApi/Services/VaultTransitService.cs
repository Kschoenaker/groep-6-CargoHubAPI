using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace MyApi.Services;

// encrypting and decrypting with the hashicorp vault
public class VaultTransitService
{
    private readonly HttpClient _httpClient; //you can communicate with the vault with http requests
    private readonly string _token; //the authentication token
    private const string EncryptionKey = "cargohub-pii"; //encrytion key

//constructor
    public VaultTransitService( HttpClient httpClient, IConfiguration configuration) // configuration
    {
        _httpClient = httpClient; 
        _token = configuration["VAULT_TOKEN"] 
            ?? throw new InvalidOperationException( 
                "VAULT_TOKEN is missing."); // if theres no token, throw exception
    }

//encryption
    public async Task<string?> EncryptAsync(string? value) //result is allowed to be null
    {
        if (string.IsNullOrEmpty(value)) 
            return value; //if its null do nothing

        //convert text to bytes(neccesary for some reason)
        var plaintext = Convert.ToBase64String( 
            Encoding.UTF8.GetBytes(value));

        //request vaults encryption endpoint, EncryptionKey tells which key to use
        var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"v1/transit/encrypt/{EncryptionKey}");

        request.Headers.Add("X-Vault-Token", _token); //add token, checks if request is authorised

        // adds encoded text to json
        request.Content = JsonContent.Create(new
        {
            plaintext
        });
        using var response = await _httpClient.SendAsync(request); //sends request

        response.EnsureSuccessStatusCode(); //checks if it worked, will throw exception if not

        var result = await response.Content
            .ReadFromJsonAsync<VaultResponse>();

        return result?.Data?.Ciphertext 
            ?? throw new InvalidOperationException(
                "Vault did not return encrypted data.");
    }

    // decryption
    public async Task<string?> DecryptAsync(string? value)
    {

        if (string.IsNullOrEmpty(value))
            return value;

//checks if something is not encrypted(preexisitng data)
        if (!value.StartsWith("vault:v")) //this way we can read it even if its not encrypted
            return value;

        var request = new HttpRequestMessage( //post to ask for decyrption
            HttpMethod.Post,
            $"v1/transit/decrypt/{EncryptionKey}");

        request.Headers.Add("X-Vault-Token", _token); 

        //encrypted value to the vault
        request.Content = JsonContent.Create(new
        {
            ciphertext = value
        });

        using var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content //read response
            .ReadFromJsonAsync<VaultResponse>(); 
            
        var plaintext = result?.Data?.Plaintext
            ?? throw new InvalidOperationException(
                "Vault did not return decrypted data.");

        return Encoding.UTF8.GetString( //bytes
            Convert.FromBase64String(plaintext)); //string
    }

    // json respons van de vault
    private class VaultResponse
    {
        [JsonPropertyName("data")]
        public VaultData? Data { get; set; }
    }

    // the data/text
    private class VaultData
    {
        [JsonPropertyName("ciphertext")]
        public string? Ciphertext { get; set; }

        [JsonPropertyName("plaintext")]
        public string? Plaintext { get; set; }
    }
}