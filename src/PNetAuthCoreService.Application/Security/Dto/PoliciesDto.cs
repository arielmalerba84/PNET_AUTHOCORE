using Newtonsoft.Json;

public class PoliciesDto
{
    //[JsonProperty("count_special_character")]
    public int count_special_character { get; set; }

    //[JsonProperty("special_character")]
    public int special_character { get; set; }

    //[JsonProperty("minimal_length_password")]
    public int minimal_length_password { get; set; }

    //[JsonProperty("cant_minimal_letter")]
    public int cant_minimal_letter { get; set; }

    //[JsonProperty("cant_minimal_capital_letter")]
    public int cant_minimal_capital_letter { get; set; }

    //[JsonProperty("cant_minimal_number")]
    public int cant_minimal_number { get; set; }

    //[JsonProperty("updated")]
    public DateTime updated { get; set; }

    //[JsonProperty("created")]
    public DateTime created { get; set; }

    //[JsonProperty("message")]
    public string? message { get; set; }
}
