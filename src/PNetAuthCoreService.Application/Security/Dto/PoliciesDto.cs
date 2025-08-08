using Newtonsoft.Json;

public class PoliciesDto
{
    [JsonProperty("count_special_character")]
    public int CountSpecialCharacter { get; set; }

    [JsonProperty("special_character")]
    public int SpecialCharacter { get; set; }

    [JsonProperty("minimal_length_password")]
    public int MinimalLengthPassword { get; set; }

    [JsonProperty("cant_minimal_letter")]
    public int CantMinimalLetter { get; set; }

    [JsonProperty("cant_minimal_capital_letter")]
    public int CantMinimalCapitalLetter { get; set; }

    [JsonProperty("cant_minimal_number")]
    public int CantMinimalNumber { get; set; }

    [JsonProperty("updated")]
    public DateTime Updated { get; set; }

    [JsonProperty("created")]
    public DateTime Created { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }
}
