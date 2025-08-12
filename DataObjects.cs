namespace HomeTemp.DataObjects
{
    public class TokenResponse
    {
        public string access_token { get; set; } = "";
        public string token_type { get; set; } = "";
        public int expires_in { get; set; }
    }

    public class ThingResponse
    {
        public DateTime created_at { get; set; }
        public string? device_fqbn { get; set; }
        public string? device_id { get; set; }
        public string? device_name { get; set; }
        public string? device_type { get; set; }
        public string? href { get; set; }
        public string? id { get; set; }
        public string? name { get; set; }
        public int properties_count { get; set; }
        public string? sketch_id { get; set; }
        public string? timezone { get; set; }
        public DateTime updated_at { get; set; }
        public string? user_id { get; set; }
        public bool webhook_active { get; set; }
    }

    public class PropertyResponse
    {
        public DateTime created_at { get; set; }
        public string? href { get; set; }
        public string? id { get; set; }
        public object? last_value { get; set; }
        public bool linked_to_trigger { get; set; }
        public string? name { get; set; }
        public string? permission { get; set; }
        public bool persist { get; set; }
        public int tag { get; set; }
        public string? thing_id { get; set; }
        public string? thing_name { get; set; }
        public string? type { get; set; }
        public int update_parameter { get; set; }
        public string? update_strategy { get; set; }
        public DateTime updated_at { get; set; }
        public DateTime value_updated_at { get; set; }
        public string? variable_name { get; set; }
    }


    public class ThingInfo
    {
        public string? thingName { get; set; }
        public string? thingHref { get; set; }
        public string? thingid { get; set; }


    }
}