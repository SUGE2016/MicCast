using System.Text.RegularExpressions;

static class DeviceSelection {
    public static bool MatchesEndpoint(string deviceId,string endpointId) {
        return !string.IsNullOrEmpty(deviceId) && !string.IsNullOrEmpty(endpointId)
            && deviceId.IndexOf(endpointId,System.StringComparison.OrdinalIgnoreCase)>=0;
    }
    public static bool IsMicrophone(string name) {
        return Regex.IsMatch(name, "麦克风阵列|microphone array|array microphone", RegexOptions.IgnoreCase);
    }
}
